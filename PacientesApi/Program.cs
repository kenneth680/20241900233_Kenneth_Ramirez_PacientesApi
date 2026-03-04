using PacientesApi.AppServices;
using PacientesApi.DomainServices;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<PacienteDomainService>();
builder.Services.AddSingleton<PacienteAppService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.MapControllers();
app.Run();
