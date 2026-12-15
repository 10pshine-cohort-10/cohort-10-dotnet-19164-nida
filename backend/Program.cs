using WebApplication1.DTOS.TaskDTOS;
using WebApplication1.Models;
using WebApplication1.Models.Enums;
using WebApplication1.EndPoints;
using WebApplication1.Data;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();

builder.AddTaskStoreDb();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapTaskEndpoints();

app.MigrateDb();

app.Run();

