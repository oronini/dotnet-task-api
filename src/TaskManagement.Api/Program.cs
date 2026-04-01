using TaskManagement.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<ITaskService, TaskService>();
// builder.Services.AddScoped<ITaskService, TaskService>();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();