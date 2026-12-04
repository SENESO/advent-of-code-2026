namespace AdventOfCode;

/// <summary>Day 4: Perilous Pier. Shortest instruction sequence the printer can repeat into each barcode.</summary>
public sealed class Day04 : ISolution
{
    public string Part1(string input) => Barcodes(input).Sum(barcode => Instructions(barcode)).ToString();

    public string Part2(string input) => Instructions(string.Concat(Barcodes(input))).ToString();

    private static string[] Barcodes(string input) =>
        input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    // The printer cuts the repetition off at the barcode's length, so the cheapest sequence is the shortest
    // period under which every readable color still lines up with itself.
    private static int Instructions(string barcode)
    {
        var color = new char[barcode.Length];
        for (var period = 1; period < barcode.Length; period++)
        {
            Array.Clear(color, 0, period);
            if (Repeats(barcode, period, color))
            {
                return period;
            }
        }

        return barcode.Length;
    }

    private static bool Repeats(string barcode, int period, char[] color)
    {
        for (var i = 0; i < barcode.Length; i++)
        {
            if (barcode[i] == '?')
            {
                continue;
            }

            var residue = i % period;
            if (color[residue] == '\0')
            {
                color[residue] = barcode[i];
            }
            else if (color[residue] != barcode[i])
            {
                return false;
            }
        }

        return true;
    }
}
