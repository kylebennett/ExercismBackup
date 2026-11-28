using System;
using System.Globalization;

class WeighingMachine(int precision)
{
    public int Precision { get; } = precision;

    private double _weight;

    public double Weight
    {
        get => _weight;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            _weight = value;
        }
    }

    public double TareAdjustment { get; set; } = 5;
    
    public string DisplayWeight =>$"{string.Format(new NumberFormatInfo {NumberDecimalDigits = Precision}, "{0:F}", Weight - TareAdjustment)} kg";
}
