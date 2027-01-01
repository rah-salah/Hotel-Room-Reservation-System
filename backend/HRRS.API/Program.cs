using HRRS.Infrastructure.Services;
using HRRS.Core.Interfaces;
using HRRS.Infrastructure.Services;
using HRRS.Core.Interfaces;
using HRRS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString =
    builder.Configuration.GetConnectionString("HRRSConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'HRRSConnection' was not found.");

builder.Services.AddDbContext<HRRSDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddControllers();
builder.Services.AddScoped<IReservationService, ReservationService>();
builder.Services.AddScoped<IRoomManagementService, RoomManagementService>();

var app = builder.Build();

app.MapControllers();

app.Run();
