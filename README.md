# sales-velocity-dotnet

A small .NET library and command-line tool that works out [sales velocity](https://www.onegtmlab.dev/glossary/sales-cycle)
(revenue per day) from four numbers, then shows which lever moves it most. Offline, no dependencies.
Built by [OneGTMLab](https://www.onegtmlab.dev/glossary/sales-cycle) (GTM engineering for B2B teams).

velocity = opportunities x win rate x average deal / sales cycle (days)

## Install

```bash
dotnet tool install -g OneGTMLab.SalesVelocity     # command: salesvelocity
dotnet add package OneGTMLab.SalesVelocity          # use Velocity.PerDay / Velocity.WhatIf from code
```

## Use

```bash
salesvelocity --opps 40 --win-rate 0.25 --deal 18000 --cycle 60
# sales velocity 3000.00 per day (90000 per 30 days)
#   shorter cycle            3333.33  +11.1%
#   more opportunities       3300.00  +10.0%
#   ...
```

The what-if table improves each lever alone by 10 percent (change it with `--pct`). A shorter cycle gains slightly more
than the other three because it divides. See the [sales cycle glossary entry](https://www.onegtmlab.dev/glossary/sales-cycle).

## Test

```bash
dotnet run --project tests
```
