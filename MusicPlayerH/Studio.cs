using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using LibVLCSharp.Shared;
using MusicPlayerH.Services;
using System.IO;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Security.Cryptography;

namespace MusicPlayerH;
public sealed class Studio : Window
{
    readonly MainViewModel model;
    readonly TextBox info = new(){IsReadOnly=true,TextWrapping=TextWrapping.Wrap,Padding=new Thickness(10)};
    readonly Button share = new(){Content="Share current audio for 30 minutes",Padding=new Thickness(10)};
    readonly Equalizer eq = new();
    readonly CancellationTokenSource life = new();
    WebApplication? host;
    public Studio(MainViewModel vm)
    {
        model=vm;
        Title="H Suite  /  Sound studio";
        Width=560; Height=455; WindowStartupLocation=WindowStartupLocation.CenterOwner;
        H.UI.Glass.Attach(this,true);
        var panel=new StackPanel{Margin=new Thickness(22)};
        Content=new ScrollViewer{Content=panel};
        void Label(string s)=>panel.Children.Add(new TextBlock{Text=s,Foreground=Brushes.White,Margin=new Thickness(0,12,0,10),FontSize=16,TextWrapping=TextWrapping.Wrap});
        Label("Equalizer    /    ±12 dB");
        var bands=new WrapPanel();
        panel.Children.Add(bands);
        string[] names={"60","170","310","600","1k","3k","6k","12k","14k","16k"};
        for(uint i=0;i<10;i++){
            uint band=i;
            var col=new StackPanel{Width=46};
            var slider=new Slider{Orientation=Orientation.Vertical,Minimum=-12,Maximum=12,Height=118,Value=0};
            slider.ValueChanged+=(_,_)=>{eq.SetAmp((float)slider.Value,band); model.MediaPlayer.SetEqualizer(eq);};
            col.Children.Add(slider);
            col.Children.Add(new TextBlock{Text=names[i],Foreground=Brushes.White,HorizontalAlignment=HorizontalAlignment.Center});
            bands.Children.Add(col);
        }
        Label("Mobile  /  Only the selected audio file will be shared");
        panel.Children.Add(share); panel.Children.Add(info);
        share.Click+=async(_,_)=>{
            share.IsEnabled=false;
            try { if(host==null) await Start(); else await Stop(); }
            catch(Exception e){await Stop();info.Text=e.Message;}
            finally {share.IsEnabled=true;}
        };
        Closed+=async(_,_)=>{life.Cancel();eq.Dispose();await Stop();};
    }

    async Task Start()
    {
        var path=model.CurrentTrack?.FilePath;
        if(!File.Exists(path)) throw new InvalidOperationException("Select a local audio file.");
        string type=Path.GetExtension(path).ToLowerInvariant() switch {
            ".mp3"=>"audio/mpeg",".wav"=>"audio/wav",".flac"=>"audio/flac",".ogg"=>"audio/ogg",
            ".m4a"=>"audio/mp4",_=>throw new InvalidOperationException("Use MP3, WAV, FLAC, M4A or OGG.")
        };
        string code=Convert.ToHexString(RandomNumberGenerator.GetBytes(12));
        string session=Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        string page=await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory,"mobile.html"),life.Token);
        var builder=WebApplication.CreateSlimBuilder(Array.Empty<string>());
        builder.Logging.ClearProviders();
        builder.WebHost.ConfigureKestrel(o=>{
            o.Limits.MaxConcurrentConnections=12;
            o.Limits.MaxRequestBodySize=512;
            o.Listen(IPAddress.Loopback,17483);
        });
        var app=builder.Build();
        host=app;
        int paired=0;
        app.Use(async (ctx,next)=>{
            ctx.Response.Headers["Cache-Control"]="no-store";
            ctx.Response.Headers["Referrer-Policy"]="no-referrer";
            ctx.Response.Headers["X-Frame-Options"]="DENY";
            if(ctx.Request.Headers["Sec-Fetch-Site"]=="cross-site" && ctx.Request.Path.Value!="/"){ctx.Response.StatusCode=403;return;}
            await next();
        });
        app.MapGet("/",()=>Results.Content(page,"text/html; charset=utf-8"));
        app.MapPost("/pair",(HttpContext c)=>{
            if(c.Request.Headers["X-Pair"].ToString()!=code || Interlocked.Exchange(ref paired,1)!=0) return Results.Unauthorized();
            c.Response.Cookies.Append("hs",session,new CookieOptions{HttpOnly=true,SameSite=SameSiteMode.Strict,Secure=true,MaxAge=TimeSpan.FromMinutes(30)});
            return Results.Ok();
        });
        app.MapGet("/audio",IResult (HttpContext c)=> c.Request.Cookies["hs"]==session && paired==1 ?
            Results.File(path,type,enableRangeProcessing:true) : Results.Unauthorized());
        await app.StartAsync(life.Token);
        share.Content="Stop sharing";
        info.Text="https://YOUR-PRIVATE-HOST/  •  Pair code: "+code+"\nUse a private HTTPS proxy to http://127.0.0.1:17483";
        _=Expire(app);
    }
    async Task Expire(WebApplication app)
    {
        try{await Task.Delay(TimeSpan.FromMinutes(30),life.Token); if(host==app) await Stop();}
        catch(OperationCanceledException){}
    }
    async Task Stop()
    {
        var app=host; host=null; info.Clear();share.Content="Share current audio for 30 minutes";
        if(app!=null){
            using var timeout=new CancellationTokenSource(1000);
            try{await app.StopAsync(timeout.Token);}catch(OperationCanceledException){}
            await app.DisposeAsync();
        }
    }
}