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
    Percent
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

        var match = Regex.Match(text.Trim(), @"^(\d{1,2}):(\d{2})$");
        if (!match.Success || !int.TryParse(match.Groups[1].Value, out var hour) ||
            !int.TryParse(match.Groups[2].Value, out var minute) || hour > 23 || minute > 59)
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
public sealed record SelectionOption(string Value, string Label);

public sealed record CalculationOperands(int Left, int Right);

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
    CalculationOperands? Operands = null);

public sealed record ClockChoice(int Hour, int Minute)
{
    public string Value => $"{Hour:00}:{Minute:00}";
}

public static class Exercises
{
    private static readonly Exercise[] Catalog =
    [
        new(ExerciseKind.Add, "Optellen", "Getallen", "＋", 3),
        new(ExerciseKind.Subtract, "Aftrekken", "Getallen", "−", 3),
        new(ExerciseKind.AddTens, "Tientallen optellen", "Getallen", "＋", 4),
        new(ExerciseKind.SubtractFromTens, "Aftrekken van tientallen", "Getallen", "−", 4),
        new(ExerciseKind.PlaceValue, "Tientallen en eenheden", "Getallen", "🔢", 3),
        new(ExerciseKind.Clock, "Klokkijken", "Tijd", "🕒", 3),
        new(ExerciseKind.Calendar, "Kalender en tijd", "Tijd", "📅", 3),
        new(ExerciseKind.CoinValue, "Geld herkennen", "Geld", "🪙", 3),
        new(ExerciseKind.CoinTotal, "Geld tellen", "Geld", "💰", 3),
        new(ExerciseKind.Pay, "Gepast betalen", "Geld", "🛍", 3),
        new(ExerciseKind.Tables, "Tafels", "Keer en delen", "✕", 4),
        new(ExerciseKind.Multiply, "Vermenigvuldigen", "Keer en delen", "✕", 4),
        new(ExerciseKind.MultiplyTens, "Keer met tientallen", "Keer en delen", "✕", 5),
        new(ExerciseKind.Divide, "Delen", "Keer en delen", "÷", 4),
        new(ExerciseKind.WrittenAdd, "Optellen onder elkaar", "Schriftelijk", "📝", 4),
        new(ExerciseKind.WrittenSubtract, "Aftrekken onder elkaar", "Schriftelijk", "📝", 4),
        new(ExerciseKind.DigitalClock, "Digitale klok", "Tijd", "⏰", 4),
        new(ExerciseKind.Length, "Lengtematen", "Meten", "📏", 4),
        new(ExerciseKind.Weight, "Gewichtsmaten", "Meten", "⚖", 4),
        new(ExerciseKind.WrittenMultiply, "Vermenigvuldigen onder elkaar", "Schriftelijk", "📝", 5),
        new(ExerciseKind.Remainder, "Delen met rest", "Keer en delen", "÷", 5),
        new(ExerciseKind.LongDivision, "Staartdelen", "Schriftelijk", "📝", 5),
        new(ExerciseKind.MoneyMath, "Rekenen met geld", "Geld", "🛍", 5),
        new(ExerciseKind.DecimalAdd, "Kommagetallen optellen", "Kommagetallen", "＋", 6),
        new(ExerciseKind.DecimalSubtract, "Kommagetallen aftrekken", "Kommagetallen", "−", 6),
        new(ExerciseKind.DecimalMultiply, "Keer met kommagetallen", "Kommagetallen", "✕", 5),
        new(ExerciseKind.DecimalDivide, "Delen met kommagetallen", "Kommagetallen", "÷", 5),
        new(ExerciseKind.DecimalRound, "Kommagetallen afronden", "Kommagetallen", "🎯", 5),
        new(ExerciseKind.DecimalToFraction, "Kommagetal naar breuk", "Breuken", "◔", 5),
        new(ExerciseKind.WholeToFraction, "Heel getal naar breuk", "Breuken", "◔", 5),
        new(ExerciseKind.SimplifyFraction, "Breuken vereenvoudigen", "Breuken", "◔", 5),
        new(ExerciseKind.MixedToFraction, "Gemengde breuk omzetten", "Breuken", "◔", 6),
        new(ExerciseKind.DivisionToFraction, "Deling naar breuk", "Breuken", "◔", 6),
        new(ExerciseKind.CommonDenominator, "Gelijknamig maken", "Breuken", "◔", 6),
        new(ExerciseKind.FractionMath, "Rekenen met breuken", "Breuken", "◔", 6),
        new(ExerciseKind.Percent, "Procenten", "Procenten", "%", 7)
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
                a = r.Next(max + 1);
                b = r.Next(max - a + 1);
                if (exercise.Kind == ExerciseKind.WrittenAdd)
                {
                    return Written(a, b, "+", a + b,
                        L("Tel eerst de eenheden en daarna de tientallen.", "Add the ones first, then the tens."));
                }

                return Number($"{a} + {b} = ?", a + b,
                    L("Tel eerst de tientallen en dan de eenheden bij elkaar.", "Add the tens first, then the ones."));
            case ExerciseKind.Subtract:
            case ExerciseKind.WrittenSubtract:
                a = r.Next(max + 1);
                b = r.Next(a + 1);
                if (exercise.Kind == ExerciseKind.WrittenSubtract)
                {
                    return Written(a, b, "−", a - b,
                        L("Trek eerst de eenheden en daarna de tientallen af.",
                            "Subtract the ones first, then the tens."));
                }

                return Number($"{a} − {b} = ?", a - b,
                    L("Je kunt terugtellen of aanvullen.", "You can count backwards or count up."));
            case ExerciseKind.AddTens:
                a = r.Next(1, level == 1 ? 6 : 11) * 10;
                b = r.Next(1, level == 1 ? 6 : 11) * 10;
                return Number($"{a} + {b} = ?", a + b,
                    L("Tel eerst de tientallen en zet er daarna een nul achter.",
                        "Add the tens first, then put a zero after the result."));
            case ExerciseKind.SubtractFromTens:
                a = r.Next(1, level == 1 ? 6 : 11) * 10;
                b = r.Next(1, 10);
                return Number($"{a} − {b} = ?", a - b,
                    L("Tel vanaf het tweede getal verder tot het tiental.",
                        "Count up from the second number to the multiple of ten."));
            case ExerciseKind.PlaceValue:
                a = r.Next(1, 10) * 10 + r.Next(1, 10);
                if (group > 3)
                {
                    a += r.Next(1, 10) * 100;
                }

                return new ExerciseQuestion(
                    L(
                        $"Splits {a} in {(group == 3 ? "tientallen en eenheden" : "honderdtallen, tientallen en eenheden")}.",
                        $"Split {a} into {(group == 3 ? "tens and ones" : "hundreds, tens and ones")}."),
                    L("Schrijf bijvoorbeeld 40 + 2.", "For example, write 40 + 2."),
                    L("Kijk wat elk cijfer waard is op zijn plaats.", "Look at the value of each digit in its place."),
                    new PlaceValueAnswer(a));
            case ExerciseKind.Tables:
                a = table ?? Table(group, level, r);
                b = factor ?? r.Next(1, 11);
                return Number($"{a} × {b} = ?", a * b,
                    L($"Denk aan {b} groepjes van {a}.", $"Think of {b} groups of {a}."));
            case ExerciseKind.Multiply:
                a = Table(group, level, r);
                b = r.Next(1, level == 1 ? 6 : 11);
                return Number($"{a} × {b} = ?", a * b,
                    L($"Denk aan {b} groepjes van {a}.", $"Think of {b} groups of {a}."));
            case ExerciseKind.MultiplyTens:
                a = r.Next(1, 10) * (level > 1 && r.Next(2) == 0 ? 10 : 1);
                b = r.Next(1, 10) * (level == 3 && r.Next(2) == 0 ? 100 : 10);
                return Number($"{a} × {b} = ?", a * b,
                    L("Reken eerst zonder de nullen en zet ze daarna weer achter het antwoord.",
                        "Multiply without the zeros first, then add them to the answer."));
            case ExerciseKind.WrittenMultiply:
                a = r.Next(10, level == 1 ? 100 : 1000);
                b = r.Next(2, level == 1 ? 10 : 30);
                return Written(a, b, "×", a * b,
                        L("Reken per cijfer en tel de tussenantwoorden op.",
                            "Calculate one digit at a time and add the partial results.")) with
                    {
                        Instruction = L("De tussenantwoorden zijn optioneel. Vul onderaan je antwoord in.",
                            "The partial results are optional. Enter your answer at the bottom."),
                        Operands = new CalculationOperands(a, b)
                    };
            case ExerciseKind.Divide:
                b = Table(group, level, r);
                a = r.Next(1, level == 1 ? 6 : 11);
                return Number($"{a * b} ÷ {b} = ?", a,
                    L($"Welke tafel van {b} geeft {a * b}?", $"What multiple of {b} equals {a * b}?"));
            case ExerciseKind.Remainder:
            case ExerciseKind.LongDivision:
                b = r.Next(2, 10);
                var quotient = r.Next(2, level == 1 ? 12 : 100);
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
                    3 => [1, 2, 5, 10, 20],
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
                a = r.Next(1, 1000);
                b = r.Next(a + 1);
                return new ExerciseQuestion(
                    L($"Je hebt € {Euro(a)} en betaalt € {Euro(b)}. Hoeveel euro houd je over?",
                        $"You have € {Euro(a)} and pay € {Euro(b)}. How many euros are left?"),
                    L("Vul een bedrag in euro in.", "Enter an amount in euros."),
                    L("Reken de euro's en centen uit elkaar.", "Calculate the euros and cents separately."),
                    new NumberAnswer((a - b) / 100m));
            case ExerciseKind.DecimalAdd:
            case ExerciseKind.DecimalSubtract:
                a = r.Next(100, 10000);
                b = r.Next(a + 1);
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
                a = r.Next(1, 100);
                b = new[] { 10, 100, 1000 }[level - 1];
                x = a / 10m;
                return Number($"{Dutch(x)} × {b} = ?", x * b,
                    L("Denk na over de plaats van de komma.", "Think about the position of the decimal point."));
            case ExerciseKind.DecimalDivide:
                a = r.Next(1, 100);
                b = new[] { 10, 100, 1000 }[level - 1];
                x = a / 10m;
                return Number($"{Dutch(x)} ÷ {b} = ?", x / b,
                    L("Denk na over de plaats van de komma.", "Think about the position of the decimal point."));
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
                var conversion = conversions[r.Next(conversionCount)];
                a = r.Next(1, level == 1 ? 10 : 30);
                return Number(
                    L($"Hoeveel {conversion.To} is {a} {conversion.From}?",
                        $"How many {conversion.To} are in {a} {conversion.From}?"),
                    a * conversion.Factor,
                    L($"1 {conversion.From} is {Dutch(conversion.Factor)} {conversion.To}.",
                        $"1 {conversion.From} is {Dutch(conversion.Factor)} {conversion.To}."));
            case ExerciseKind.DecimalToFraction:
                a = r.Next(1, 10);
                return Fraction(L($"Schrijf {Dutch(a / 10m)} als een breuk.", $"Write {Dutch(a / 10m)} as a fraction."),
                    a, 10,
                    L("Het cijfer achter de komma geeft tienden aan.",
                        "The digit after the decimal point represents tenths."));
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
                var denominator1 = r.Next(2, 10);
                var denominator2 = r.Next(2, 10);
                var numerator1 = r.Next(1, denominator1);
                var numerator2 = r.Next(1, denominator2);
                var operation = r.Next(4);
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
                b = new[] { 10, 25, 50, 75 }[r.Next(4)];
                a = r.Next(1, 11) * 100;
                return Number(L($"Hoeveel is {b}% van {a}?", $"What is {b}% of {a}?"), a * b / 100m,
                    L("1% is één honderdste deel.", "1% is one hundredth."));
            default:
                throw new ArgumentOutOfRangeException(nameof(exercise));
        }
    }

    private static string EnglishName(ExerciseKind kind)
    {
        return kind switch
        {
            ExerciseKind.Add => "Addition",
            ExerciseKind.Subtract => "Subtraction",
            ExerciseKind.AddTens => "Adding tens",
            ExerciseKind.SubtractFromTens => "Subtracting from tens",
            ExerciseKind.PlaceValue => "Tens and ones",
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
            "Procenten" => "Percentages",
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
