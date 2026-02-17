using Domain.Modelse;
namespace Infrastructure.Services;

public class EmployeService
{
    public  List<Employee> employees = new List<Employee>();

    public List<Employee> GetEmployees()
    {
        return employees;
    }

    public void AddEmployees(Employee employee)
    {
        employees.Add(employee);
    }
    public int CountEmployees()
    {
        return employees.Count;
    }
    

}
