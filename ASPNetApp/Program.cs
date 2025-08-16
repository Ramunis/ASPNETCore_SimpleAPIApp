using ASPNetApp;
using ASPNetApp.Models;
using ASPNetApp.Utils;
using System.Text.RegularExpressions;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

app.UseMiddleware<RoutingMiddleware>();


app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();


