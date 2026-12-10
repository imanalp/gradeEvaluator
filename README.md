# C# Grade Evaluator

A console exercise that maps an integer score to a descriptive grade using `if`/`else if`. The intended input range is 0–100.

## Run locally

1. Clone this repository and open `gradeEvaluator.slnx` in a version of Visual Studio that supports the solution format.
2. Install the .NET Framework 4.7.2 targeting pack if Visual Studio requests it.
3. Run with **Ctrl+F5** and follow the console prompts.

Source: [Program.cs](gradeEvaluator/Program.cs).

## Example

```text
Input: 87
Output: Good
```

## Behavior and limitations

Grade bands: 0–59 Fail, 60–69 Below Average, 70–79 Average, 80–89 Good, and 90–100 Excellent.

Known limitations: negative integers currently return `Fail`, numbers above 100 return `out of range`, and non-integer input is not handled.

## License

MIT, as noted in the previous README. No separate `LICENSE` file is currently included.
