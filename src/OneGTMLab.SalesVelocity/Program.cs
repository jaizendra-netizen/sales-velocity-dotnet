using System.Globalization;
using OneGTMLab.SalesVelocity;
// salesvelocity --opps 40 --win-rate 0.25 --deal 18000 --cycle 60 [--pct 0.1]
var o = new Dictionary<string, double>();
for (var i = 0; i < args.Length - 1; i += 2)
    if (args[i].StartsWith("--") && double.TryParse(args[i + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out var v)) o[args[i][2..]] = v;
if (!(o.ContainsKey("opps") && o.ContainsKey("win-rate") && o.ContainsKey("deal") && o.ContainsKey("cycle")))
{
    Console.Error.WriteLine("usage: salesvelocity --opps 40 --win-rate 0.25 --deal 18000 --cycle 60 [--pct 0.1]\nwin rate is a fraction (0.25 = 25 percent). More: https://www.onegtmlab.dev/glossary/sales-cycle");
    return 2;
}
var pct = o.TryGetValue("pct", out var p) ? p : 0.10;
try
{
    var v = Velocity.PerDay(o["opps"], o["win-rate"], o["deal"], o["cycle"]);
    Console.WriteLine($"sales velocity {v:F2} per day ({v * 30:F0} per 30 days)");
    foreach (var l in Velocity.WhatIf(o["opps"], o["win-rate"], o["deal"], o["cycle"], pct))
        Console.WriteLine($"  {l.Name,-20} {l.Velocity,12:F2}  {l.Gain:+0.0%;-0.0%}");
    return 0;
}
catch (ArgumentOutOfRangeException e) { Console.Error.WriteLine(e.Message); return 2; }
