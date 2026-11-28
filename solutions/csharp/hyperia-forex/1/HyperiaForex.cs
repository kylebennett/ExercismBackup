using System;

public struct CurrencyAmount
{
    private decimal amount;
    private string currency;

    public override bool Equals(object obj)
    {
        if (obj == null || obj.GetType() != typeof(CurrencyAmount)) return false;
        var other = (CurrencyAmount)obj;
        return currency == other.currency && amount == other.amount;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(amount, currency);
    }

    public CurrencyAmount(decimal amount, string currency)
    {
        this.amount = amount;
        this.currency = currency;
    }

    public static bool operator == (CurrencyAmount a, CurrencyAmount b)
    {
        if (a.currency != b.currency) throw new ArgumentException();
        return a.Equals(b);
    }

    public static bool operator != (CurrencyAmount a, CurrencyAmount b)
    {
        if (a.currency != b.currency) throw new ArgumentException();
        return !a.Equals(b);
    }

    public static bool operator > (CurrencyAmount a, CurrencyAmount b)
    {
        if (a.currency != b.currency) throw new ArgumentException();
        return a.amount > b.amount;
    }

    public static bool operator < (CurrencyAmount a, CurrencyAmount b)
    {
        if (a.currency != b.currency) throw new ArgumentException();
        return a.amount < b.amount;
    }

    public static CurrencyAmount operator + (CurrencyAmount a, CurrencyAmount b)
    {
        if (a.currency != b.currency) throw new ArgumentException();
        return new CurrencyAmount(a.amount + b.amount, a.currency);
    }
    
    public static CurrencyAmount operator - (CurrencyAmount a, CurrencyAmount b)
    {
        if (a.currency != b.currency) throw new ArgumentException();
        return new CurrencyAmount(a.amount - b.amount, a.currency);
    }
    
    public static CurrencyAmount operator * (CurrencyAmount a, decimal mult) => new(a.amount * mult, a.currency);
    
    public static CurrencyAmount operator / (CurrencyAmount a, decimal div) => new(a.amount / div, a.currency);

    public static explicit operator double(CurrencyAmount curr) => (double)curr.amount;

    public static implicit operator decimal(CurrencyAmount curr) => curr.amount;
}
