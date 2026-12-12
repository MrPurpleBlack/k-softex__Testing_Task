using Loans_Api.Data;
using Loans_Api.Infrastructure;
using Loans_Api.Repositories;
using Loans_Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc().AddJsonTranscoding();
builder.Services.AddLoansDatabase();
builder.Services.AddScoped<ILoanRepository, LoanRepository>();

var app = builder.Build();

app.MapGrpcService<LoansService>();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LoansDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.Run();
