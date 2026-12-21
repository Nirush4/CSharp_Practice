namespace OPPS;

// Derived class representing a part-time employee with leave deductions (LOP = Loss of Pay).
public class PartTime : FullTime
{
    // Overrides the hourly rate for part-time staff.
    public override int BasePay => 150;

    public int Leaves;
    public int TotalLOP = 0;

    // Constructor with both hours and leaves; delegates hours setup to FullTime.
    public PartTime(int totalHours, int leaves) : base(totalHours)
    {
        TotalHours = totalHours; // Redundant since base(totalHours) already sets it.
        Leaves = leaves;
    }

    // Overloaded constructor when no leaves are taken (Leaves defaults to 0).
    public PartTime(int totalHours) : base(totalHours)
    {
        TotalHours = totalHours; // Redundant since base(totalHours) already sets it.
    }

    // Overrides incentive rules: 1000 bonus above 180 hours, otherwise 0.
    public override int CalculateIncentive()
    {
        if (TotalHours > 180)
        {
            return Incentive = 1000;
        }
        else
        {
            return Incentive = 0;
        }
    }

    // Calculates and stores the Loss of Pay deduction (600 per leave).
    public int CalculateLOP()
    {
        return TotalLOP = Leaves * 600;
    }

    // Applies incentive and subtracts LOP deductions from the base salary.
    public override int CalculateTotalSalary()
    {
        return SalaryWithoutIncentive + Incentive - TotalLOP;
    }
}