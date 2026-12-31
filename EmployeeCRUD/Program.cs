Employee employee1 = new Employee
{
    Id = 1,
    Name = "Steve Jobs",
    AnnualSalary = 60000.00m,
    Gender = 'M',
    IsManager = true
};
Employee employee2 = new Employee
{
    Id = 2,
    Name = "Steve Roger",
    AnnualSalary = 55000.00m,
    Gender = 'F',
    IsManager = false
};
Console.WriteLine($"Employee 1: {employee1.Name}, Salary: {employee1.AnnualSalary}, Manager: {employee1.IsManager}");
Console.WriteLine($"Employee 2: {employee2.Name}, Salary: {employee2.AnnualSalary}, Manager: {employee2.IsManager}");
Console.WriteLine($"Annual Salary before: {employee1.AnnualSalary}");

UpdateAnnualSalary(employee1, 1234);

Console.WriteLine($"Annual Salary After : {employee1.AnnualSalary}");


static void UpdateAnnualSalary(Employee employee, decimal newSalary)
{
    employee.AnnualSalary = newSalary;
}
public class Employee
{
    public int Id;
    public string Name;
    public decimal AnnualSalary;
    public char Gender;
    public bool IsManager;
}

