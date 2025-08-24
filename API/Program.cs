using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
//options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));


var app = builder.Build();
builder.Services.AddCors();

app.UseCors(x => x.AllowAnyHeader().AllowAnyMethod().WithOrigins("http://localhost:5173", "https://localhost:5173"));
// Configure the HTTP request pipeline.
app.UseAuthorization();

app.MapControllers();


using var scope = app.Services.CreateScope();
var servives = scope.ServiceProvider;

try
{
    var context = servives.GetRequiredService<AppDbContext>();
    await context.Database.MigrateAsync();  //to create our database and applied our migraton
    await DbInitializer.SeedData(context);  //once we have database we r going to seed our data
}
catch(Exception ex)
{
    var logger = servives.GetRequiredService<ILogger<Program>>();
    logger.LogError(ex, "En error occured during migration.");

}

app.Run();
