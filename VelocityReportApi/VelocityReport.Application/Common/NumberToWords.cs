namespace VelocityReport.Application.Common;

// Converts an amount to words using the Bangladeshi system (Thousand, Lakh, Crore).
// Example: 10000 -> "Ten Thousand Taka Only"
public static class NumberToWords
{
    private static readonly string[] Ones =
    {
        "", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten",
        "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen"
    };

    private static readonly string[] Tens =
    {
        "", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety"
    };

    public static string ToTakaWords(decimal amount)
    {
        amount = Math.Round(Math.Abs(amount), 2);
        var taka = (long)Math.Floor(amount);
        var paisa = (int)Math.Round((amount - taka) * 100);

        var result = (taka == 0 ? "Zero" : Convert(taka)) + " Taka";
        if (paisa > 0)
            result += " and " + Convert(paisa) + " Paisa";

        return result + " Only";
    }

    private static string Convert(long n)
    {
        if (n == 0) return "";

        var parts = new List<string>();

        var crore = n / 10_000_000; n %= 10_000_000;
        var lakh = n / 100_000; n %= 100_000;
        var thousand = n / 1_000; n %= 1_000;
        var hundred = n / 100; n %= 100;

        if (crore > 0) parts.Add(Convert(crore) + " Crore");
        if (lakh > 0) parts.Add(Below100(lakh) + " Lakh");
        if (thousand > 0) parts.Add(Below100(thousand) + " Thousand");
        if (hundred > 0) parts.Add(Ones[hundred] + " Hundred");
        if (n > 0) parts.Add(Below100(n));

        return string.Join(" ", parts);
    }

    private static string Below100(long n)
    {
        if (n < 20) return Ones[n];
        return Tens[n / 10] + (n % 10 > 0 ? " " + Ones[n % 10] : "");
    }
}
