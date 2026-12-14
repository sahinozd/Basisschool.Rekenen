using System.Globalization;
using System.Text.RegularExpressions;

namespace BasisschoolRekenen_WinUI;

public enum ExerciseKind
{
    Add,
    Subtract,
    AddTens,
    SubtractFromTens,
    PlaceValue,
    Clock,
    DigitalClock,
    Calendar,
    CoinValue,
    CoinTotal,
    Pay,
    Tables,
    Multiply,
    MultiplyTens,
    Divide,
    WrittenAdd,
    WrittenSubtract,
    WrittenMultiply,
    Remainder,
    LongDivision,
    MoneyMath,
    DecimalAdd,
    DecimalSubtract,
    DecimalMultiply,
    DecimalDivide,
    DecimalRound,
    Length,
    Weight,
    DecimalToFraction,
    WholeToFraction,
    SimplifyFraction,
    MixedToFraction,
    DivisionToFraction,
    CommonDenominator,
    FractionMath,
    Percent,
    WordProblem,
    NumberLine,
    CompareOrder,
    Shapes,
    Symmetry,
    PracticalMeasure,
    Perimeter,
    Area,
    Volume,
    Temperature,
    MapsScale,
    Ratios,
    Speed,
    Graphs,
    Budget,
    CriticalReasoning
}

public sealed record Exercise(ExerciseKind Kind, string Name, string Category, string Icon, int MinimumGroup)
{
    /// <summary>
    /// Returns the name shown for this exercise.
    /// </summary>
    /// <returns>The exercise name.</returns>
    public override string ToString()
    {
        return Name;
    }
}

public enum AnswerResult
{
    Correct,
    Incorrect,
    Invalid
}

public abstract record AnswerRule
{
    public abstract string Example { get; }

    /// <summary>
    /// Checks whether an answer is correct, incorrect or invalid.
    /// </summary>
    /// <param name="text">The answer entered by the player.</param>
    /// <returns>The result of checking the answer.</returns>
    public abstract AnswerResult Check(string text);

    /// <summary>
    /// Returns an example answer for the selected language.
    /// </summary>
    /// <param name="english">Whether to use English instead of Dutch.</param>
    /// <returns>An example answer accepted by this rule.</returns>
    public virtual string ExampleFor(bool english)
    {
        return Example;
    }
}

public sealed record NumberAnswer(decimal Value) : AnswerRule
{
    public override string Example =>
        Value.ToString("0.############################", CultureInfo.GetCultureInfo("nl-NL"));

    /// <summary>
    /// Formats the example number for the selected language.
    /// </summary>
    /// <param name="english">Whether to use English number formatting instead of Dutch formatting.</param>
    /// <returns>The example number as text.</returns>
    public override string ExampleFor(bool english)
    {
        return Value.ToString("0.############################",
            CultureInfo.GetCultureInfo(english ? "en-US" : "nl-NL"));
    }

    /// <summary>
    /// Checks a numeric answer, accepting a comma or a point as the decimal separator.
    /// </summary>
    /// <param name="text">The numeric answer entered by the player.</param>
    /// <returns>Whether the answer is correct, incorrect or invalid.</returns>
    public override AnswerResult Check(string text)
    {
        var normalized = text.Trim().Replace('.', ',');
        if (!decimal.TryParse(normalized, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.GetCultureInfo("nl-NL"), out var actual))
        {
            return AnswerResult.Invalid;
        }

        return actual == Value ? AnswerResult.Correct : AnswerResult.Incorrect;
    }
}

public sealed record FractionAnswer(int Numerator, int Denominator, bool Simplified = false, bool Improper = false)
    : AnswerRule
{
    public override string Example => $"{Numerator}/{Denominator}";

    /// <summary>
    /// Checks whether the answer is an equivalent fraction and meets any required form.
    /// </summary>
    /// <param name="text">The fraction or whole number entered by the player.</param>
    /// <returns>Whether the answer is correct, incorrect or invalid.</returns>
    public override AnswerResult Check(string text)
    {
        if (!Fractions.TryRead(text, out var numerator, out var denominator))
        {
            return AnswerResult.Invalid;
        }

        var equivalent = (long)numerator * Denominator == (long)Numerator * denominator;
        var simplified = !Simplified || Fractions.Gcd(numerator, denominator) == 1;
        var improper = !Improper || (numerator >= denominator && Regex.IsMatch(text.Trim(), @"^\d+\s*/\s*\d+$"));
        return equivalent && simplified && improper ? AnswerResult.Correct : AnswerResult.Incorrect;
    }
}

public sealed record RemainderAnswer(int Quotient, int Remainder) : AnswerRule
{
    public override string Example => $"{Quotient} rest {Remainder}";

    /// <summary>
    /// Returns an example quotient and remainder in the selected language.
    /// </summary>
    /// <param name="english">Whether to use English instead of Dutch.</param>
    /// <returns>The example quotient and remainder as text.</returns>
    public override string ExampleFor(bool english)
    {
        return english ? $"{Quotient} remainder {Remainder}" : Example;
    }

    /// <summary>
    /// Checks both the quotient and the remainder.
    /// </summary>
    /// <param name="text">The quotient and remainder, separated by a supported word or semicolon.</param>
    /// <returns>Whether the answer is correct, incorrect or invalid.</returns>
    public override AnswerResult Check(string text)
    {
        var match = Regex.Match(text.Trim(), @"^(\d+)\s*(?:rest|remainder|r|;)\s*(\d+)$", RegexOptions.IgnoreCase);
        if (!match.Success || !int.TryParse(match.Groups[1].Value, out var quotient) ||
            !int.TryParse(match.Groups[2].Value, out var remainder))
        {
            return AnswerResult.Invalid;
        }

        return quotient == Quotient && remainder == Remainder ? AnswerResult.Correct : AnswerResult.Incorrect;
    }
}

public sealed record TimeAnswer(int Hour, int Minute) : AnswerRule
{
    public override string Example => $"{Hour:00}:{Minute:00}";

    /// <summary>
    /// Checks a clock answer written as a spoken time or in hours and minutes.
    /// </summary>
    /// <param name="text">The time entered by the player.</param>
    /// <returns>Whether the answer is correct, incorrect or invalid.</returns>
    public override AnswerResult Check(string text)
    {
        if (ClockWords.TryRead(text, out var spokenHour, out var spokenMinute))
        {
            return spokenHour == Hour && spokenMinute == Minute ? AnswerResult.Correct : AnswerResult.Incorrect;
        }

        if (!ClockWords.TryReadDigital(text, out var hour, out var minute))
        {
            return AnswerResult.Invalid;
        }

        var clockHour = (hour + 11) % 12 + 1;
        return clockHour == Hour && minute == Minute ? AnswerResult.Correct : AnswerResult.Incorrect;
    }
}

public sealed record DigitalTimeAnswer(int Hour, int Minute) : AnswerRule
{
    public override string Example => $"{Hour:00}:{Minute:00}";

    public override AnswerResult Check(string text)
    {
        if (!ClockWords.TryReadDigital(text, out var hour, out var minute))
        {
            return AnswerResult.Invalid;
        }

        return hour == Hour && minute == Minute ? AnswerResult.Correct : AnswerResult.Incorrect;
    }
}

public sealed record PaymentAnswer(int Cents, IReadOnlyList<int> Denominations) : AnswerRule
{
    public override string Example
    {
        get
        {
            var remaining = Cents;
            var coins = new List<int>();
            foreach (var denomination in Denominations.OrderDescending())
            {
                while (remaining >= denomination)
                {
                    coins.Add(denomination);
                    remaining -= denomination;
                }
            }

            return string.Join(";", coins);
        }
    }

    /// <summary>
    /// Checks whether the selected denominations add up to the requested amount.
    /// </summary>
    /// <param name="text">The selected denominations in cents, separated by semicolons.</param>
    /// <returns>Whether the payment is correct, incorrect or invalid.</returns>
    public override AnswerResult Check(string text)
    {
        var pieces = text.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (pieces.Length == 0)
        {
            return AnswerResult.Invalid;
        }

        long total = 0;
        foreach (var piece in pieces)
        {
            if (!int.TryParse(piece, out var denomination) || !Denominations.Contains(denomination))
            {
                return AnswerResult.Invalid;
            }

            total += denomination;
        }

        return total == Cents ? AnswerResult.Correct : AnswerResult.Incorrect;
    }
}

public sealed record SelectionAnswer(IReadOnlyList<string> CorrectValues, IReadOnlyList<string> AllowedValues)
    : AnswerRule
{
    public override string Example => string.Join(";", CorrectValues);

    /// <summary>
    /// Checks that the selected values are valid and match all correct choices.
    /// </summary>
    /// <param name="text">The selected values, separated by semicolons.</param>
    /// <returns>Whether the selection is correct, incorrect or invalid.</returns>
    public override AnswerResult Check(string text)
    {
        var values = text.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (values.Length == 0 || values.Distinct().Count() != values.Length ||
            values.Any(value => !AllowedValues.Contains(value)))
        {
            return AnswerResult.Invalid;
        }

        return values.Length == CorrectValues.Count && values.All(CorrectValues.Contains)
            ? AnswerResult.Correct
            : AnswerResult.Incorrect;
    }
}

// Label is consumed by the WinUI project; this file is also linked into the tests.
// ReSharper disable once NotAccessedPositionalProperty.Global
public enum ShapeDiagram
{
    Triangle, Square, Rectangle, Circle, Cube, Pyramid, Cylinder, Sphere
}

public sealed record MirrorDiagram(IReadOnlyList<string> Rows, bool HorizontalAxis);

public sealed record SelectionOption(
    string Value, string Label, ShapeDiagram? Shape = null, MirrorDiagram? Mirror = null);

public sealed record CalculationOperands(int Left, int Right);

public sealed record RulerDiagram(int Start, int End, string Unit);

public sealed record RectangleGridDiagram(decimal Length, decimal Width, string Unit);

public enum MapPlaceKind { Park, Library, School, Shop }

public sealed record MapPlace(MapPlaceKind Kind, int Row, int Column);

public sealed record MapDiagram(IReadOnlyList<MapPlace> Places);

public sealed record PlaceValueAnswer(int Value) : AnswerRule
{
    private IReadOnlyList<int> Parts
    {
        get
        {
            var remaining = Value;
            var place = 1;
            var parts = new List<int>();
            while (remaining > 0)
            {
                var part = remaining % 10 * place;
                if (part != 0)
                {
                    parts.Add(part);
                }

                remaining /= 10;
                place *= 10;
            }

            parts.Reverse();
            return parts;
        }
    }

    public override string Example => string.Join(" + ", Parts);

    /// <summary>
    /// Checks the nonzero place value parts of the number, regardless of their order.
    /// </summary>
    /// <param name="text">The place value parts, separated by plus signs.</param>
    /// <returns>Whether the answer is correct, incorrect or invalid.</returns>
    public override AnswerResult Check(string text)
    {
        var pieces = text.Split('+', StringSplitOptions.TrimEntries);
        var actual = new List<int>();
        foreach (var piece in pieces)
        {
            if (!int.TryParse(piece, NumberStyles.None, CultureInfo.InvariantCulture, out var value))
            {
                return AnswerResult.Invalid;
            }

            if (value != 0)
            {
                actual.Add(value);
            }
        }

        return actual.Order().SequenceEqual(Parts.Order()) ? AnswerResult.Correct : AnswerResult.Incorrect;
    }
}

public sealed record CommonDenominatorAnswer(int Numerator1, int Denominator1, int Numerator2, int Denominator2)
    : AnswerRule
{
    public override string Example
    {
        get
        {
            var common = Denominator1 / Fractions.Gcd(Denominator1, Denominator2) * Denominator2;
            return
                $"{Numerator1 * (common / Denominator1)}/{common} en {Numerator2 * (common / Denominator2)}/{common}";
        }
    }

    /// <summary>
    /// Returns an example pair of equivalent fractions in the selected language.
    /// </summary>
    /// <param name="english">Whether to join the fractions using English instead of Dutch.</param>
    /// <returns>The example pair as text.</returns>
    public override string ExampleFor(bool english)
    {
        return english ? Example.Replace(" en ", " and ") : Example;
    }

    /// <summary>
    /// Checks that both fractions are equivalent to the originals and share a denominator.
    /// </summary>
    /// <param name="text">The two fractions, separated by a supported word or semicolon.</param>
    /// <returns>Whether the answer is correct, incorrect or invalid.</returns>
    public override AnswerResult Check(string text)
    {
        var parts = Regex.Split(text.Trim(), @"\s+(?:en|and)\s+|\s*;\s*", RegexOptions.IgnoreCase);
        if (parts.Length != 2 || !Fractions.TryRead(parts[0], out var a, out var b) ||
            !Fractions.TryRead(parts[1], out var c, out var d))
        {
            return AnswerResult.Invalid;
        }

        return b == d && (long)a * Denominator1 == (long)Numerator1 * b &&
               (long)c * Denominator2 == (long)Numerator2 * d
            ? AnswerResult.Correct
            : AnswerResult.Incorrect;
    }
}

public static class Fractions
{
    /// <summary>
    /// Reads a whole number, fraction or mixed number into a numerator and denominator.
    /// </summary>
    /// <param name="text">The nonnegative number or fraction to read.</param>
    /// <param name="numerator">The resulting numerator when the text is valid.</param>
    /// <param name="denominator">The resulting denominator when the text is valid.</param>
    /// <returns>True when the text can be read as a supported number or fraction, otherwise false.</returns>
    public static bool TryRead(string text, out int numerator, out int denominator)
    {
        numerator = 0;
        denominator = 0;
        var value = text.Trim();
        if (int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out numerator))
        {
            denominator = 1;
            return true;
        }

        var match = Regex.Match(value, @"^(?:(\d+)\s+)?(\d+)\s*/\s*(\d+)$");
        if (!match.Success || !int.TryParse(match.Groups[2].Value, out var part) ||
            !int.TryParse(match.Groups[3].Value, out denominator) || denominator <= 0 ||
            (match.Groups[1].Success && !int.TryParse(match.Groups[1].Value, out _)))
        {
            return false;
        }

        var whole = match.Groups[1].Success ? int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture) : 0;
        var combined = (long)whole * denominator + part;
        if (combined > int.MaxValue)
        {
            return false;
        }

        numerator = (int)combined;
        return true;
    }

    /// <summary>
    /// Finds the greatest common divisor of two integers.
    /// </summary>
    /// <param name="a">The first integer.</param>
    /// <param name="b">The second integer.</param>
    /// <returns>The nonnegative greatest common divisor.</returns>
    public static int Gcd(int a, int b)
    {
        while (b != 0)
        {
            (a, b) = (b, a % b);
        }

        return Math.Abs(a);
    }
}

public sealed record ExerciseQuestion(
    string Prompt,
    string Instruction,
    string Hint,
    AnswerRule Answer,
    int? ClockHour = null,
    int? ClockMinute = null,
    IReadOnlyList<int>? Coins = null,
    // PaymentOptions is consumed by the WinUI project, not the linked tests.
    // ReSharper disable once NotAccessedPositionalProperty.Global
    IReadOnlyList<int>? PaymentOptions = null,
    string? WorkLayout = null,
    IReadOnlyList<ClockChoice>? ClockChoices = null,
    IReadOnlyList<int>? CoinChoices = null,
    IReadOnlyList<SelectionOption>? SelectionOptions = null,
    CalculationOperands? Operands = null,
    RulerDiagram? Ruler = null,
    RectangleGridDiagram? RectangleGrid = null,
    MapDiagram? Map = null,
    QuestionTable? Table = null);

/// <summary>
/// A small data table shown below the question, such as a ratio table.
/// </summary>
/// <param name="Rows">The cells per row. The first cell of each row is a label.</param>
/// <param name="HasHeaderRow">Whether the first row contains column headings.</param>
public sealed record QuestionTable(string[][] Rows, bool HasHeaderRow = false);

/// <summary>
/// Lays out question text so long questions stay readable.
/// </summary>
public static partial class PromptLayout
{
    private const int LongPromptLength = 80;

    /// <summary>
    /// Puts every sentence of a long single-line question on its own line, and keeps
    /// amounts together with their euro sign or unit so they never wrap apart.
    /// Questions that already contain line breaks keep their own layout.
    /// </summary>
    /// <param name="prompt">The question text.</param>
    /// <returns>The question text with line breaks between sentences.</returns>
    public static string Format(string prompt)
    {
        ArgumentNullException.ThrowIfNull(prompt);
        var text = AmountSpace().Replace(prompt, " ");
        if (text.Length < LongPromptLength || text.Contains('\n'))
        {
            return text;
        }

        return SentenceBreak().Replace(text, "\n");
    }

    // A sentence ends with . ? or !, optionally followed by a closing quote,
    // and the next one starts with a capital, a digit, a euro sign or an opening quote.
    [GeneratedRegex(@"(?<=[.?!]'?) +(?=[\p{Lu}\d€'])")]
    private static partial Regex SentenceBreak();

    // The space after a euro sign, or between a number and a short unit.
    [GeneratedRegex(@"(?<=€) (?=\d)|(?<=\d) (?=(?:km|cm|mm|m|kg|g|L|ml|cl|dl|°C)\b)")]
    private static partial Regex AmountSpace();
}

public sealed record ClockChoice(int Hour, int Minute)
{
    public string Value => $"{Hour:00}:{Minute:00}";
}

public static class Exercises
{
    private static readonly Exercise[] Catalog =
    [
        new(ExerciseKind.Add, "Optellen", "Getallen", "\uE948", 3),
        new(ExerciseKind.Subtract, "Aftrekken", "Getallen", "\uE949", 3),
        new(ExerciseKind.AddTens, "Tientallen optellen", "Getallen", "\uE948", 4),
        new(ExerciseKind.SubtractFromTens, "Aftrekken van tientallen", "Getallen", "\uE949", 4),
        new(ExerciseKind.PlaceValue, "Plaatswaarde", "Getallen", "\uE8EF", 3),
        new(ExerciseKind.WordProblem, "Verhaalsommen", "Verhalen", "\uE736", 3),
        new(ExerciseKind.Clock, "Klokkijken", "Tijd", "\uE916", 3),
        new(ExerciseKind.Calendar, "Kalender en tijd", "Tijd", "\uE787", 3),
        new(ExerciseKind.CoinValue, "Geld herkennen", "Geld", "\uE8C7", 3),
        new(ExerciseKind.CoinTotal, "Geld tellen", "Geld", "\uE8C7", 3),
        new(ExerciseKind.Pay, "Gepast betalen", "Geld", "\uE7BF", 3),
        new(ExerciseKind.Tables, "Tafels", "Keer en delen", "\uE947", 4),
        new(ExerciseKind.Multiply, "Vermenigvuldigen", "Keer en delen", "\uE947", 4),
        new(ExerciseKind.MultiplyTens, "Keer met tientallen", "Keer en delen", "\uE947", 5),
        new(ExerciseKind.Divide, "Delen", "Keer en delen", "\uE94A", 4),
        new(ExerciseKind.WrittenAdd, "Optellen onder elkaar", "Schriftelijk", "\uE70F", 4),
        new(ExerciseKind.WrittenSubtract, "Aftrekken onder elkaar", "Schriftelijk", "\uE70F", 4),
        new(ExerciseKind.DigitalClock, "Digitale klok", "Tijd", "\uE916", 4),
        new(ExerciseKind.Length, "Lengtematen", "Meten", "\uED5E", 4),
        new(ExerciseKind.Weight, "Gewichtsmaten", "Meten", "\uED5E", 4),
        new(ExerciseKind.WrittenMultiply, "Vermenigvuldigen onder elkaar", "Schriftelijk", "\uE70F", 5),
        new(ExerciseKind.Remainder, "Delen met rest", "Keer en delen", "\uE94A", 5),
        new(ExerciseKind.LongDivision, "Staartdelen", "Schriftelijk", "\uE70F", 5),
        new(ExerciseKind.MoneyMath, "Rekenen met geld", "Geld", "\uE8C7", 5),
        new(ExerciseKind.DecimalAdd, "Kommagetallen optellen", "Kommagetallen", "\uE948", 6),
        new(ExerciseKind.DecimalSubtract, "Kommagetallen aftrekken", "Kommagetallen", "\uE949", 6),
        new(ExerciseKind.DecimalMultiply, "Keer met kommagetallen", "Kommagetallen", "\uE947", 5),
        new(ExerciseKind.DecimalDivide, "Delen met kommagetallen", "Kommagetallen", "\uE94A", 5),
        new(ExerciseKind.DecimalRound, "Kommagetallen afronden", "Kommagetallen", "\uE8EF", 5),
        new(ExerciseKind.DecimalToFraction, "Kommagetal naar breuk", "Breuken", "\uEB05", 5),
        new(ExerciseKind.WholeToFraction, "Heel getal naar breuk", "Breuken", "\uEB05", 5),
        new(ExerciseKind.SimplifyFraction, "Breuken vereenvoudigen", "Breuken", "\uEB05", 5),
        new(ExerciseKind.MixedToFraction, "Gemengde breuk omzetten", "Breuken", "\uEB05", 6),
        new(ExerciseKind.DivisionToFraction, "Deling naar breuk", "Breuken", "\uEB05", 6),
        new(ExerciseKind.CommonDenominator, "Gelijknamig maken", "Breuken", "\uEB05", 6),
        new(ExerciseKind.FractionMath, "Rekenen met breuken", "Breuken", "\uEB05", 6),
        new(ExerciseKind.Percent, "Procenten", "Procenten", "\uE94C", 7),
        new(ExerciseKind.NumberLine, "Getallenlijn", "Getallen", "\uED5E", 3),
        new(ExerciseKind.CompareOrder, "Vergelijken en ordenen", "Getallen", "\uE8CB", 3),
        new(ExerciseKind.Shapes, "Vormen", "Meetkunde", "\uEA3A", 3),
        new(ExerciseKind.Symmetry, "Spiegelen en symmetrie", "Meetkunde", "\uE8AB", 3),
        new(ExerciseKind.PracticalMeasure, "Meten met een liniaal", "Meten", "\uED5E", 3),
        new(ExerciseKind.Perimeter, "Omtrek", "Meten", "\uE741", 5),
        new(ExerciseKind.Area, "Oppervlakte", "Meten", "\uF0E2", 5),
        new(ExerciseKind.Volume, "Inhoud", "Meten", "\uE7B8", 5),
        new(ExerciseKind.Temperature, "Temperatuur", "Meten", "\uE706", 5),
        new(ExerciseKind.MapsScale, "Plattegronden en schaal", "Meetkunde", "\uE816", 5),
        new(ExerciseKind.Ratios, "Verhoudingstabellen", "Verhoudingen", "\uE94A", 7),
        new(ExerciseKind.Speed, "Snelheid", "Meten", "\uEC4A", 7),
        new(ExerciseKind.Graphs, "Grafieken en tabellen", "Gegevens", "\uE9D2", 7),
        new(ExerciseKind.Budget, "Budgetteren", "Geld", "\uE8C7", 7),
        new(ExerciseKind.CriticalReasoning, "Kritisch redeneren", "Verhalen", "\uEA80", 7)
    ];

    /// <summary>
    /// Returns the exercises available to a group, with names in the selected language.
    /// </summary>
    /// <param name="group">The school group, from 3 through 8.</param>
    /// <param name="english">Whether to use English names instead of Dutch names.</param>
    /// <returns>The exercises available to the selected group.</returns>
    public static IReadOnlyList<Exercise> ForGroup(int group, bool english = false)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(group, 3);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(group, 8);
        return Catalog.Where(exercise => exercise.MinimumGroup <= group).Select(exercise =>
            english
                ? exercise with { Name = EnglishName(exercise.Kind), Category = EnglishCategory(exercise.Category) }
                : exercise).ToArray();
    }

    /// <summary>
    /// Creates a question for the selected group, level and exercise.
    /// </summary>
    /// <param name="group">The school group, from 3 through 8.</param>
    /// <param name="level">The difficulty level, from 1 through 3.</param>
    /// <param name="exercise">An exercise available to the selected group.</param>
    /// <param name="random">The random number source, or null to use the shared source.</param>
    /// <param name="table">An optional multiplication table for a tables exercise.</param>
    /// <param name="factor">An optional factor from 1 through 10 for a tables exercise.</param>
    /// <param name="english">Whether to use English question text instead of Dutch.</param>
    /// <returns>The generated question, its answer rule and any required choices or working details.</returns>
    public static ExerciseQuestion Create(int group, int level, Exercise exercise, Random? random = null,
        int? table = null, int? factor = null, bool english = false)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(level, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(level, 3);
        if (!ForGroup(group).Contains(exercise) && !ForGroup(group, true).Contains(exercise))
        {
            throw new ArgumentException("Deze oefening is niet beschikbaar voor deze groep.", nameof(exercise));
        }

        if (table.HasValue && (exercise.Kind != ExerciseKind.Tables || table < 1 || table > (group == 4 ? 10 : 20)))
        {
            throw new ArgumentOutOfRangeException(nameof(table));
        }

        if (factor.HasValue && (exercise.Kind != ExerciseKind.Tables || factor < 1 || factor > 10))
        {
            throw new ArgumentOutOfRangeException(nameof(factor));
        }

        var r = random ?? Random.Shared;
        var max = group switch { 3 => 20, 4 => 100, 5 => 1000, 6 => 10000, 7 => 100000, _ => 1000000 };
        max = level switch { 1 => max / 2, 2 => max * 3 / 4, _ => max };
        int a, b;
        decimal x;

        string L(string dutch, string translated)
        {
            return english ? translated : dutch;
        }

        string Dutch(decimal value)
        {
            return value.ToString("0.############################",
                CultureInfo.GetCultureInfo(english ? "en-US" : "nl-NL"));
        }

        string Euro(int cents)
        {
            return (cents / 100m).ToString("0.00", CultureInfo.GetCultureInfo(english ? "en-US" : "nl-NL"));
        }

        string UnitName(string symbol)
        {
            return symbol switch
            {
                "km" => L("kilometer", "kilometre"),
                "m" => L("meter", "metre"),
                "dm" => L("decimeter", "decimetre"),
                "cm" => L("centimeter", "centimetre"),
                "mm" => L("millimeter", "millimetre"),
                "kg" => L("kilogram", "kilogram"),
                "g" => L("gram", "gram"),
                "mg" => L("milligram", "milligram"),
                _ => throw new ArgumentOutOfRangeException(nameof(symbol))
            };
        }

        ExerciseQuestion Number(string prompt, decimal answer, string hint)
        {
            return new ExerciseQuestion(prompt, L("Vul je antwoord in.", "Enter your answer."), hint,
                new NumberAnswer(answer));
        }

        ExerciseQuestion Written(int left, int right, string operation, int answer, string hint)
        {
            return new ExerciseQuestion(L("Reken onder elkaar uit.", "Calculate using columns."),
                L("Gebruik het kladblok als je wilt. Vul hieronder je antwoord in.",
                    "Use the scratchpad if you like. Enter your answer below."), hint,
                new NumberAnswer(answer), WorkLayout: FormatWritten(left.ToString(), right.ToString(), operation));
        }

        ExerciseQuestion Fraction(string prompt, int numerator, int denominator, string hint,
            bool exactDenominator = false)
        {
            return new ExerciseQuestion(prompt,
                L("Schrijf je antwoord als breuk, bijvoorbeeld 1/2.",
                    "Write your answer as a fraction, for example 1/2."), hint,
                exactDenominator
                    ? new DenominatorAnswer(numerator, denominator)
                    : new FractionAnswer(numerator, denominator));
        }

        switch (exercise.Kind)
        {
            case ExerciseKind.Add:
            case ExerciseKind.WrittenAdd:
                a = group < 5 ? r.Next(max + 1) : r.Next(max / 5, max * 3 / 4 + 1);
                b = group < 5 ? r.Next(max - a + 1) : r.Next(max / 10, max - a + 1);
                if (exercise.Kind == ExerciseKind.WrittenAdd)
                {
                    return Written(a, b, "+", a + b,
                        L("Tel eerst de eenheden en daarna de tientallen.", "Add the ones first, then the tens."));
                }

                return Number($"{a} + {b} = ?", a + b,
                    L("Tel eerst de tientallen en dan de eenheden bij elkaar.", "Add the tens first, then the ones."));
            case ExerciseKind.Subtract:
            case ExerciseKind.WrittenSubtract:
                a = group < 5 ? r.Next(max + 1) : r.Next(max / 5, max + 1);
                b = group < 5 ? r.Next(a + 1) : r.Next(max / 10, a);
                if (exercise.Kind == ExerciseKind.WrittenSubtract)
                {
                    return Written(a, b, "−", a - b,
                        L("Trek eerst de eenheden en daarna de tientallen af.",
                            "Subtract the ones first, then the tens."));
                }

                return Number($"{a} − {b} = ?", a - b,
                    L("Je kunt terugtellen of aanvullen.", "You can count backwards or count up."));
            case ExerciseKind.AddTens:
                var minTens = group switch { <= 4 => 1, 5 => 3, 6 => 6, 7 => 10, _ => 20 };
                var maxTens = group switch { <= 4 => 10, 5 => 50, 6 => 100, 7 => 200, _ => 500 };
                maxTens = minTens + (maxTens - minTens) * level / 3;
                a = r.Next(minTens, maxTens + 1) * 10;
                b = r.Next(minTens, maxTens + 1) * 10;
                return Number($"{a} + {b} = ?", a + b,
                    L("Tel eerst de tientallen en zet er daarna een nul achter.",
                        "Add the tens first, then put a zero after the result."));
            case ExerciseKind.SubtractFromTens:
                minTens = group switch { <= 4 => 1, 5 => 3, 6 => 6, 7 => 10, _ => 20 };
                maxTens = group switch { <= 4 => 10, 5 => 50, 6 => 100, 7 => 200, _ => 500 };
                maxTens = minTens + (maxTens - minTens) * level / 3;
                a = r.Next(minTens, maxTens + 1) * 10;
                b = group <= 4 ? r.Next(1, 10) : r.Next(11, Math.Min(a - 1, maxTens * 5) + 1);
                return Number($"{a} − {b} = ?", a - b,
                    L("Tel vanaf het tweede getal verder tot het tiental.",
                        "Count up from the second number to the multiple of ten."));
            case ExerciseKind.PlaceValue:
                var placeMinimum = group switch { <= 4 => 10, 5 => 100, 6 => 1000, 7 => 10000, _ => 100000 };
                var placeMaximum = placeMinimum + (placeMinimum * 9 - 1) * level / 3;
                a = r.Next(placeMinimum, placeMaximum + 1);
                return new ExerciseQuestion(
                    L($"Splits {a} in plaatswaarden.", $"Split {a} into place values."),
                    L("Schrijf bijvoorbeeld 40 + 2.", "For example, write 40 + 2."),
                    L("Kijk wat elk cijfer waard is op zijn plaats.", "Look at the value of each digit in its place."),
                    new PlaceValueAnswer(a));
            case ExerciseKind.Tables:
                a = table ?? Table(group, level, r);
                b = factor ?? r.Next(1, 11);
                return Number($"{a} × {b} = ?", a * b,
                    L($"Denk aan {b} groepjes van {a}.", $"Think of {b} groups of {a}."));
            case ExerciseKind.Multiply:
                if (group == 4)
                {
                    a = Table(group, level, r);
                    b = r.Next(1, level == 1 ? 6 : 11);
                }
                else
                {
                    var minimum = group switch { 5 => 10, 6 => 20, 7 => 25, _ => 50 };
                    var maximum = group switch { 5 => 99, 6 => 199, 7 => 399, _ => 999 };
                    maximum = minimum + (maximum - minimum) * level / 3;
                    a = r.Next(minimum, maximum + 1);
                    b = r.Next(group >= 7 ? 4 : 2, group >= 7 && level > 1 ? 20 : 10);
                }
                return Number($"{a} × {b} = ?", a * b,
                    L($"Splits {a} in handige delen en reken elk deel keer {b}.",
                        $"Split {a} into useful parts and multiply each part by {b}."));
            case ExerciseKind.MultiplyTens:
                if (group == 5)
                {
                    a = r.Next(1, 10) * (level > 1 && r.Next(2) == 0 ? 10 : 1);
                    b = r.Next(1, 10) * (level == 3 && r.Next(2) == 0 ? 100 : 10);
                }
                else
                {
                    a = r.Next(group == 6 ? 2 : 12, (group == 6 ? 20 : group == 7 ? 35 : 60) + level * 10);
                    b = r.Next(2, 5 + level * 2) * 10;
                }
                return Number($"{a} × {b} = ?", a * b,
                    L("Reken eerst zonder de nullen en zet ze daarna weer achter het antwoord.",
                        "Multiply without the zeros first, then add them to the answer."));
            case ExerciseKind.WrittenMultiply:
                var writtenMinimum = group switch { 5 => 10, 6 => 100, 7 => 200, _ => 500 };
                var writtenMaximum = group switch { 5 => 999, 6 => 1999, 7 => 3999, _ => 9999 };
                writtenMaximum = writtenMinimum + (writtenMaximum - writtenMinimum) * level / 3;
                a = r.Next(writtenMinimum, writtenMaximum + 1);
                b = r.Next(group >= 7 ? 10 : 2, group >= 7 ? 100 : level == 1 ? 10 : 30);
                return Written(a, b, "×", a * b,
                        L("Reken per cijfer en tel de tussenantwoorden op.",
                            "Calculate one digit at a time and add the partial results.")) with
                    {
                        Instruction = L("De tussenantwoorden zijn optioneel. Vul onderaan je antwoord in.",
                            "The partial results are optional. Enter your answer at the bottom."),
                        Operands = new CalculationOperands(a, b)
                    };
            case ExerciseKind.Divide:
                if (group == 4)
                {
                    b = Table(group, level, r);
                    a = r.Next(1, level == 1 ? 6 : 11);
                }
                else
                {
                    var minimum = group switch { 5 => 8, 6 => 12, 7 => 20, _ => 25 };
                    var maximum = group switch { 5 => 70, 6 => 100, 7 => 150, _ => 250 };
                    maximum = minimum + (maximum - minimum) * level / 3;
                    b = r.Next(group == 8 ? 4 : 2, group switch { 5 => 10, 6 => 13, 7 => 16, _ => 21 });
                    a = r.Next(minimum, maximum + 1);
                }
                return Number($"{a * b} ÷ {b} = ?", a,
                    L($"Splits {a * b} in getallen die je handig door {b} kunt delen.",
                        $"Split {a * b} into numbers that are easy to divide by {b}."));
            case ExerciseKind.Remainder:
            case ExerciseKind.LongDivision:
                b = r.Next(group == 8 ? 4 : 2, group switch { 5 => 10, 6 => 13, 7 => 16, _ => 21 });
                var quotientMinimum = group switch { 5 => 2, 6 => 10, 7 => 15, _ => 25 };
                var quotientMaximum = group switch { 5 => 60, 6 => 100, 7 => 150, _ => 250 };
                quotientMaximum = quotientMinimum + (quotientMaximum - quotientMinimum) * level / 3;
                var quotient = r.Next(quotientMinimum, quotientMaximum + 1);
                var remainder = r.Next(1, b);
                a = quotient * b + remainder;
                return new ExerciseQuestion($"{a} ÷ {b} = ?", exercise.Kind == ExerciseKind.LongDivision
                        ? L("Vul het antwoord en de rest in. De tussenstappen zijn optioneel.",
                            "Enter the answer and remainder. Working out is optional.")
                        : L("Schrijf bijvoorbeeld: 12 rest 3", "For example, write: 12 remainder 3"),
                    L($"Zoek het grootste veelvoud van {b} dat niet groter is dan {a}.",
                        $"Find the largest multiple of {b} that is no greater than {a}."),
                    new RemainderAnswer(quotient, remainder),
                    WorkLayout: exercise.Kind == ExerciseKind.LongDivision ? $"{b} ⟌ {a}" : null,
                    Operands: exercise.Kind == ExerciseKind.LongDivision ? new CalculationOperands(a, b) : null);
            case ExerciseKind.Clock:
                var hour = r.Next(1, 13);
                var step = group == 3 ? 30 : group == 4 ? 15 : level == 1 ? 15 : level == 2 ? 5 : 1;
                var minute = r.Next(60 / step) * step;
                return new ExerciseQuestion(L("Hoe laat is het?", "What time is it?"),
                    L("Schrijf bijvoorbeeld 03:30 of half 4.", "For example, write 03:30 or half past 3."),
                    L("De korte wijzer wijst het uur aan, de lange wijzer de minuten.",
                        "The short hand shows the hour; the long hand shows the minutes."),
                    new TimeAnswer(hour, minute), hour, minute);
            case ExerciseKind.DigitalClock:
                a = r.Next(0, 24);
                var clockStep = group == 4 ? 15 : level == 1 ? 15 : level == 2 ? 5 : 1;
                b = r.Next(60 / clockStep) * clockStep;
                var clockHour = (a + 11) % 12 + 1;
                var choices = new HashSet<ClockChoice> { new(clockHour, b) };
                while (choices.Count < 4)
                {
                    choices.Add(new ClockChoice(r.Next(1, 13), r.Next(60 / clockStep) * clockStep));
                }

                var shuffled = choices.ToArray();
                r.Shuffle(shuffled);
                return new ExerciseQuestion(
                    L($"Welke klok hoort bij {a:00}:{b:00}?", $"Which clock shows {a:00}:{b:00}?"),
                    L("Kies een klok en druk op Controleer.", "Choose a clock and press Check."),
                    L("Kijk eerst naar de minutenwijzer en daarna naar de kleine wijzer.",
                        "Look at the minute hand first, then the hour hand."),
                    new TimeAnswer(clockHour, b), ClockChoices: shuffled);
            case ExerciseKind.Calendar:
                if (group <= 4)
                {
                    if (r.Next(3) == 0)
                    {
                        var weeks = group == 3 ? 2 : r.Next(2, level + 6);
                        return Number(
                            L($"Hoeveel dagen zijn {weeks} weken?", $"How many days are in {weeks} weeks?"),
                            weeks * 7,
                            L("Een week heeft 7 dagen.", "A week has 7 days."));
                    }

                    (string Prompt, int Answer, string Hint)[] basicCalendar =
                    [
                        (L("Hoeveel dagen heeft een week?", "How many days are in a week?"), 7,
                            L("Denk aan maandag tot en met zondag.", "Think of Monday through Sunday.")),
                        (L("Hoeveel maanden heeft een jaar?", "How many months are in a year?"), 12,
                            L("Denk aan januari tot en met december.", "Think of January through December.")),
                        (L("Hoeveel uren zijn een dag?", "How many hours are in a day?"), 24,
                            L("Een dag en een nacht samen zijn 24 uur.", "A day and night together are 24 hours.")),
                        (L("Hoeveel minuten heeft een uur?", "How many minutes are in an hour?"), 60,
                            L("Kijk naar de lange wijzer van de klok.", "Look at the long hand of the clock.")),
                        (L("Hoeveel minuten zijn een half uur?", "How many minutes are in half an hour?"), 30,
                            L("Een heel uur heeft 60 minuten.", "A whole hour has 60 minutes.")),
                        (L("Hoeveel minuten zijn een kwartier?", "How many minutes are in a quarter of an hour?"), 15,
                            L("Verdeel een uur in vier gelijke stukken.", "Divide an hour into four equal parts."))
                    ];
                    var basicCount = group == 4 ? basicCalendar.Length : level switch { 1 => 3, 2 => 5, _ => 6 };
                    var basic = basicCalendar[r.Next(basicCount)];
                    return Number(basic.Prompt, basic.Answer, basic.Hint);
                }

                if (group >= 7 && r.Next(3) == 0)
                {
                    var start = group == 8 && level >= 2 ? r.Next(0, 24 * 60) : r.Next(6 * 60, 21 * 60);
                    var duration = 15 + r.Next(1, 13 + level * 6) * 5;
                    var arrival = (start + duration) % (24 * 60);
                    return new ExerciseQuestion(
                        L($"Een trein vertrekt om {start / 60:00}:{start % 60:00} en rijdt {duration} minuten. Hoe laat komt de trein aan?",
                            $"A train leaves at {start / 60:00}:{start % 60:00} and travels for {duration} minutes. What time does it arrive?"),
                        L("Vul de tijd in met uren en minuten, bijvoorbeeld 14:35.",
                            "Enter the time in hours and minutes, for example 14:35."),
                        L("Tel de reistijd bij de vertrektijd op. Na 23:59 begint een nieuwe dag.",
                            "Add the travel time to the departure time. A new day starts after 23:59."),
                        new DigitalTimeAnswer(arrival / 60, arrival % 60));
                }

                if (group >= 5 && r.Next(2) == 0)
                {
                    var minuteStep = group == 5 ? 15 : group == 6 ? 5 : 1;
                    var start = 8 * 60 + r.Next(9 * 60 / minuteStep) * minuteStep;
                    var duration = 30 + r.Next(1, (group >= 7 ? 120 : 60) / minuteStep + level + 1) * minuteStep;
                    var end = start + duration;
                    var pause = group >= 7 ? r.Next(1, 7) * 5 : 0;
                    return Number(pause == 0
                            ? L($"Een activiteit begint om {start / 60:00}:{start % 60:00} en eindigt om {end / 60:00}:{end % 60:00}. Hoeveel minuten duurt die?",
                                $"An activity starts at {start / 60:00}:{start % 60:00} and ends at {end / 60:00}:{end % 60:00}. How many minutes does it last?")
                            : L($"Een activiteit duurt van {start / 60:00}:{start % 60:00} tot {end / 60:00}:{end % 60:00}, met {pause} minuten pauze. Hoeveel minuten wordt er zonder pauze gewerkt?",
                                $"An activity runs from {start / 60:00}:{start % 60:00} to {end / 60:00}:{end % 60:00}, including a {pause}-minute break. How many minutes are spent working without the break?"),
                        duration - pause,
                        L("Bereken eerst de tijd tussen het begin en het einde. Trek een eventuele pauze af.",
                            "First find the time between the start and end. Subtract any break."));
                }

                if (r.Next(5) == 0)
                {
                    var kind = r.Next(4);
                    SelectionOption[] options;
                    string[] correct;
                    string prompt;
                    if (kind < 2)
                    {
                        var days = kind == 0 ? 30 : 31;
                        var calendarCulture = CultureInfo.GetCultureInfo(english ? "en-US" : "nl-NL");
                        options = Enumerable.Range(1, 12).Select(month =>
                            new SelectionOption(month.ToString(CultureInfo.InvariantCulture),
                                calendarCulture.DateTimeFormat.GetMonthName(month))).ToArray();
                        correct = Enumerable.Range(1, 12).Where(month => DateTime.DaysInMonth(2025, month) == days)
                            .Select(month => month.ToString(CultureInfo.InvariantCulture)).ToArray();
                        prompt = L($"Welke maanden hebben precies {days} dagen?",
                            $"Which months have exactly {days} days?");
                    }
                    else
                    {
                        var numbers = kind == 2
                            ? Enumerable.Range(26, 9).ToArray()
                            : Enumerable.Range(360, 10).ToArray();
                        options = numbers.Select(number => new SelectionOption(
                            number.ToString(CultureInfo.InvariantCulture),
                            number.ToString(CultureInfo.InvariantCulture))).ToArray();
                        correct = kind == 2 ? ["28", "29", "30", "31"] : ["365", "366"];
                        prompt = kind == 2
                            ? L("Hoeveel dagen kan een maand hebben?", "How many days can a month have?")
                            : L("Hoeveel dagen kan een jaar hebben?", "How many days can a year have?");
                    }

                    return new ExerciseQuestion(prompt,
                        L("Kies alle juiste antwoorden.", "Select all correct answers."),
                        L("Denk ook aan schrikkeljaren.", "Remember leap years too."),
                        new SelectionAnswer(correct, options.Select(option => option.Value).ToArray()),
                        SelectionOptions: options);
                }

                if (r.Next(3) == 0)
                {
                    var year = r.Next(2) == 0 ? 2024 : 2025;
                    var month = r.Next(1, 13);
                    var monthName = CultureInfo.GetCultureInfo(english ? "en-US" : "nl-NL").DateTimeFormat
                        .GetMonthName(month);
                    return Number(
                        L($"Hoeveel dagen heeft {monthName} {year}?", $"How many days are in {monthName} {year}?"),
                        DateTime.DaysInMonth(year, month),
                        year == 2024
                            ? L("2024 is een schrikkeljaar.", "2024 is a leap year.")
                            : L("2025 is geen schrikkeljaar.", "2025 is not a leap year."));
                }

                (string prompt, int answer, string hint)[] calendar =
                [
                    (L("Hoeveel dagen heeft een week?", "How many days are in a week?"), 7,
                        L("Denk aan maandag tot en met zondag.", "Think of Monday through Sunday.")),
                    (L("Hoeveel maanden heeft een jaar?", "How many months are in a year?"), 12,
                        L("Denk aan januari tot en met december.", "Think of January through December.")),
                    (L("Hoeveel seconden heeft een minuut?", "How many seconds are in a minute?"), 60,
                        L("Eén minuut duurt 60 seconden.", "One minute has 60 seconds.")),
                    (L("Hoeveel minuten heeft een uur?", "How many minutes are in an hour?"), 60,
                        L("Kijk naar de lange wijzer van de klok.", "Look at the long hand of the clock.")),
                    (L("Hoeveel minuten zijn een half uur?", "How many minutes are in half an hour?"), 30,
                        L("Een heel uur heeft 60 minuten.", "A whole hour has 60 minutes.")),
                    (L("Hoeveel minuten zijn een kwartier?", "How many minutes are in a quarter of an hour?"), 15,
                        L("Verdeel een uur in vier gelijke stukken.", "Divide an hour into four equal parts.")),
                    (L("Hoeveel dagen heeft februari in een gewoon jaar?", "How many days are in February in a common year?"),
                        28,
                        L("In een schrikkeljaar heeft februari één dag meer.",
                            "February has one more day in a leap year.")),
                    (L("Hoeveel dagen heeft februari in een schrikkeljaar?", "How many days are in February in a leap year?"),
                        29, L("Een schrikkeljaar heeft één extra dag.", "A leap year has one extra day.")),
                    (L("Hoeveel dagen heeft een gewoon jaar?", "How many days are in a common year?"), 365,
                        L("Een schrikkeljaar heeft 366 dagen.", "A leap year has 366 days.")),
                    (L("Hoeveel dagen heeft een schrikkeljaar?", "How many days are in a leap year?"), 366,
                        L("Een schrikkeljaar heeft één dag extra.", "A leap year has one extra day.")),
                    (L("Hoeveel hele weken zitten er in een jaar?", "How many whole weeks are in a year?"), 52,
                        L("52 weken zijn 364 dagen.", "52 weeks are 364 days.")),
                    (L("Hoeveel uren zijn een dag?", "How many hours are in a day?"), 24,
                        L("Een dag en een nacht samen zijn 24 uur.", "A day and night together are 24 hours.")),
                    (L("Hoeveel jaren zijn een decennium?", "How many years are in a decade?"), 10,
                        L("Een decennium duurt tien jaar.", "A decade is ten years.")),
                    (L("Hoeveel jaren zijn een eeuw?", "How many years are in a century?"), 100,
                        L("Een eeuw duurt honderd jaar.", "A century is one hundred years.")),
                    (L("Hoeveel jaren zijn een millennium?", "How many years are in a millennium?"), 1000,
                        L("Een millennium duurt duizend jaar.", "A millennium is one thousand years."))
                ];
                var calendarQuestion = calendar[r.Next(calendar.Length)];
                return Number(calendarQuestion.prompt, calendarQuestion.answer, calendarQuestion.hint);
            case ExerciseKind.CoinValue:
            case ExerciseKind.CoinTotal:
            case ExerciseKind.Pay:
                int[] denominations = group switch
                {
                    3 when level == 1 => [100, 200, 500, 1000],
                    3 => [1, 2, 5, 10, 20, 50, 100, 200, 500, 1000],
                    4 => [1, 2, 5, 10, 20, 50, 100, 200, 500, 1000, 2000],
                    _ => [1, 2, 5, 10, 20, 50, 100, 200, 500, 1000, 2000, 5000, 10000, 20000, 50000]
                };
                var count = exercise.Kind == ExerciseKind.CoinValue ? 1 : r.Next(2, 5);
                var coins = Enumerable.Range(0, count).Select(_ => denominations[r.Next(denominations.Length)])
                    .ToArray();
                var cents = coins.Sum();
                if (exercise.Kind == ExerciseKind.CoinValue)
                {
                    var otherCoins = denominations.Where(coin => coin != cents).ToArray();
                    r.Shuffle(otherCoins);
                    int[] coinChoices = [cents, .. otherCoins.Take(3)];
                    r.Shuffle(coinChoices);
                    return new ExerciseQuestion(
                        L($"Welk vakje toont € {Euro(cents)}?", $"Which picture shows € {Euro(cents)}?"),
                        L("Kies de juiste munt of het juiste biljet.", "Choose the correct coin or note."),
                        L("Kijk goed naar de waarde op de munt of het biljet.",
                            "Look closely at the value on the coin or note."),
                        new NumberAnswer(cents / 100m), CoinChoices: coinChoices);
                }

                if (exercise.Kind == ExerciseKind.Pay)
                {
                    return new ExerciseQuestion(
                        L($"Je koopt iets van € {Euro(cents)}. Betaal gepast!",
                            $"You buy something for € {Euro(cents)}. Pay the exact amount!"),
                        L("Tik op munten om te betalen.", "Tap coins or notes to pay."),
                        L("Tel de munten op. 100 cent is samen 1 euro.", "Add the coins. 100 cents make 1 euro."),
                        new PaymentAnswer(cents, denominations), PaymentOptions: denominations);
                }

                return new ExerciseQuestion(L("Hoeveel euro zie je samen?", "How many euros can you see in total?"),
                    L("Vul het bedrag in euro in, bijvoorbeeld 0,25.", "Enter the amount in euros, for example 0.25."),
                    L("100 cent is samen 1 euro.", "100 cents make 1 euro."), new NumberAnswer(cents / 100m),
                    Coins: coins);
            case ExerciseKind.MoneyMath:
                a = r.Next(group == 5 ? 500 : 2000, group switch { 5 => 2500, 6 => 5000, 7 => 10000, _ => 20000 });
                b = r.Next(100, a / 2);
                var secondPrice = r.Next(100, a - b);
                return new ExerciseQuestion(
                    L($"Je hebt € {Euro(a)}. Je koopt iets van € {Euro(b)} en iets van € {Euro(secondPrice)}. Hoeveel euro houd je over?",
                        $"You have € {Euro(a)}. You buy one item for € {Euro(b)} and another for € {Euro(secondPrice)}. How many euros are left?"),
                    L("Vul een bedrag in euro in.", "Enter an amount in euros."),
                    L("Tel eerst de prijzen op en trek ze af van het bedrag dat je hebt.",
                        "Add the prices first, then subtract them from the amount you have."),
                    new NumberAnswer((a - b - secondPrice) / 100m));
            case ExerciseKind.DecimalAdd:
            case ExerciseKind.DecimalSubtract:
                var decimalMinimum = group == 6 ? 100 : group == 7 ? 1000 : 5000;
                var decimalMaximum = group == 6 ? 10000 : group == 7 ? 50000 : 200000;
                decimalMaximum = decimalMinimum + (decimalMaximum - decimalMinimum) * level / 3;
                a = r.Next(decimalMinimum, decimalMaximum + 1);
                b = r.Next(decimalMinimum / 2, a);
                var left = a / 100m;
                var right = b / 100m;
                var add = exercise.Kind == ExerciseKind.DecimalAdd;
                return new ExerciseQuestion(
                    L("Reken de kommagetallen onder elkaar uit.", "Calculate the decimals using columns."),
                    L("Vul je antwoord in, bijvoorbeeld 3,25.", "Enter your answer, for example 3.25."),
                    L("Zet de komma's netjes onder elkaar.", "Line up the decimal points."),
                    new NumberAnswer(add ? left + right : left - right),
                    WorkLayout: FormatWritten(
                        left.ToString("0.00", CultureInfo.GetCultureInfo(english ? "en-US" : "nl-NL")),
                        right.ToString("0.00", CultureInfo.GetCultureInfo(english ? "en-US" : "nl-NL")),
                        add ? "+" : "−"));
            case ExerciseKind.DecimalMultiply:
                if (group >= 6 && r.Next(3) < level)
                {
                    a = r.Next(101, group >= 7 ? 10000 : 3000);
                    b = r.Next(2, 10);
                    x = a / 100m;
                }
                else
                {
                    a = r.Next(1, 100);
                    b = new[] { 10, 100, 1000 }[level - 1];
                    x = a / 10m;
                }
                return Number($"{Dutch(x)} × {b} = ?", x * b,
                    L("Denk na over de plaats van de komma.", "Think about the position of the decimal point."));
            case ExerciseKind.DecimalDivide:
                if (group >= 6 && r.Next(3) < level)
                {
                    a = r.Next(101, group >= 7 ? 10000 : 3000);
                    b = r.Next(2, 10);
                    x = a * b / 100m;
                }
                else
                {
                    a = r.Next(1, 100);
                    b = new[] { 10, 100, 1000 }[level - 1];
                    x = a / 10m;
                }
                return Number($"{Dutch(x)} ÷ {b} = ?", x / b,
                    L("Splits het getal in handige delen en controleer met vermenigvuldigen.",
                        "Split the number into useful parts and check by multiplying."));
            case ExerciseKind.DecimalRound:
                a = r.Next(100, 9999);
                x = a / 100m;
                return Number(
                    L($"Rond {Dutch(x)} af op één cijfer achter de komma.", $"Round {Dutch(x)} to one decimal place."),
                    Math.Round(x, 1, MidpointRounding.AwayFromZero),
                    L("Kijk naar het tweede cijfer achter de komma. Is dat 5 of hoger, rond dan omhoog.",
                        "Look at the second decimal digit. If it is 5 or more, round up."));
            case ExerciseKind.Length:
            case ExerciseKind.Weight:
                if (exercise.Kind == ExerciseKind.Weight && group == 4)
                {
                    a = r.Next(1, level * 3 + 2);
                    b = r.Next(1, level * 3 + 2);
                    return Number(
                        L($"Een tas weegt {a} kg en een doos {b} kg. Hoeveel kg wegen ze samen?",
                            $"A bag weighs {a} kg and a box weighs {b} kg. How many kg do they weigh together?"),
                        a + b,
                        L("Tel de gewichten in kilogram bij elkaar op.",
                            "Add the weights in kilograms.")) with
                    {
                        Instruction = L("Vul je antwoord in. kg = kilogram.",
                            "Enter your answer. kg = kilogram.")
                    };
                }

                var conversions = exercise.Kind == ExerciseKind.Length
                    ? new (string From, string To, decimal Factor)[]
                    {
                        ("m", "cm", 100), ("cm", "m", 0.01m), ("cm", "mm", 10),
                        ("mm", "cm", 0.1m), ("km", "m", 1000), ("m", "km", 0.001m),
                        ("m", "dm", 10), ("dm", "cm", 10)
                    }
                    : new (string From, string To, decimal Factor)[]
                    {
                        ("kg", "g", 1000), ("g", "kg", 0.001m), ("g", "mg", 1000),
                        ("mg", "g", 0.001m)
                    };
                var conversionCount =
                    level == 1 ? 1 : level == 2 ? Math.Min(4, conversions.Length) : conversions.Length;
                if (exercise.Kind == ExerciseKind.Weight && group < 7)
                {
                    conversionCount = Math.Min(conversionCount, 2);
                }

                var conversion = group == 4
                    ? conversions[level == 1 || r.Next(2) == 0 ? 0 : 2]
                    : conversions[r.Next(conversionCount)];
                a = r.Next(1, group == 4 || level == 1 ? 10 : 30);
                return Number(
                    L($"Hoeveel {conversion.To} is {a} {conversion.From}?",
                        $"How many {conversion.To} are in {a} {conversion.From}?"),
                    a * conversion.Factor,
                    L($"1 {conversion.From} is {Dutch(conversion.Factor)} {conversion.To}.",
                        $"1 {conversion.From} is {Dutch(conversion.Factor)} {conversion.To}.")) with
                {
                    Instruction = L(
                        $"Vul je antwoord in. {conversion.From} = {UnitName(conversion.From)}; {conversion.To} = {UnitName(conversion.To)}.",
                        $"Enter your answer. {conversion.From} = {UnitName(conversion.From)}; {conversion.To} = {UnitName(conversion.To)}.")
                };
            case ExerciseKind.DecimalToFraction:
                b = group >= 6 && (group >= 7 || level > 1) ? 100 : 10;
                a = b == 100 ? r.Next(0, 10) * 10 + r.Next(1, 10) : r.Next(1, 10);
                return Fraction(L($"Schrijf {Dutch((decimal)a / b)} als een breuk.", $"Write {Dutch((decimal)a / b)} as a fraction."),
                    a, b,
                    b == 10
                        ? L("Het cijfer achter de komma geeft tienden aan.",
                            "The digit after the decimal point represents tenths.")
                        : L("Twee cijfers achter de komma geven honderdsten aan.",
                            "Two decimal places represent hundredths."));
            case ExerciseKind.WholeToFraction:
                a = r.Next(1, 10);
                b = r.Next(2, 11);
                return Fraction(
                    L($"Schrijf {a} als een breuk met noemer {b}.", $"Write {a} as a fraction with denominator {b}."),
                    a * b, b, L($"Eén hele is {b}/{b}.", $"One whole is {b}/{b}."), true);
            case ExerciseKind.SimplifyFraction:
                b = r.Next(2, 10);
                a = r.Next(1, b);
                var divisor = Fractions.Gcd(a, b);
                var multiplier = r.Next(2, 6);
                return new ExerciseQuestion(
                    L($"Vereenvoudig {a * multiplier}/{b * multiplier}.",
                        $"Simplify {a * multiplier}/{b * multiplier}."),
                    L("Schrijf een zo eenvoudig mogelijke breuk, bijvoorbeeld 1/2.",
                        "Write the fraction in simplest form, for example 1/2."),
                    L("Deel de teller en noemer door hetzelfde getal.",
                        "Divide the numerator and denominator by the same number."),
                    new FractionAnswer(a / divisor, b / divisor, true));
            case ExerciseKind.MixedToFraction:
                var whole = r.Next(1, 5);
                b = r.Next(2, 10);
                a = r.Next(1, b);
                return new ExerciseQuestion(
                    L($"Schrijf {whole} {a}/{b} als één breuk.", $"Write {whole} {a}/{b} as a single fraction."),
                    L("Schrijf bijvoorbeeld 7/4.", "For example, write 7/4."),
                    L($"Eén hele is {b}/{b}.", $"One whole is {b}/{b}."),
                    new FractionAnswer(whole * b + a, b, Improper: true));
            case ExerciseKind.DivisionToFraction:
                a = r.Next(1, 10);
                b = r.Next(2, 10);
                return Fraction(L($"Schrijf {a} ÷ {b} als breuk.", $"Write {a} ÷ {b} as a fraction."), a, b,
                    L("Delen door een getal betekent dat getal onder de breukstreep.",
                        "The divisor goes below the fraction bar."));
            case ExerciseKind.CommonDenominator:
                var d1 = r.Next(2, 7);
                var d2 = r.Next(2, 7);
                var n1 = r.Next(1, d1);
                var n2 = r.Next(1, d2);
                return new ExerciseQuestion(
                    L($"Maak gelijknamig: {n1}/{d1} en {n2}/{d2}.",
                        $"Give these a common denominator: {n1}/{d1} and {n2}/{d2}."),
                    L("Schrijf bijvoorbeeld 2/6 en 3/6.", "For example, write 2/6 and 3/6."),
                    L("Zoek een getal dat in beide tafels voorkomt.", "Find a number in both multiplication tables."),
                    new CommonDenominatorAnswer(n1, d1, n2, d2));
            case ExerciseKind.FractionMath:
                var denominatorLimit = group switch { 6 => 10, 7 => 13, _ => 16 };
                var denominator1 = r.Next(2, denominatorLimit);
                var denominator2 = group == 6 ? denominator1 : r.Next(2, denominatorLimit);
                var numerator1 = r.Next(1, denominator1);
                var numerator2 = r.Next(1, denominator2);
                var operation = r.Next(group == 6 ? 2 : 4);
                if (operation == 1 && numerator1 * denominator2 < numerator2 * denominator1)
                {
                    (numerator1, numerator2) = (numerator2, numerator1);
                    (denominator1, denominator2) = (denominator2, denominator1);
                }

                return operation switch
                {
                    0 => Fraction($"{numerator1}/{denominator1} + {numerator2}/{denominator2} = ?",
                        numerator1 * denominator2 + numerator2 * denominator1, denominator1 * denominator2,
                        L("Maak eerst de noemers gelijk.", "First make the denominators equal.")),
                    1 => Fraction($"{numerator1}/{denominator1} − {numerator2}/{denominator2} = ?",
                        numerator1 * denominator2 - numerator2 * denominator1, denominator1 * denominator2,
                        L("Maak eerst de noemers gelijk.", "First make the denominators equal.")),
                    2 => Fraction($"{numerator1}/{denominator1} × {numerator2}/{denominator2} = ?",
                        numerator1 * numerator2, denominator1 * denominator2,
                        L("Vermenigvuldig de tellers en daarna de noemers.",
                            "Multiply the numerators, then the denominators.")),
                    _ => Fraction($"{numerator1}/{denominator1} ÷ {numerator2}/{denominator2} = ?",
                        numerator1 * denominator2, denominator1 * numerator2,
                        L("Delen door een breuk is vermenigvuldigen met de omgekeerde breuk.",
                            "Dividing by a fraction is multiplying by its reciprocal."))
                };
            case ExerciseKind.Percent:
                int[] percentages = (group, level) switch
                {
                    (7, 1) => [10, 25, 50],
                    (7, _) => [5, 10, 15, 20, 25, 50, 75],
                    (8, 1) => [5, 10, 20, 25, 50, 75],
                    _ => [5, 12, 15, 20, 25, 40, 60, 75, 125]
                };
                b = percentages[r.Next(percentages.Length)];
                a = r.Next(group == 7 ? 2 : 5, (group == 7 ? 10 : 20) + level * 10 + 1) * 20;
                return Number(L($"Hoeveel is {b}% van {a}?", $"What is {b}% of {a}?"), a * b / 100m,
                    L("1% is één honderdste deel.", "1% is one hundredth."));
            case ExerciseKind.WordProblem:
                return WordProblem(group, level, r, english);
            case ExerciseKind.NumberLine:
            case ExerciseKind.CompareOrder:
            case ExerciseKind.Shapes:
            case ExerciseKind.Symmetry:
            case ExerciseKind.PracticalMeasure:
                return FoundationExercises.Create(exercise.Kind, group, level, r, english);
            case ExerciseKind.Perimeter:
            case ExerciseKind.Area:
            case ExerciseKind.Volume:
            case ExerciseKind.Temperature:
            case ExerciseKind.MapsScale:
                return MeasurementExercises.Create(exercise.Kind, group, level, r, english);
            case ExerciseKind.Ratios:
            case ExerciseKind.Speed:
            case ExerciseKind.Graphs:
            case ExerciseKind.Budget:
            case ExerciseKind.CriticalReasoning:
                return AppliedExercises.Create(exercise.Kind, group, level, r, english);
            default:
                throw new ArgumentOutOfRangeException(nameof(exercise));
        }
    }

    private static ExerciseQuestion WordProblem(int group, int level, Random random, bool english)
    {
        string L(string dutch, string translated) => english ? translated : dutch;
        string Euro(int cents) => (cents / 100m).ToString("0.00",
            CultureInfo.GetCultureInfo(english ? "en-US" : "nl-NL"));
        ExerciseQuestion Question(string dutch, string translated, decimal answer, string hint, string englishHint) =>
            new(L(dutch, translated), L("Vul je antwoord in.", "Enter your answer."), L(hint, englishHint),
                new NumberAnswer(answer));

        var type = random.Next(3);
        if (group == 3)
        {
            var limit = 5 + level * 5;
            var first = random.Next(3, limit / 2 + 1);
            var extra = random.Next(2, limit - first + 1);
            var removed = random.Next(1, first + extra);
            return type switch
            {
                0 => Question($"Op een plank staan {first} boeken. Er komen {extra} boeken bij. Hoeveel boeken staan er nu?",
                    $"There are {first} books on a shelf. {extra} more books are added. How many books are there now?",
                    first + extra, "Tel de boeken bij elkaar op.", "Add the books together."),
                1 => Question($"Er liggen {first + extra} potloden. Je deelt er {removed} uit. Hoeveel blijven er liggen?",
                    $"There are {first + extra} pencils. {removed} are handed out. How many are left?",
                    first + extra - removed, "Haal de uitgedeelde potloden van het totaal af.",
                    "Subtract the pencils handed out from the total."),
                _ => Question($"In een doos zitten {first} knikkers. Er komen {extra} bij en daarna haal je er {removed} uit. Hoeveel zitten er nu in?",
                    $"A box contains {first} marbles. {extra} are added and then {removed} are taken out. How many are in the box now?",
                    first + extra - removed, "Tel eerst de nieuwe knikkers erbij en haal daarna de andere eraf.",
                    "Add the new marbles first, then subtract the ones taken out.")
            };
        }

        if (group == 4)
        {
            var count = random.Next(2, 5 + level * 2);
            var perGroup = random.Next(2, level == 1 ? 6 : 11);
            var extra = random.Next(2, 6 + level * 3);
            var first = random.Next(10, 10 + level * 30 - extra + 1);
            return type switch
            {
                0 => Question($"Een klas verzamelt {first} blaadjes en vindt daarna nog {extra}. Hoeveel blaadjes zijn dat samen?",
                    $"A class collects {first} leaves and then finds {extra} more. How many leaves is that altogether?",
                    first + extra, "Tel de twee aantallen bij elkaar op.", "Add the two amounts."),
                1 => Question($"Er zijn {count} bakjes met in elk bakje {perGroup} kralen. Hoeveel kralen zijn er samen?",
                    $"There are {count} trays with {perGroup} beads in each tray. How many beads are there altogether?",
                    count * perGroup, "Tel gelijke groepjes of gebruik een tafel.",
                    "Count equal groups or use a multiplication table."),
                _ => Question($"Verdeel {count * perGroup} kaartjes eerlijk over {count} kinderen. Hoeveel kaartjes krijgt ieder kind?",
                    $"Share {count * perGroup} cards equally among {count} children. How many cards does each child get?",
                    perGroup, "Zoek welk getal keer het aantal kinderen het totaal geeft.",
                    "Find the number that gives the total when multiplied by the number of children.")
            };
        }

        if (group <= 6)
        {
            var packages = random.Next(group == 5 ? 4 : 8, (group == 5 ? 10 : 20) + level * 5);
            var perPackage = random.Next(3, group == 5 ? 10 : 16);
            var used = random.Next(2, packages * perPackage);
            return type switch
            {
                0 => Question($"Voor een knutselmiddag zijn er {packages} pakjes met elk {perPackage} vellen papier. Er worden {used} vellen gebruikt. Hoeveel blijven er over?",
                    $"For a craft afternoon there are {packages} packs of {perPackage} sheets of paper. {used} sheets are used. How many are left?",
                    packages * perPackage - used, "Bereken eerst hoeveel vellen er zijn en haal de gebruikte vellen eraf.",
                    "First calculate the total number of sheets, then subtract those used."),
                1 => Question($"Er zijn {packages * perPackage} stickers. In elk zakje gaan {perPackage} stickers. Hoeveel volle zakjes kun je maken?",
                    $"There are {packages * perPackage} stickers. Each bag holds {perPackage} stickers. How many full bags can you make?",
                    packages, "Deel het totale aantal door het aantal per zakje.",
                    "Divide the total by the number in each bag."),
                _ => ShoppingStory()
            };

            ExerciseQuestion ShoppingStory()
            {
                // Two different things to buy, each with a realistic price range in whole euros.
                (string Nl, string En, int Min, int Max)[] things =
                [
                    ("spel", "game", 10, 30), ("boek", "book", 6, 20), ("puzzel", "puzzle", 5, 15),
                    ("knuffel", "cuddly toy", 8, 25), ("voetbal", "football", 10, 30), ("vlieger", "kite", 5, 20),
                    ("rugzak", "backpack", 15, 40), ("bordspel", "board game", 15, 35),
                    ("springtouw", "skipping rope", 3, 10), ("tekenset", "drawing set", 5, 15),
                    ("strip", "comic", 4, 9), ("badmintonset", "badminton set", 10, 25)
                ];
                var first = random.Next(things.Length);
                var second = (first + random.Next(1, things.Length)) % things.Length;
                var name = AppliedExercises.Names[random.Next(AppliedExercises.Names.Length)];

                // Group 5 stays in the cheaper half of each range. The step decides how the price
                // looks in a shop: € 7,50 (step 1), € 7,45 (step 2) or € 7,49 (step 3).
                int Price((string Nl, string En, int Min, int Max) thing)
                {
                    var top = group == 5 ? (thing.Min + thing.Max) / 2 : thing.Max;
                    var cents = random.Next(thing.Min * 100, top * 100);
                    return level switch
                    {
                        1 => cents / 50 * 50,
                        2 => cents / 5 * 5,
                        _ => cents / 10 * 10 + 9
                    };
                }

                var firstPrice = Price(things[first]);
                var secondPrice = Price(things[second]);
                // A budget in whole euros, always enough for both things.
                var budget = ((firstPrice + secondPrice) / 100 + random.Next(1, group == 5 ? 11 : 21)) * 100;
                return Question(
                    $"{name} heeft € {Euro(budget)}. Een {things[first].Nl} kost € {Euro(firstPrice)} en een {things[second].Nl} € {Euro(secondPrice)}. {name} koopt ze allebei. Hoeveel euro houdt {name} over?",
                    $"{name} has € {Euro(budget)}. A {things[first].En} costs € {Euro(firstPrice)} and a {things[second].En} € {Euro(secondPrice)}. {name} buys both. How many euros does {name} have left?",
                    (budget - firstPrice - secondPrice) / 100m,
                    "Tel de prijzen op en trek dat bedrag af van het geld.",
                    "Add the prices and subtract that amount from the money.");
            }
        }

        var price = random.Next(group == 7 ? 40 : 80, (group == 7 ? 200 : 400) + level * 50);
        int[] discounts = group == 7 ? [10, 20, 25, 50] : [12, 15, 20, 35];
        var discount = discounts[random.Next(discounts.Length)];
        var denominator = random.Next(3, group == 7 ? 9 : 13);
        var numerator = random.Next(1, denominator);
        var total = denominator * random.Next(group == 7 ? 10 : 20, (group == 7 ? 35 : 60) + level * 10);
        var people = random.Next(3, group == 7 ? 9 : 13);
        var perPerson = random.Next(2, 5 + level * 2);
        var otherPeople = random.Next(people + 1, people * 3 + 1);
        return type switch
        {
            0 => Question($"Een fiets kost € {Euro(price * 100)}. Je krijgt {discount}% korting. Hoeveel euro betaal je na de korting?",
                $"A bicycle costs € {Euro(price * 100)}. You get a {discount}% discount. How many euros do you pay after the discount?",
                price * (100 - discount) / 100m, "Bereken eerst de korting en trek die af van de prijs.",
                "Calculate the discount first, then subtract it from the price."),
            1 => Question($"Een school heeft {total} boeken. Daarvan gaat {numerator}/{denominator} naar een andere school. Hoeveel boeken blijven er?",
                $"A school has {total} books. It sends {numerator}/{denominator} of them to another school. How many books remain?",
                total - total / denominator * numerator, "Bereken eerst welk deel weggaat en trek dat af van het totaal.",
                "First find how many books are sent away, then subtract them from the total."),
            _ => Question($"Voor {people} kinderen zijn {people * perPerson} kleurpotloden nodig. Hoeveel kleurpotloden zijn nodig voor {otherPeople} kinderen als iedereen evenveel krijgt?",
                $"For {people} children, {people * perPerson} coloured pencils are needed. How many are needed for {otherPeople} children if everyone gets the same amount?",
                otherPeople * perPerson, "Bereken eerst hoeveel kleurpotloden één kind krijgt.",
                "First find how many pencils one child gets.")
        };
    }

    private static string EnglishName(ExerciseKind kind)
    {
        return kind switch
        {
            ExerciseKind.Add => "Addition",
            ExerciseKind.Subtract => "Subtraction",
            ExerciseKind.AddTens => "Adding tens",
            ExerciseKind.SubtractFromTens => "Subtracting from tens",
            ExerciseKind.PlaceValue => "Place value",
            ExerciseKind.WordProblem => "Word problems",
            ExerciseKind.Clock => "Reading clocks",
            ExerciseKind.DigitalClock => "Digital clocks",
            ExerciseKind.Calendar => "Calendar and time",
            ExerciseKind.CoinValue => "Recognising money",
            ExerciseKind.CoinTotal => "Counting money",
            ExerciseKind.Pay => "Paying the exact amount",
            ExerciseKind.Tables => "Multiplication tables",
            ExerciseKind.Multiply => "Multiplication",
            ExerciseKind.MultiplyTens => "Multiplying by tens",
            ExerciseKind.Divide => "Division",
            ExerciseKind.WrittenAdd => "Column addition",
            ExerciseKind.WrittenSubtract => "Column subtraction",
            ExerciseKind.WrittenMultiply => "Column multiplication",
            ExerciseKind.Remainder => "Division with remainders",
            ExerciseKind.LongDivision => "Long division",
            ExerciseKind.MoneyMath => "Money calculations",
            ExerciseKind.DecimalAdd => "Adding decimals",
            ExerciseKind.DecimalSubtract => "Subtracting decimals",
            ExerciseKind.DecimalMultiply => "Multiplying decimals",
            ExerciseKind.DecimalDivide => "Dividing decimals",
            ExerciseKind.DecimalRound => "Rounding decimals",
            ExerciseKind.Length => "Length",
            ExerciseKind.Weight => "Weight",
            ExerciseKind.DecimalToFraction => "Decimals to fractions",
            ExerciseKind.WholeToFraction => "Whole numbers to fractions",
            ExerciseKind.SimplifyFraction => "Simplifying fractions",
            ExerciseKind.MixedToFraction => "Mixed numbers to fractions",
            ExerciseKind.DivisionToFraction => "Division to fractions",
            ExerciseKind.CommonDenominator => "Common denominators",
            ExerciseKind.FractionMath => "Fraction calculations",
            ExerciseKind.Percent => "Percentages",
            ExerciseKind.NumberLine => "Number line",
            ExerciseKind.CompareOrder => "Comparing and ordering",
            ExerciseKind.Shapes => "Shapes",
            ExerciseKind.Symmetry => "Reflection and symmetry",
            ExerciseKind.PracticalMeasure => "Measuring with a ruler",
            ExerciseKind.Perimeter => "Perimeter",
            ExerciseKind.Area => "Area",
            ExerciseKind.Volume => "Volume and capacity",
            ExerciseKind.Temperature => "Temperature",
            ExerciseKind.MapsScale => "Maps and scale",
            ExerciseKind.Ratios => "Ratio tables",
            ExerciseKind.Speed => "Speed",
            ExerciseKind.Graphs => "Charts and tables",
            ExerciseKind.Budget => "Budgeting",
            ExerciseKind.CriticalReasoning => "Critical reasoning",
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
    }

    private static string EnglishCategory(string category)
    {
        return category switch
        {
            "Getallen" => "Numbers", "Tijd" => "Time", "Geld" => "Money",
            "Keer en delen" => "Multiplication and division", "Schriftelijk" => "Written calculations",
            "Meten" => "Measurement", "Kommagetallen" => "Decimals", "Breuken" => "Fractions",
            "Procenten" => "Percentages", "Verhalen" => "Stories",
            "Meetkunde" => "Geometry", "Verhoudingen" => "Ratios", "Gegevens" => "Data",
            _ => throw new ArgumentOutOfRangeException(nameof(category))
        };
    }

    private static string FormatWritten(string left, string right, string operation)
    {
        var width = Math.Max(left.Length, right.Length);
        return $"  {left.PadLeft(width)}\n{operation} {right.PadLeft(width)}\n  {new string('─', width)}";
    }

    private static int Table(int group, int level, Random random)
    {
        int[] tables = group == 4 ? [2, 3, 4, 5, 10] : [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
        return tables[random.Next(level == 1 ? 3 : tables.Length)];
    }
}

public sealed record DenominatorAnswer(int Numerator, int Denominator) : AnswerRule
{
    public override string Example => $"{Numerator}/{Denominator}";

    /// <summary>
    /// Checks that the answer is a fraction with the required numerator and denominator.
    /// </summary>
    /// <param name="text">The fraction entered by the player.</param>
    /// <returns>Whether the answer is correct, incorrect or invalid.</returns>
    public override AnswerResult Check(string text)
    {
        if (!Fractions.TryRead(text, out var numerator, out var denominator))
        {
            return AnswerResult.Invalid;
        }

        return Regex.IsMatch(text.Trim(), @"^\d+\s*/\s*\d+$") &&
               numerator == Numerator && denominator == Denominator
            ? AnswerResult.Correct
            : AnswerResult.Incorrect;
    }
}
