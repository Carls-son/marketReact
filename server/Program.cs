using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Server.Services;

var builder = WebApplication.CreateBuilder(args);

// Services:


builder.Services.AddControllers();
builder.Services.Configure<Server.Models.MarketstockOptions>(builder.Configuration.GetSection("Marketstack"));
builder.Services.AddHttpClient<MarketstockService>();


var app = builder.Build();

// Config middleware here:

app.MapControllers();

app.Run();
