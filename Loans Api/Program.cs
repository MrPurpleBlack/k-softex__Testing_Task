using Loans_Api.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

services
    .AddConfiguration()
    .AddLoansDatabase();


