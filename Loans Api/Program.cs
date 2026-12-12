using Loans_Api.Data;
using Loans_Api.Infrastructure;
using Loans_Api.Notifications;
using Loans_Api.Repositories;
using Loans_Api.Repositories.Interfaces;
using Loans_Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc().AddJsonTranscoding();
builder.Services.AddLoansDatabase();

// Repositories
builder.Services.AddScoped<ILoanRepository, LoanRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<INotificationsRepository, NotificationsRepository>();
builder.Services.AddScoped<INotificationResponseRepository, NotificationResponseRepository>();

// Strategies
builder.Services.AddScoped<INotificationStrategy, SmsNotificationStrategy>();

// Options
builder.Services.Configure<NotificationOptions>(builder.Configuration.GetSection("Notifications"));
builder.Services.Configure<MessageBirdOptions>(builder.Configuration.GetSection("MessageBird"));

var app = builder.Build();

// Services
app.MapGrpcService<LoansService>();
app.MapGrpcService<CustomersService>();
app.MapGrpcService<NotificationsService>();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LoansDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.Run();
