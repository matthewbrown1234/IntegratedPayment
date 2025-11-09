namespace IntegratedPayment.Core.Utilities;

public static class DecimalExtensions
{
    public static decimal RoundDown(this decimal value, int decimalPlaces)
    {
        if (decimalPlaces < 0)
        {
            throw new ArgumentException("Decimal places must be non-negative.");
        }

        var factor = (decimal)Math.Pow(10, decimalPlaces);
        return Math.Floor(value * factor) / factor;
    }
}
