using System.Security.Cryptography.X509Certificates;

using System.IO;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Security.Cryptography;

namespace MusicPlayerH;
internal static class AudioEndpoint
{
    internal static WebApplication Create(string path,string type,string page,string code,string session,
        IPAddress? lan=null,X509Certificate2? certificate=null)
    {
        var builder=WebApplication.CreateSlimBuilder(Array.Empty<string>());
        builder.Logging.ClearProviders();
        builder.WebHost.ConfigureKestrel(o=>{
            o.Limits.MaxConcurrentConnections=12;
            o.Limits.MaxRequestBodySize=512;
            if (lan == null) o.Listen(IPAddress.Loopback,17483);
            else o.Listen(lan,17483,listen=>listen.UseHttps(certificate!));
        });
        var app=builder.Build();

        int paired=0;
        app.Use(async (ctx,next)=>{
            ctx.Response.Headers["Cache-Control"]="no-store";
            ctx.Response.Headers["Referrer-Policy"]="no-referrer";
            ctx.Response.Headers["X-Frame-Options"]="DENY";
            if(ctx.Request.Headers["Sec-Fetch-Site"]=="cross-site" && ctx.Request.Path.Value!="/"){ctx.Response.StatusCode=403;return;}
            await next();
        });
        var styledPage=H.UI.Typography.ApplyWebFont(page);
        app.MapGet("/",()=>Results.Content(styledPage,"text/html; charset=utf-8"));
        app.MapPost("/pair",(HttpContext c)=>{
            if(c.Request.Headers["X-Pair"].ToString()!=code || Interlocked.Exchange(ref paired,1)!=0) return Results.Unauthorized();
            c.Response.Cookies.Append("hs",session,new CookieOptions{HttpOnly=true,SameSite=SameSiteMode.Strict,Secure=true,MaxAge=TimeSpan.FromMinutes(30)});
            return Results.Ok();
        });
        app.MapGet("/audio",IResult (HttpContext c)=> c.Request.Cookies["hs"]==session && paired==1 ?
            Results.File(path,type,enableRangeProcessing:true) : Results.Unauthorized());
        return app;
    }
}