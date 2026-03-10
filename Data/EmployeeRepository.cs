using EmployeeApi.Models;
namespace EmployeeApi.Data
{
    public static class EmployeeRepository
    {
        public static List<Employee> Employees = new List<Employee>()
            {
                new Employee{ Id =1, Name="Athila",Age=42 ,Post="Manager", Salary=120000 },
                new Employee{ Id =2, Name="Meenu",Age=22 ,Post="HR", Salary=20000 },
                new Employee{ Id =3, Name="Athika",Age=32 ,Post="Senior Engineer", Salary=120000 },
        };
    }
}
