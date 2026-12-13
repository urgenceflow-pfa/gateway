var builder = WebApplication.CreateBuilder(args);
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy")); //declaration yarp
var app = builder.Build();

app.MapGet("/", () => "Hello World!");
app.MapReverseProxy(); //BEANCHER yarp

app.Run();
