using HRRS.Core.Services;
using HRRS.Infrastructure.Data;
using HRRS.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<IProfileService, ProfileService>();

var connectionString =
    builder.Configuration.GetConnectionString("HrrsDatabase");

if (!string.IsNullOrWhiteSpace(connectionString))
{
    builder.Services.AddDbContext<HrrsDbContext>(
        options => options.UseSqlServer(connectionString));
}

var app = builder.Build();

app.MapControllers();
app.Run();
