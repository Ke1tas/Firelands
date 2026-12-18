var builder = WebApplication.CreateBuilder(args);
var apiEndpoint = builder.Configuration["Api:Endpoint"]
    ?? throw new InvalidOperationException("Укажите Api:Endpoint или запустите клиент через VetClinic.AppHost.");

builder.Services.AddHttpForwarder();

var app = builder.Build();

app.UseBlazorFrameworkFiles();
app.UseStaticFiles();
app.MapForwarder("/api/{**path}", apiEndpoint);
app.MapFallbackToFile("index.html");

await app.RunAsync();
