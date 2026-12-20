using System;

namespace OPPS;

// Base class representing a full-time employee's pay and salary calculations.
public class FullTime
{
    // Expression-bodied virtual property returning the default hourly rate.
    public virtual int BasePay => 300;

    // Protected so derived classes (like PartTime) can update the bonus amount.
    protected int Incentive;
    public int SalaryWithoutIncentive;
    public int TotalHours;
    public int TotalSalary;

    // Initializes a full-time employee with their logged hours.
    public FullTime(int totalHours)
    {
        TotalHours = totalHours;
    }

    // Awards a 2000 incentive if hours exceed 180; otherwise 0.
    public virtual int CalculateIncentive()
    {
        if (TotalHours > 180)
        {
            return Incentive = 2000;
        }
        else
        {
            return Incentive = 0;
        }
    }

    // Calculates and stores base pay before incentives.
    public virtual int CalculateSalaryWithoutIncentive()
    {
        return SalaryWithoutIncentive = BasePay * TotalHours;
    }

    // Returns the sum of the previously calculated base salary and incentive.
    public virtual int CalculateTotalSalary()
    {
        return SalaryWithoutIncentive + Incentive;
    }
}