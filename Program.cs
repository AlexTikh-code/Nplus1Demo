using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

using Model;
using Nplus1Demo;

const string connectionString =
    "Server=localhost;" +
    "Database=n_plus_1_demo;" +
    "Integrated Security=True;" +
    "Encrypt=Optional;" +
    "TrustServerCertificate=True;" +
    "Application Name=Nplus1";

var options = new DbContextOptionsBuilder<AppDbContext>()
    .UseLazyLoadingProxies()
    .UseSqlServer(connectionString)
    .EnableSensitiveDataLogging()
    .LogTo(
        Console.WriteLine,
        new[] { RelationalEventId.CommandExecuted })
    .Options;

// ++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
// main arena for show (show must go on)

await using var db = new AppDbContext(options);

await (new ConsoleApp()).Run(db);


await db.Database.CloseConnectionAsync();

// +++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++


public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Department> Departments => Set<Department>();
}


