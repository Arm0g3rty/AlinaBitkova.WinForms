using AlinaBitkova.Api.Repositories;
using AlinaBitkova.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var dataPath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "requests.json");
Directory.CreateDirectory(Path.GetDirectoryName(dataPath)!);
if (!File.Exists(dataPath)) File.WriteAllText(dataPath, "[]");

builder.Services.AddSingleton<IRequestRepository>(new JsonRequestRepository(dataPath));
builder.Services.AddScoped<IRequestService, RequestService>();

var app = builder.Build();

app.UseCors("AllowAll");
app.MapControllers();

Console.WriteLine("API запущен на http://localhost:5000");
app.Run();