using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Data.SqlClient;
using Microsoft.OpenApi;
using UniversityManagmentSystem.Application.Services.Interfaces;
using UniversityManagmentSystem.Application.Services.Service;
using UniversityManagmentSystem.Infrastructure;

var builder=WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1",new OpenApiInfo
    {
        Title="University Management System API",
        Version="v1"
    });
});
builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<ICourseService,CourseService>();
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddInfrastructure(builder.Configuration);

var app=builder.Build();

app.UseExceptionHandler(errorApp=>
{
    errorApp.Run(async context=>
    {
        var exception=context.Features.Get<IExceptionHandlerFeature>()?.Error;

        if (exception is ArgumentException argEx)
        {
            context.Response.StatusCode=StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(new{error=argEx.Message });
            return;
        }

        if (exception is SqlException sqlEx && sqlEx.Number is 2601 or 2627)
        {
            context.Response.StatusCode=StatusCodes.Status409Conflict;
            await context.Response.WriteAsJsonAsync(new{error="A record with that unique value already exists."});
            return;
        }

        context.Response.StatusCode=StatusCodes.Status500InternalServerError;
        await context.Response.WriteAsJsonAsync(new { error="An unexpected error occurred."});
    });
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
