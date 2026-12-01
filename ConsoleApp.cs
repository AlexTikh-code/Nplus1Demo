using Microsoft.EntityFrameworkCore;
using Model;

namespace Nplus1Demo;
public class ConsoleApp
{

    private AppDbContext db;
    public async Task Run(AppDbContext context)
    {
        db = context;
        while (true)
        {
            Console.WriteLine("Choose what to show:");
            Console.WriteLine("0 - for exit");
            Console.WriteLine("1 - for N + 1 problem (Lazy loading)");
            Console.WriteLine("2 - Eager loading)");
            Console.WriteLine("3 - Explicit loading)");
            Console.WriteLine("4 - Projection loading)");
            switch (int.Parse(Console.ReadLine()))
            {
                case 0:
                    return;
                case 1:
                    await Nplus1();
                    break;
                case 2:
                    await Eager();
                    break;
                case 3:
                    await Explicit();
                    break;
                case 4:
                    await Projection();
                    break;
                default:
                    return;
            }
            Console.WriteLine("\n\n\n\n");
            Console.WriteLine("=====");
        }
    }

    private async Task Nplus1()
    {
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

    }
    private async Task Eager()
    {
        Console.WriteLine("++++++ Eager loading");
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

    }

    private async Task Explicit()
    {
        Console.WriteLine("++++++ Explicit loading");
        Console.WriteLine();
        Console.WriteLine("For employee -> department");
        var employees2 = await db.Employees.ToListAsync();
        foreach (var employee in employees2)
        {
            if (employee.EmployeeID == 3) Console.WriteLine($"Employee {employee.Name} works in the {employee.Department.Name} department.");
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
    }

    private async Task Projection()
    {
        Console.WriteLine("++++++ Projection loading");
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

    }

}
