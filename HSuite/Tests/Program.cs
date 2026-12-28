using H.Core;
foreach(var code in Enumerable.Range(0,256)){
 if(Bus.Valid(true,(byte)code)!=(code>=1 && code<=4)) throw new Exception("Music protocol");
 if(Bus.Valid(false,(byte)code)!=(code==5 || code==6)) throw new Exception("Queue protocol");
}
foreach(var dark in new[]{true,false})
 foreach(var violet in new[]{true,false})
  if(!H.UI.Glass.Surface(dark,violet).IsFrozen) throw new Exception("Brush not frozen");
Console.WriteLine("512 command checks and four theme checks passed");
var file=Path.GetTempFileName();
try {
    File.WriteAllBytes(file,Enumerable.Range(0,128).Select(x=>(byte)x).ToArray());
    await using var app=MusicPlayerH.AudioEndpoint.Create(file,"audio/wav","test","ONE","session");
    await app.StartAsync();
    try {
        using var http=new System.Net.Http.HttpClient(new System.Net.Http.HttpClientHandler{UseCookies=false}){BaseAddress=new Uri("http://127.0.0.1:17483")};
        async Task Expect(string route,int status){
            using var response= route=="pair"?await http.PostAsync(route,null):await http.GetAsync(route);
            if((int)response.StatusCode!=status) throw new Exception($"{route} {response.StatusCode}");
        }
        await Expect("audio",401);
        await Expect("pair",401);
        http.DefaultRequestHeaders.Add("X-Pair","ONE");
        await Expect("pair",200);
        await Expect("pair",401);
        http.DefaultRequestHeaders.Add("Cookie","hs=session");
        http.DefaultRequestHeaders.Range=new System.Net.Http.Headers.RangeHeaderValue(10,14);
        var bytes=await http.GetByteArrayAsync("audio");
        if(!bytes.SequenceEqual(new byte[]{10,11,12,13,14}))throw new Exception("Range");
        await Expect("files",404);
        Console.WriteLine("Pairing, denial, replay, range and file isolation passed");
    } finally {await app.StopAsync();}
} finally {File.Delete(file);}
