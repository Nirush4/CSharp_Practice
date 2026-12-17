public class PartTime : FullTime
{
    public override int BasePay => 150;

    public int Leaves;
    public int TotalLOP = 0; 

    public  PartTime(int totalHours, int leaves) : base(totalHours)
    {
        TotalHours = totalHours;
        Leaves = leaves;
    }


    public PartTime(int totalHours) : base(totalHours)
    {
        TotalHours = totalHours;
    }

    public override int CalculateIncentive()
    {
        if(TotalHours > 180)
        {
            return Incentive = 1000;
        }else
    {
        return Incentive = 0;
    }

    } 

    public int CalculateLOP()
    {
        return TotalLOP = Leaves * 600;
    }
    public override int CalculateSalaryWithoutIncentive()
    {
        return SalaryWithoutIncentive = BasePay * TotalHours;

    }

    public override int CalculateTotalSalary()
    {
        return SalaryWithoutIncentive + Incentive - TotalLOP;
    }

}