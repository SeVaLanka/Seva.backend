using Microsoft.EntityFrameworkCore;
using Seva.Server.Data;  // ?? Make sure this matches your namespace

var builder = WebApplication.CreateBuilder(args);

// ?? Add connection string in appsettings.json like this:
// "ConnectionStrings": {
//   "DefaultConnection": "Server=.;Database=SevaDb;Trusted_Connection=True;TrustServerCertificate=True;"
// }

// Register DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add controllers and other services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
