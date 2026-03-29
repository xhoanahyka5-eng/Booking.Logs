using Booking.Logs.Application.Abstractions.Persistence;
using Booking.Logs.Infrastructure.Data;
using Booking.Logs.Infrastructure.Kafka;
using Booking.Logs.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();


builder.Services.AddDbContext<LogsDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("LogsDbConnection")));

builder.Services.AddScoped<ILogEntryRepository, LogEntryRepository>();
builder.Services.AddHostedService<KafkaLogConsumerService>();
builder.Services.AddScoped<IBookingEventRepository, BookingEventRepository>();
builder.Services.AddHostedService<KafkaBookingEventConsumerService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LogsDbContext>();
    db.Database.Migrate();
}


app.UseHttpsRedirection();
app.MapControllers();

app.Run();