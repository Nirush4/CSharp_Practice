using System;

namespace OPPS;

class Program
{
    static void Main(string[] args)

    {
         Circle circle = new Circle(7);

         Console.WriteLine(circle.Radius);
         Console.WriteLine(circle.GetArea());


         FullTime Sam = new FullTime(190);
         Sam.CalculateSalaryWithoutIncentive();
         Sam.CalculateIncentive();
         Console.WriteLine(Sam.CalculateTotalSalary());

         PartTime Victor = new PartTime(190,2);
         Victor.CalculateSalaryWithoutIncentive();
         Victor.CalculateIncentive();
         Victor.CalculateLOP();
         Console.WriteLine(Victor.CalculateTotalSalary());

    }
}