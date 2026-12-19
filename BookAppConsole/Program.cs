using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using DataLayer.EfCode;
using DataLayer.EfClasses;
using BookAppConsole.Infrastructure;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

string connectionString = configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not exists.");

using var dbContext = new DbService(connectionString).Context;
DataLoading.SelectiveLoading(dbContext);

Console.ReadLine();