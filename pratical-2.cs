using System;

// Interface
interface IPayroll
{
    double CalculateSalary();
}

// Base Class
class Employee : IPayroll
{
    protected int employeeId;
    protected string employeeName;
    protected double basicSalary;

    public Employee(int employeeId, string employeeName, double basicSalary)
    {
        this.employeeId = employeeId;
        this.employeeName = employeeName;
        this.basicSalary = basicSalary;
    }

    public virtual double CalculateSalary()
    {
        return basicSalary;
    }

    public virtual string EmployeeType()
    {
        return "";
    }

    public void Display()
    {
        Console.WriteLine();
        Console.WriteLine("Employee ID     : " + employeeId);
        Console.WriteLine("Employee Name   : " + employeeName);
        Console.WriteLine("Basic Salary    : " + basicSalary);
        Console.WriteLine("Net Salary      : " + CalculateSalary());
    }
}

// Full-Time Employee
class FullTimeEmployee : Employee
{
    public FullTimeEmployee(int employeeId, string employeeName, double basicSalary)
        : base(employeeId, employeeName, basicSalary)
    {
    }

    public override double CalculateSalary()
    {
        // 30% additional salary
        return basicSalary + (basicSalary * 0.30);
    }

    public override string EmployeeType()
    {
        return "Full Time";
    }
}

// Part-Time Employee
class PartTimeEmployee : Employee
{
    public PartTimeEmployee(int employeeId, string employeeName, double basicSalary)
        : base(employeeId, employeeName, basicSalary)
    {
    }

    public override double CalculateSalary()
    {
        return basicSalary;
    }

    public override string EmployeeType()
    {
        return "Part Time";
    }
}

// Main Class
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Select Employee Type:");
        Console.WriteLine("1. Full-Time Employee");
        Console.WriteLine("2. Part-Time Employee");

        Console.Write("Enter Your Choice: ");
        int choice = Convert.ToInt32(Console.ReadLine());

        if (choice == 1)
        {
            Console.WriteLine("\nFull Time Employee Details");

            Console.Write("Enter Employee ID: ");
            int fullTimeEmployeeId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Employee Name: ");
            string fullTimeEmployeeName = Console.ReadLine();

            Console.Write("Enter Basic Salary: ");
            double fullTimeBasicSalary = Convert.ToDouble(Console.ReadLine());

            Employee fullTimeEmployee = new FullTimeEmployee(
                fullTimeEmployeeId,
                fullTimeEmployeeName,
                fullTimeBasicSalary
            );

            Console.WriteLine();
            fullTimeEmployee.Display();
        }
        else if (choice == 2)
        {
            Console.WriteLine("\nPart Time Employee Details");

            Console.Write("Enter Employee ID: ");
            int partTimeEmployeeId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Employee Name: ");
            string partTimeEmployeeName = Console.ReadLine();

            Console.Write("Enter Basic Salary: ");
            double partTimeBasicSalary = Convert.ToDouble(Console.ReadLine());

            Employee partTimeEmployee = new PartTimeEmployee(
                partTimeEmployeeId,
                partTimeEmployeeName,
                partTimeBasicSalary
            );

            Console.WriteLine();
            partTimeEmployee.Display();
        }
        else
        {
            Console.WriteLine("Invalid Choice!");
        }
    }
}