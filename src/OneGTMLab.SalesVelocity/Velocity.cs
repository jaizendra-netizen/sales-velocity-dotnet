namespace OneGTMLab.SalesVelocity;

public sealed record Lever(string Name, double Velocity, double Gain);

public static class Velocity
{
    /// <summary>Revenue per day: opportunities x win rate (0 to 1) x average deal size / sales cycle in days.</summary>
    public static double PerDay(double opportunities, double winRate, double averageDeal, double cycleDays)
    {
        if (opportunities < 0 || averageDeal < 0) throw new ArgumentOutOfRangeException(nameof(opportunities), "counts and deal size cannot be negative");
        if (winRate < 0 || winRate > 1) throw new ArgumentOutOfRangeException(nameof(winRate), "win rate is a fraction between 0 and 1");
        if (cycleDays <= 0) throw new ArgumentOutOfRangeException(nameof(cycleDays), "cycle must be at least 1 day");
        return opportunities * winRate * averageDeal / cycleDays;
    }

    /// <summary>What happens to velocity if each lever alone improves by pct (0.10 = 10 percent; the cycle gets shorter).</summary>
    public static IReadOnlyList<Lever> WhatIf(double opportunities, double winRate, double averageDeal, double cycleDays, double pct = 0.10)
    {
        var baseV = PerDay(opportunities, winRate, averageDeal, cycleDays);
        double G(double v) => baseV == 0 ? 0 : (v - baseV) / baseV;
        var list = new List<Lever>
        {
            new("more opportunities", PerDay(opportunities * (1 + pct), winRate, averageDeal, cycleDays), 0),
            new("higher win rate", PerDay(opportunities, Math.Min(1, winRate * (1 + pct)), averageDeal, cycleDays), 0),
            new("bigger deals", PerDay(opportunities, winRate, averageDeal * (1 + pct), cycleDays), 0),
            new("shorter cycle", PerDay(opportunities, winRate, averageDeal, Math.Max(1, cycleDays * (1 - pct))), 0),
        };
        return list.Select(l => l with { Gain = G(l.Velocity) }).OrderByDescending(l => l.Gain).ToList();
    }
}
