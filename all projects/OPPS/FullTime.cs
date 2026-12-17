public class FullTime
{
    public virtual int BasePay => 300;
    protected int Incentive;
    public int SalaryWithoutIncentive;
    public int TotalHours;
    public int TotalSalary;

    public FullTime(int totalHours)
    {
        TotalHours = totalHours;
    }

    public virtual int CalculateIncentive()
    {
        if(TotalHours > 180)
        {
            return Incentive = 2000;
        }else
    {
        return Incentive = 0;
    }

    } 

    public virtual int CalculateSalaryWithoutIncentive()
    {
        return SalaryWithoutIncentive = BasePay * TotalHours;

    }

    public virtual int CalculateTotalSalary()
    {
        return SalaryWithoutIncentive + Incentive;
    }

}