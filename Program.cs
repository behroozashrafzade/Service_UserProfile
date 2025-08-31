using Service_UserProfile.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
var app = builder.Build();

app.MapGet("/Users",async context=>
{
    await context.Response.WriteAsJsonAsync(User.GetUsers());



});

app.UseAuthentication();
app.MapControllers();
app.Run();