using Domain;
using Domain.Models;
using Infrastrukture;
using Infrastrukture.Services;


EmployeeServices employeeServices = new EmployeeServices();
Employee employee1 = new Employee()
{
    Firstname = "Ali",
    Lastname= "Sherov",
    BirthDate= 20,
    Salary= 600,
};
Employee employee2 = new Employee()
{
    Firstname = "Idris",
    Lastname= "Qurbonov",
    BirthDate= 12,
    Salary= 1600,
};
Employee employee3 = new Employee()
{
    Firstname = "Komil",
    Lastname= "Sharifzoda",
    BirthDate= 18,
    Salary= 2600,
};    


DepartmentServices departmentServices = new DepartmentServices();
Department department1 = new Department()
{
    Name = "Hamza",
    Description = "Pisari boodob",
   
};
Department department2 = new Department()
{
    Name = "Farux",
    Description = "Pisari boaql",
   
};
Department department3 = new Department()
{
    Name = "Maga",
    Description = "Pisari bointizom",
   
};
    
  departmentServices.AddDeparments(department1);  
   departmentServices.AddDeparments(department2);  
    departmentServices.AddDeparments(department3);
    System.Console.WriteLine(departmentServices.CountDeparments(department1));  
    List<Department>departments= departmentServices.GetDepartments();
    foreach(var separtment in departments )
{
    System.Console.WriteLine($"{separtment.Name}\t{separtment.Description}");
}


employeeServices.AddEmployees(employee1);

employeeServices.AddEmployees(employee2);

employeeServices.AddEmployees(employee3);

List<Employee> employees = employeeServices.GetEmployees();

Console.WriteLine(employeeServices.CountEmployees(employee1));

employeeServices.AddEmployees(employee1);

foreach (var imployee in employees)
{
    Console.WriteLine($"{imployee.Firstname}\t{imployee.Lastname}\t{imployee.BirthDate}\t{imployee.Salary}");
}