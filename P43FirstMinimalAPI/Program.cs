using Microsoft.EntityFrameworkCore;
using P43FirstMinimalAPI.endpoints;
using P43FirstMinimalAPI.repository;
using P43FirstMinimalAPI.service;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<TodoDb>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<TodoService>();

var app = builder.Build();

HomeworkEndpoints.MapEndpoints(app);



app.Run();

