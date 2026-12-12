# advent-of-code-2026

My solutions for [Advent of Code 2026](https://adventofcode.com/2026), in C# on .NET 8. One `ISolution` per day, example-driven tests, and a small runner.

[![ci](https://github.com/SENESO/advent-of-code-2026/actions/workflows/ci.yml/badge.svg)](https://github.com/SENESO/advent-of-code-2026/actions/workflows/ci.yml)

## Run a day

```
dotnet run --project src/AdventOfCode -- 1
```

Reads `inputs/day01.txt` (personal puzzle input) and prints both answers.

## Progress

| Day | Part 1 | Part 2 |
| --- | --- | --- |
| 1 | 236505828 | 275757876 |
| 2 | 3415 | 5467 |
| 3 | 327 | 1242 |
| 4 | 7979 | 1724 |
| 5 | 25282 | 43083850 |
| 6 | 827 | 43,36 |
| 7 | 17147,16737 | 17124,14708 |
| 8 | dfkhtpfbdhtpvkpf | kfpvdhtpvkbdhtfp |
| 9 | 8013614396 | 8745620588 |
| 10 | 31990333440 | 705196800 |
| 11 | 5083369 | 175503000579814 |
| 12 | 902990780103374 | delivered |

## Notes

- All twelve days are solved, 24 stars.
- Day 12's second part is a delivery step with nothing left to compute, so the runner prints `delivered` for it.
- Puzzle inputs are personal and stay out of git, as adventofcode.com asks; only code and answers are published.
- Each day's tests encode the worked examples from the puzzle text, so a green run means the solution matches the puzzle's own arithmetic before it ever sees the real input.

## License

MIT, see [LICENSE](LICENSE).
