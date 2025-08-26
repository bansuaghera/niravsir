using System;

public class Employee
{
    int empId;
    string eName;
    double salary;

    // Modified getData to accept parameters
    public void getData(int id, string name, double sal)
    {
        empId = id;
        eName = name;
        salary = sal;
    }

    public double getSalary()
    {
        return salary;
    }

    public void showData()
    {
        Console.WriteLine("Emp id: " + empId);
        Console.WriteLine("Emp Name: " + eName);
        Console.WriteLine("Emp salary: " + salary);
    }
}

public class ClassDemo1
{
    public static void Main(string[] args)
    {
        Employee e1 = new Employee();
        e1.getData(111, "AAAAA", 25000.00);


        Employee e2 = new Employee();
        e2.getData(112, "BBBB", 20000.00); // changed from e1 to e2

        if (e1.getSalary() > e2.getSalary())
            e1.showData();
        else
            e2.showData();
    }
}
