using SupportSystem.API.Application.Services;
using SupportSystem.API.Inftastructure.Persistence.Dapper;

var isTesting = true;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = "Support System API",
        Version = "v1"
    });
});

builder.Services.AddControllersWithViews();

MapScoped.Map(builder.Services);

// ----

var app = builder.Build();

var isDevelopment = app.Environment.IsDevelopment();
if (isDevelopment || isTesting)
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();