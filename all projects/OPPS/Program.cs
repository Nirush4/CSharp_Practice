using System;

namespace OPPS;

class Program
{
    static void Main(string[] args)
    {

        // Create a full-time employee with 190 hours; populate fields before summing salary.
        FullTime Sam = new FullTime(190);
        Sam.CalculateSalaryWithoutIncentive(); // Sets SalaryWithoutIncentive (190 * 300).
        Sam.CalculateIncentive();              // Sets Incentive (2000, since 190 > 180).
        Console.WriteLine(Sam.CalculateTotalSalary());

        // Create a part-time employee with 190 hours and 2 leaves (LOP deductions).
        PartTime Victor = new PartTime(190, 2);
        Victor.CalculateSalaryWithoutIncentive(); // Sets SalaryWithoutIncentive (190 * 150).
        Victor.CalculateIncentive();              // Sets Incentive (1000, since 190 > 180).
        Victor.CalculateLOP();                    // Sets TotalLOP (2 * 600).
        Console.WriteLine(Victor.CalculateTotalSalary());


         // Create a Circle with radius 7 and print its radius and calculated area.
        CircleAbstract circle = new CircleAbstract();
        circle.DrawShape();
        ShapeAbstract.Greeting();

        var something = new ReturnSomething();
        Console.WriteLine(ReturnSomething.ReturnSomethingValue(6));
        Console.WriteLine(ReturnSomething.ReturnSomethingValue("Peter"));
    }
}