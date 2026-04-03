using IronMindGym.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddIronMindServices(builder.Configuration);

var app = builder.Build();

await app.RunAsync();
