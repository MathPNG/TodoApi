using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using TodoApi.Data;

var builder = WebApplication.CreateBuilder(args);

// Config Context SQLServer
builder.Services.AddDbContext<AppDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
    
//Serviço CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AbertoReact", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("Todo Api")
        .WithTheme(ScalarTheme.DeepSpace);
    });
}

app.UseCors("AbertoReact");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
