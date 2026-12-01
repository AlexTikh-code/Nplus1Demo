using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

using Model;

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

while (true)
{
    Console.WriteLine("Choose what to show:");
    Console.WriteLine("0 - for exit");
    Console.WriteLine("1 - for N + 1 problem (Lazy loding)");
    Console.WriteLine("2 - Eager loding)");
    Console.WriteLine("3 - Explicit loding)");
    Console.WriteLine("4 - Project loding)");
    int variant = int.Parse(Console.ReadLine());
    bool endOfLoop = false;
    switch (variant) {
        case 0:
            endOfLoop = true;
            break;
        case 1:
            Console.WriteLine("++++++ N + 1 problem (Lazy loding)");
            Console.WriteLine();
            Console.WriteLine("For employee -> department");
            var employees = await db.Employees.ToListAsync();
            foreach (var employee in employees)
            {
                Console.WriteLine($"Employee {employee.Name} works in the {employee.Department.Name} department.");
            }
            Console.WriteLine();
            Console.WriteLine("For department -> employee");
            var departments = await db.Departments.ToListAsync();
            foreach (var department in departments)
            {
                Console.WriteLine("=====");
                foreach (var empl in department.Employees)
                {
                    Console.WriteLine($"In the department {department.Name} you can find employee with the name {empl.Name}.");
                }

            }
            break;
        case 2:
            Console.WriteLine("++++++ Eager loding");
            Console.WriteLine();
            Console.WriteLine("For employee -> department");
            var employees1 = await db.Employees
                    .Include(e => e.Department)
                    .ToListAsync();
            foreach (var employee in employees1)
            {
                Console.WriteLine($"Employee {employee.Name} works in the {employee.Department.Name} department.");
            }
            Console.WriteLine();
            Console.WriteLine("For department -> employee");
            var departments1 = await db.Departments
                    .Include(d => d.Employees)
                    .ToListAsync();
            foreach (var department in departments1)
            {
                Console.WriteLine("=====");
                foreach (var empl in department.Employees)
                {
                    Console.WriteLine($"In the department {department.Name} you can find employee with the name {empl.Name}.");
                }

            }
            break;
        case 3:
            Console.WriteLine("++++++ Explicit loding");
            Console.WriteLine();
            Console.WriteLine("For employee -> department");
            var employees2 = await db.Employees.ToListAsync();
            foreach (var employee in employees2)
            {
                if(employee.EmployeeID == 3) Console.WriteLine($"Employee {employee.Name} works in the {employee.Department.Name} department.");
            }
            Console.WriteLine();
            Console.WriteLine("For department -> employee");
            var departments3 = await db.Departments.ToListAsync();
            foreach (var department in departments3)
            {
                Console.WriteLine("=====");
                if (department.DepartmentID == 1)
                {
                    foreach (var empl in department.Employees)
                    {
                        Console.WriteLine($"In the department {department.Name} you can find employee with the name {empl.Name}.");
                    }
                }

            }
            break;
        case 4:
            Console.WriteLine("++++++ Project loding");
            Console.WriteLine();
            Console.WriteLine("For employee -> department");
            var employees4 = await db.Employees
                    .Select(e => new EmployeeDTO(e.EmployeeID, e.Name, e.Department.Name))
                    .ToListAsync();
            foreach (var employee in employees4)
            {
                Console.WriteLine($"Employee {employee.employeeName} works in the {employee.departmentName} department.");
            }
            Console.WriteLine();
            Console.WriteLine("For department -> employee");
            var departments4 = await db.Departments
                    .Select(d => new DepartmentDTO(d.DepartmentID, d.Name, d.Employees))
                    .ToListAsync();
            foreach (var dprt in departments4)
            {
                Console.WriteLine("=====");
                foreach (var empl in dprt.empls)
                {
                    Console.WriteLine($"In the department {dprt.departmentName} you can find employee with the name {empl.Name}.");
                }

            }
            break;
        default:
            break;
    }
        if (endOfLoop) break;
        Console.WriteLine("\n\n\n\n");
        Console.WriteLine("=====");
}

await db.Database.CloseConnectionAsync();

public record EmployeeDTO(int employeeID, string employeeName, string departmentName);
public record DepartmentDTO(int departmenID, string departmentName, ICollection<Model.Employee> empls);

// +++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++


public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Department> Departments => Set<Department>();
}


