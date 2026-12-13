using Loans_Api.Infrastructure;
using Loans_Api.Notifications;
using Loans_Api.Repositories;
using Loans_Api.Repositories.Interfaces;
using Loans_Api.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services
    // Database
    .AddLoansDatabase()

    // Options
    .Configure<NotificationOptions>(builder.Configuration.GetSection("Notifications"))
    .Configure<MessageBirdOptions>(builder.Configuration.GetSection("MessageBird"))

    // Repositories
    .AddScoped<ILoanRepository, LoanRepository>()
    .AddScoped<ICustomerRepository, CustomerRepository>()
    .AddScoped<INotificationsRepository, NotificationsRepository>()
    .AddScoped<IMessageBirdRepository, MessageBirdRepository>()

    // Strategies
    .AddScoped<INotificationStrategy, SmsNotificationStrategy>()
    
    // Grpc and rest handlers
    .AddGrpc().AddJsonTranscoding();

var app = builder.Build();

// Services
app.MapGrpcService<LoansService>();
app.MapGrpcService<CustomersService>();
app.MapGrpcService<NotificationsService>();

app.Run();
