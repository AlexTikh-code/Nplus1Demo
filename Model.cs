
namespace Model;

public class Department
{
    public int DepartmentID { get; set; }
    public string Name { get; set; } = "";

    // Navigation property
    public virtual ICollection<Employee> Employees { get; set; }
        = new List<Employee>();
}

public class Employee
{
    public int EmployeeID { get; set; }
    public string Name { get; set; } = "";

    // Foreign key
    public int DepartmentID { get; set; }

    // Navigation property
    public virtual Department Department { get; set; } = null!;
}

public record EmployeeDTO(int employeeID, string employeeName, string departmentName);
public record DepartmentDTO(int departmenID, string departmentName, ICollection<Model.Employee> empls);




