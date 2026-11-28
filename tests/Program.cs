using OneGTMLab.SalesVelocity;
var fail = 0;
void Check(string name, bool ok) { Console.WriteLine((ok ? "ok   " : "FAIL ") + name); if (!ok) fail++; }
Check("velocity formula", Math.Abs(Velocity.PerDay(40, 0.25, 18000, 60) - 3000) < 1e-9);
Check("zero win rate", Velocity.PerDay(40, 0, 18000, 60) == 0);
Check("bad win rate rejected", Throws(() => Velocity.PerDay(1, 1.5, 1, 1)));
Check("bad cycle rejected", Throws(() => Velocity.PerDay(1, 0.5, 1, 0)));
var w = Velocity.WhatIf(40, 0.25, 18000, 60, 0.10);
Check("four levers", w.Count == 4);
Check("shorter cycle is the biggest single lever", w[0].Name == "shorter cycle" && Math.Abs(w[0].Gain - (1 / 0.9 - 1)) < 1e-9);
Check("others gain exactly the pct", Math.Abs(w.First(l => l.Name == "bigger deals").Gain - 0.10) < 1e-9);
static bool Throws(Action a) { try { a(); return false; } catch (ArgumentOutOfRangeException) { return true; } }
return fail;
