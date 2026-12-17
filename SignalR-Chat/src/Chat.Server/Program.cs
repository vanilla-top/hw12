using Microsoft.AspNetCore.SignalR;
using Chat.Server;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();

builder.Services.AddCors(options =>
{
    options.AddPolicy("webclient", policy =>
        policy.AllowAnyHeader()
              .AllowAnyMethod()
              .SetIsOriginAllowed(_ => true)
              .AllowCredentials());
});

var app = builder.Build();

app.UseCors("webclient");

app.MapGet("/", () => "Server is running");

app.MapHub<ChatHub>("/chat");

app.Run("http://localhost:5000");