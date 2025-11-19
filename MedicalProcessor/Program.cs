using MedicalProcessor;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

Console.InputEncoding = Encoding.UTF8;

var builder = WebApplication.CreateBuilder(args);

// Додаємо SignalR та CORS
builder.Services.AddSignalR();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.ListenAnyIP(5000); // Використовуйте HTTP порт
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.UseAuthorization();
app.MapControllers();

VitalSignsProcessor.InitializeProcessor();
app.MapHub<VitalSignsHub>("/vitalSignsHub");

app.Run();