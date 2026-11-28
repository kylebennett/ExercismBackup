using System;

static class SavingsAccount
{
    public static float InterestRate(decimal balance) => balance switch
        {
            >= 5000 => 2.475f,
            >= 1000 => 1.621f,
            >= 0 => 0.5f,
            _ => 3.213f
        };

    public static decimal Interest(decimal balance) => balance * (decimal)InterestRate(balance) / 100;

    public static decimal AnnualBalanceUpdate(decimal balance) => balance += Interest(balance);

    public static int YearsBeforeDesiredBalance(decimal balance, decimal targetBalance)
    {
        var years = 0;
        do
        {
            balance = AnnualBalanceUpdate(balance);
            years += 1;
        } while (balance < targetBalance);

        return years;
    }
}
