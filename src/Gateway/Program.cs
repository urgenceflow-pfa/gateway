var builder = WebApplication.CreateBuilder(args);
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy")); //declaration yarp
builder.Services.AddCors(options =>
{
    options.AddPolicy("front-angular", policy =>
        policy.WithOrigins("http://localhost:4200")  // l'origine autorisée
              .AllowAnyHeader()                       // Content-Type, plus tard Authorization
              .AllowAnyMethod());                     // GET, POST, OPTIONS…
});
var app = builder.Build();
app.UseCors("front-angular");
app.MapGet("/", () => "Hello World!");
app.MapReverseProxy(); //brancher yarp


app.Run();
