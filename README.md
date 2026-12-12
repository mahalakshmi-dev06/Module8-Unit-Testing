# Module 8 — Unit Testing

A shopping-cart discount calculator with a full xUnit suite covering rules, rounding and
invalid input.

**Built by [Mahalakshmi D](https://github.com/mahalakshmi-dev06)**

[![CI](https://github.com/mahalakshmi-dev06/Module8-Unit-Testing/actions/workflows/ci.yml/badge.svg)](https://github.com/mahalakshmi-dev06/Module8-Unit-Testing/actions/workflows/ci.yml)

## Rules under test

| Rule | Behaviour |
| --- | --- |
| Premium customer | 10% off |
| Bulk order | Extra 5% when the cart has 10+ units |
| Stacking | The bulk discount applies to the already-discounted amount |
| Rounding | Result is rounded to two decimals |
| Invalid input | Negative price or quantity ≤ 0 throws `ArgumentOutOfRangeException` |

## Test coverage

13 test cases across 10 methods:

- full price for a regular customer
- 10% premium discount
- bulk discount boundary — 9, 10 and 20 units (`[Theory]`)
- premium + bulk stacking → 4275 from 10 × ₹500
- two-decimal rounding
- zero-priced product
- a 100-unit premium order
- zero and negative quantity (`[Theory]`)
- negative price
- single unit without bulk discount

## Run

```bash
dotnet test
```

```
Passed!  - Failed: 0, Passed: 13, Skipped: 0, Total: 13
```

Open `ShoppingCart.sln` in Visual Studio and use **Test → Run All Tests** to see the same
results in Test Explorer.

## Project structure

```
ShoppingCart.sln
src/ShoppingApp/
  ShoppingApp.csproj
  DiscountCalculator.cs        # code under test
tests/ShoppingApp.Tests/
  ShoppingApp.Tests.csproj
  DiscountCalculatorTests.cs   # [Fact] and [Theory] tests
```

Part of the C# module series: [1](https://github.com/mahalakshmi-dev06/Module1-Payment-Processing-System) ·
[2](https://github.com/mahalakshmi-dev06/Module2-Sales-Analytics) ·
[5](https://github.com/mahalakshmi-dev06/Module5-Customer-Order-Tracking) ·
[6](https://github.com/mahalakshmi-dev06/Module6-Student-Directory-API) ·
[8](https://github.com/mahalakshmi-dev06/Module8-Unit-Testing) ·
[9](https://github.com/mahalakshmi-dev06/Module9-Structured-Logging)
