using System;
using System.Collections.Generic;
using System.Linq;

class Employee
{
    public string Name { get; set; }
    public int Age { get; set; }
    public double Salary { get; set; }
}

class Program
{
    static void Main()
    {
        var employees = new List<Employee>
        {
            new Employee { Name = "John", Age = 25, Salary = 7000 },
            new Employee { Name = "Sarah", Age = 32, Salary = 8000 },
            new Employee { Name = "Mike", Age = 28, Salary = 6000 },
            new Employee { Name = "Emma", Age = 22, Salary = 4500 },
            new Employee { Name = "David", Age = 29, Salary = 5200 }
        };

        var result = from e in employees
                     where e.Salary > 5000 && e.Age < 30
                     select e;

        foreach (var e in result)
            Console.WriteLine($"{e.Name} {e.Age} {e.Salary}");
    }
}