using Microsoft.OpenApi;
using UniversityManagmentSystem.Application.Services.Interfaces;
using UniversityManagmentSystem.Application.Services.Service;
using UniversityManagmentSystem.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "University Management System API",
        Version = "v1"
    });
});

builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
