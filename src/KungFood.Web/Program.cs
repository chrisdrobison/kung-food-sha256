using KungFood.Application;
using KungFood.Infrastructure;
using KungFood.Web;
using KungFood.Web.Auth;
using KungFood.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddInfrastructure();
builder.AddMessaging([ApplicationAssembly.Value]);
builder.AddAuth();

var app = builder.Build();

app.UseWebApp();
app.UseAuth();

app.MapDefaultEndpoints();
app.MapAuthApi();
app.MapApi();
app.MapWebApp();

app.Run();
