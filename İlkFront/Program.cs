var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

//app.MapGet("/", () => "Hello World!");


app.UseDefaultFiles(new DefaultFilesOptions
{

    DefaultFileNames = new List<string> { "Anasayfa.html" }

}); 

app.UseStaticFiles();

app.Run();
