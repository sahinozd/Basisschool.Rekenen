using System.Globalization;
using System.Text.RegularExpressions;
using BasisschoolRekenen_WinUI;

namespace BasisschoolRekenen.Tests;

[TestClass]
public sealed class AppliedExercisesTests
{
    private static readonly ExerciseKind[] Kinds =
    [
        ExerciseKind.Ratios, ExerciseKind.Speed, ExerciseKind.Graphs,
        ExerciseKind.Budget, ExerciseKind.CriticalReasoning
    ];

    [TestMethod]
    public void GeneratedAnswersMatchTheInformationInEachQuestion()
    {
        var graphWinners = new HashSet<string>();
        var claimAnswers = new HashSet<string>();
        foreach (var group in new[] { 7, 8 })
        foreach (var level in new[] { 1, 2, 3 })
        foreach (var kind in Kinds)
        for (var seed = 0; seed < 100; seed++)
        {
            var question = AppliedExercises.Create(kind, group, level, new Random(seed), true);
            switch (kind)
            {
                case ExerciseKind.Ratios:
                {
                    Assert.IsNotNull(question.Table, question.Prompt);
                    Assert.AreEqual(2, question.Table.Rows.Length);
                    Assert.IsFalse(question.Prompt.Contains('|'), question.Prompt);
                    var packsRow = question.Table.Rows[0].Skip(1).Select(int.Parse).ToArray();
                    var pencilsRow = question.Table.Rows[1].Skip(1).ToArray();
                    Assert.AreEqual(level == 3 ? 3 : 2, packsRow.Length);
                    Assert.AreEqual(packsRow.Length, pencilsRow.Length);
                    Assert.AreEqual("?", pencilsRow[^1]);
                    var packs = packsRow[0];
                    var pencils = int.Parse(pencilsRow[0]);
                    Assert.AreEqual(0, pencils % packs);
                    if (level == 3)
                    {
                        Assert.AreEqual(pencils * packsRow[1], packs * int.Parse(pencilsRow[1]));
                    }
                    var target = Match(question.Prompt, @"are in (\d+) \w+\?");
                    Assert.AreEqual(Int(target, 1), packsRow[^1]);
                    AssertNumber(question, pencils * Int(target, 1) / packs);
                    break;
                }
                case ExerciseKind.Speed:
                {
                    if (question.Prompt.Contains("What is its speed"))
                    {
                        var data = Match(question.Prompt, @"for (\d+) km in (\d+) minutes");
                        AssertNumber(question, Int(data, 1) * 60m / Int(data, 2));
                        break;
                    }
                    var speed = Int(Match(question.Prompt, @"constant (\d+) km per hour"), 1);
                    if (level == 1)
                    {
                        var hours = Int(Match(question.Prompt, @"in (\d+) hours\?"), 1);
                        AssertNumber(question, speed * hours);
                    }
                    else if (level == 2)
                    {
                        var minutes = Int(Match(question.Prompt, @"in (\d+) minutes\?"), 1);
                        AssertNumber(question, speed * minutes / 60m);
                    }
                    else
                    {
                        var distance = Int(Match(question.Prompt, @"covers (\d+) km"), 1);
                        AssertNumber(question, distance * 60m / speed);
                    }
                    break;
                }
                case ExerciseKind.Graphs:
                {
                    if (level == 1)
                    {
                        StringAssert.Matches(question.Prompt, new Regex(@"Each ■ represents 2 \w+\."));
                        var bars = Regex.Matches(question.Prompt, @"^(.+): (■+)$", RegexOptions.Multiline);
                        Assert.AreEqual(3, bars.Count, question.Prompt);
                        var asked = Match(question.Prompt, @"How many more \w+ did (.+) \w+ than (.+)\?$");
                        Assert.AreEqual(bars[2].Groups[1].Value, asked.Groups[1].Value, true, question.Prompt);
                        Assert.AreEqual(bars[0].Groups[1].Value, asked.Groups[2].Value, true, question.Prompt);
                        AssertNumber(question, (bars[2].Groups[2].Length - bars[0].Groups[2].Length) * 2);
                    }
                    else if (level == 2)
                    {
                        var table = question.Table;
                        Assert.IsNotNull(table, question.Prompt);
                        Assert.IsTrue(table.HasHeaderRow);
                        Assert.AreEqual(4, table.Rows.Length);
                        Assert.IsTrue(table.Rows.All(row => row.Length == 2));
                        var a = int.Parse(table.Rows[1][1]);
                        var b = int.Parse(table.Rows[2][1]);
                        var c = int.Parse(table.Rows[3][1]);
                        StringAssert.Contains(question.Prompt.ToLowerInvariant(),
                            $"did {table.Rows[1][0]} and {table.Rows[2][0]} together".ToLowerInvariant());
                        AssertNumber(question, a + b - c);
                    }
                    else
                    {
                        var table = question.Table;
                        Assert.IsNotNull(table, question.Prompt);
                        Assert.AreEqual(4, table.Rows.Length);
                        Assert.IsTrue(table.Rows.All(row => row.Length == 3));
                        StringAssert.Contains(question.Prompt, $"from {table.Rows[0][1]} to {table.Rows[0][2]}?");
                        CollectionAssert.AreEqual(table.Rows.Skip(1).Select(row => row[0]).ToArray(),
                            question.SelectionOptions!.Select(option => option.Label).ToArray());
                        var increases = table.Rows.Skip(1)
                            .Select(row => int.Parse(row[2]) - int.Parse(row[1])).ToArray();
                        Assert.AreEqual(1, increases.Count(value => value == increases.Max()));
                        var expected = ((char)('A' + Array.IndexOf(increases, increases.Max()))).ToString();
                        AssertSelection(question, expected);
                        graphWinners.Add(expected);
                    }
                    break;
                }
                case ExerciseKind.Budget:
                {
                    var prices = Regex.Matches(question.Prompt, @"€ (\d+\.\d{2})")
                        .Cast<Match>().Select(m => decimal.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture)).ToArray();
                    if (level == 1)
                    {
                        Assert.AreEqual(2, prices.Length);
                        var count = Int(Match(question.Prompt, @"buys (\d+) "), 1);
                        AssertNumber(question, prices[0] - count * prices[1]);
                    }
                    else
                    {
                        // Order in the text: budget, price per item, one-off charge.
                        Assert.AreEqual(3, prices.Length);
                        var count = decimal.Floor((prices[0] - prices[2]) / prices[1]);
                        AssertNumber(question, level == 2 ? count : prices[0] - prices[2] - count * prices[1]);
                    }
                    break;
                }
                case ExerciseKind.CriticalReasoning:
                {
                    bool correct;
                    var numbers = Regex.Matches(question.Prompt, @"\d+")
                        .Select(m => int.Parse(m.Value, CultureInfo.InvariantCulture)).ToArray();
                    Assert.AreEqual(3, numbers.Length, question.Prompt);
                    StringAssert.Matches(question.Prompt, new Regex(@"says: '.+' Is \w+ right\?$"));
                    if (level == 1)
                    {
                        // Each container holds n things; claim: there are c things in p containers.
                        Match(question.Prompt, @"^Each \w+ contains \d+ .+ 'There are \d+ .+ in \d+ ");
                        correct = numbers[0] * numbers[2] == numbers[1];
                    }
                    else if (level == 2)
                    {
                        Match(question.Prompt, @"^Of the \d+ .*'That is \d+% of the total\.'");
                        Assert.AreEqual(0, numbers[1] * 100 % numbers[0], question.Prompt);
                        correct = numbers[1] * 100 == numbers[0] * numbers[2];
                    }
                    else
                    {
                        Match(question.Prompt, @"^On \w+day .+ and on \w+day .+ an average of \d+ ");
                        correct = numbers[0] + numbers[1] == 2 * numbers[2];
                    }
                    var expected = correct ? "yes" : "no";
                    AssertSelection(question, expected);
                    claimAnswers.Add(expected);
                    break;
                }
            }
        }

        CollectionAssert.AreEquivalent(new[] { "A", "B", "C" }, graphWinners.ToArray());
        CollectionAssert.AreEquivalent(new[] { "yes", "no" }, claimAnswers.ToArray());
    }

    [TestMethod]
    public void TranslationsPreserveMathAndLocalizeGuidanceAndCurrency()
    {
        foreach (var group in new[] { 7, 8 })
        foreach (var level in new[] { 1, 2, 3 })
        foreach (var kind in Kinds)
        {
            var prompts = new HashSet<string>();
            for (var seed = 0; seed < 60; seed++)
            {
                var nl = AppliedExercises.Create(kind, group, level, new Random(seed), false);
                var en = AppliedExercises.Create(kind, group, level, new Random(seed), true);
                Assert.AreEqual(nl.Answer.GetType(), en.Answer.GetType());
                Assert.AreEqual(nl.Answer.Example, en.Answer.Example);
                Assert.AreNotEqual(nl.Prompt, en.Prompt);
                Assert.AreNotEqual(nl.Instruction, en.Instruction);
                Assert.AreNotEqual(nl.Hint, en.Hint);
                Assert.IsFalse(Regex.IsMatch($"{en.Prompt} {en.Instruction} {en.Hint}",
                    @"\b(?:hoeveel|schrijf|vul|denk|eerst|daarna|komma|breuk|noemer|teller|gelijknamig|wijzer|klok|munten|dagen|maanden|seconden|minuten|jaar|schrikkeljaar|antwoord|groepjes|tafel|getal|delen|deel|maal|kies|euro's|tienden|precies|afgerond)\b",
                    RegexOptions.IgnoreCase));
                Assert.AreEqual(AnswerResult.Correct, en.Answer.Check(en.Answer.ExampleFor(true)));
                if (kind == ExerciseKind.Budget)
                {
                    var nlPrices = Regex.Matches(nl.Prompt, @"€ (\d+,\d{2})").Select(m => m.Groups[1].Value.Replace(',', '.')).ToArray();
                    var enPrices = Regex.Matches(en.Prompt, @"€ (\d+\.\d{2})").Select(m => m.Groups[1].Value).ToArray();
                    Assert.IsTrue(nlPrices.Length >= 2);
                    CollectionAssert.AreEqual(nlPrices, enPrices);
                }
                prompts.Add(en.Table is null ? en.Prompt : en.Prompt + string.Join('|', en.Table.Rows.SelectMany(row => row)));
            }
            Assert.IsTrue(prompts.Count > 1, $"{kind}, group {group}, level {level} should vary by seed.");
        }
    }

    [TestMethod]
    public void UnsupportedKindsAndInvalidDifficultyAreRejected()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            AppliedExercises.Create(ExerciseKind.Add, 7, 1, new Random(1), true));
        Assert.ThrowsExactly<ArgumentNullException>(() =>
            AppliedExercises.Create(ExerciseKind.Ratios, 7, 1, null!, true));
        foreach (var kind in Kinds)
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                AppliedExercises.Create(kind, 6, 1, new Random(42), true));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                AppliedExercises.Create(kind, 8, 4, new Random(42), true));
        }
    }

    [TestMethod]
    public void StoriesUseManyDifferentNamesAndObjects()
    {
        foreach (var kind in new[] { ExerciseKind.Budget, ExerciseKind.CriticalReasoning, ExerciseKind.Graphs })
        foreach (var level in new[] { 1, 2, 3 })
        {
            var openings = new HashSet<string>();
            var speakers = new HashSet<string>();
            for (var seed = 0; seed < 80; seed++)
            {
                var prompt = AppliedExercises.Create(kind, 8, level, new Random(seed), false).Prompt;
                // Hide the numbers so only the story (names, objects, situation) is compared.
                openings.Add(Regex.Replace(prompt, @"[\d€,.%]+", "#"));
                var speaker = Regex.Match(prompt, @"(\p{Lu}\p{Ll}+) zegt:");
                if (speaker.Success)
                {
                    speakers.Add(speaker.Groups[1].Value);
                }
            }

            Assert.IsTrue(openings.Count >= 30, $"{kind} level {level} has only {openings.Count} different stories in 80 questions.");
            if (kind == ExerciseKind.CriticalReasoning)
            {
                Assert.IsTrue(speakers.Count >= 10, $"{kind} level {level} has only {speakers.Count} different speakers.");
            }
        }
    }

    [TestMethod]
    public void ShoppingWordProblemsUseDifferentNamesAndThings()
    {
        foreach (var group in new[] { 5, 6 })
        {
            var exercise = Exercises.ForGroup(group).Single(item => item.Kind == ExerciseKind.WordProblem);
            var stories = new HashSet<string>();
            for (var seed = 0; seed < 300; seed++)
            {
                var prompt = Exercises.Create(group, 2, exercise, new Random(seed)).Prompt;
                if (prompt.Contains('€'))
                {
                    StringAssert.Matches(prompt, new Regex(@"^(\p{Lu}\p{Ll}+) heeft € .+ \1 koopt ze allebei\. Hoeveel euro houdt \1 over\?$"));
                    stories.Add(Regex.Replace(prompt, @"[\d€,.]+", "#"));
                }
            }

            Assert.IsTrue(stories.Count >= 40, $"group {group} has only {stories.Count} different shopping stories.");
        }
    }

    [TestMethod]
    public void ShoppingWordProblemsUseRealisticPricesPerThing()
    {
        var ranges = new Dictionary<string, (decimal Min, decimal Max)>
        {
            ["spel"] = (10, 30), ["boek"] = (6, 20), ["puzzel"] = (5, 15), ["knuffel"] = (8, 25),
            ["voetbal"] = (10, 30), ["vlieger"] = (5, 20), ["rugzak"] = (15, 40), ["bordspel"] = (15, 35),
            ["springtouw"] = (3, 10), ["tekenset"] = (5, 15), ["strip"] = (4, 9), ["badmintonset"] = (10, 25)
        };
        var culture = CultureInfo.GetCultureInfo("nl-NL");
        foreach (var group in new[] { 5, 6 })
        foreach (var level in new[] { 1, 2, 3 })
        {
            var exercise = Exercises.ForGroup(group).Single(item => item.Kind == ExerciseKind.WordProblem);
            for (var seed = 0; seed < 300; seed++)
            {
                var prompt = Exercises.Create(group, level, exercise, new Random(seed)).Prompt;
                if (!prompt.Contains('€'))
                {
                    continue;
                }

                var budget = decimal.Parse(Match(prompt, @"heeft € (\d+,\d{2})").Groups[1].Value, culture);
                Assert.AreEqual(decimal.Floor(budget), budget, prompt);
                foreach (Match item in Regex.Matches(prompt, @"(?:Een|een) (\w+) (?:kost )?€ (\d+,\d{2})"))
                {
                    var price = decimal.Parse(item.Groups[2].Value, culture);
                    var (min, max) = ranges[item.Groups[1].Value];
                    Assert.IsTrue(price >= min && price < max + 0.1m, prompt);
                    if (group == 5)
                    {
                        Assert.IsTrue(price < (int)((min + max) / 2) + 0.1m, prompt);
                    }

                    var cents = (int)(price * 100) % 100;
                    Assert.IsTrue(level switch
                    {
                        1 => cents % 50 == 0,
                        2 => cents % 5 == 0,
                        _ => cents % 10 == 9
                    }, prompt);
                }
            }
        }
    }

    [TestMethod]
    public void LongPromptsPutEachSentenceOnItsOwnLine()
    {
        Assert.AreEqual("Kort. Vraag?", PromptLayout.Format("Kort. Vraag?"));
        Assert.AreEqual(
            "Van de 40 appels in de kist zijn er 20 rood.\nSam zegt: 'Dat is 50% van het totaal.'\nKlopt wat Sam zegt?",
            PromptLayout.Format("Van de 40 appels in de kist zijn er 20 rood. Sam zegt: 'Dat is 50% van het totaal.' Klopt wat Sam zegt?"));
        Assert.AreEqual(
            "Lisa heeft €\u00A012,50 te besteden voor de sportdag.\nEén frisbee kost €\u00A02,25.\nHoeveel frisbees kan Lisa kopen?",
            PromptLayout.Format("Lisa heeft € 12,50 te besteden voor de sportdag. Eén frisbee kost € 2,25. Hoeveel frisbees kan Lisa kopen?"));
        Assert.AreEqual("Op woensdag fietste Milan 8\u00A0km en op donderdag 10\u00A0km. Klopt dat?",
            PromptLayout.Format("Op woensdag fietste Milan 8 km en op donderdag 10 km. Klopt dat?"));
        var structured = "Staafgrafiek.\nKlas A: ■■\nHoeveel boeken las klas A in totaal, als elk blokje voor twee boeken staat?";
        Assert.AreEqual(structured, PromptLayout.Format(structured));
    }

    [TestMethod]
    public void ExtremesIncludeExactAndNearlyAffordableBudgets()
    {
        var exact = AppliedExercises.Create(ExerciseKind.Budget, 7, 3, new EdgeRandom(false), true);
        var nearly = AppliedExercises.Create(ExerciseKind.Budget, 8, 3, new EdgeRandom(true), true);
        AssertNumber(exact, 0m);
        AssertNumber(nearly, 4.99m);
        StringAssert.Contains(exact.Prompt, "€ 3.50");
        StringAssert.Contains(nearly.Prompt, "€ 28.99");
        AssertNumber(AppliedExercises.Create(ExerciseKind.Speed, 8, 2, new EdgeRandom(true), true), 45m);
        AssertNumber(AppliedExercises.Create(ExerciseKind.Ratios, 8, 3, new EdgeRandom(true), true), 120m);
    }

    private sealed class EdgeRandom(bool maximum) : Random
    {
        public override int Next(int maxValue) => maximum ? maxValue - 1 : 0;
        public override int Next(int minValue, int maxValue) => maximum ? maxValue - 1 : minValue;
    }

    private static Match Match(string text, string pattern)
    {
        var match = Regex.Match(text, pattern);
        Assert.IsTrue(match.Success, $"Could not match {pattern} in: {text}");
        return match;
    }

    private static int Int(Match match, int group) =>
        int.Parse(match.Groups[group].Value, CultureInfo.InvariantCulture);

    private static void AssertNumber(ExerciseQuestion question, decimal expected)
    {
        Assert.IsInstanceOfType<NumberAnswer>(question.Answer);
        Assert.AreEqual(expected, ((NumberAnswer)question.Answer).Value, question.Prompt);
        Assert.AreEqual(AnswerResult.Incorrect,
            question.Answer.Check((expected + 1).ToString(CultureInfo.InvariantCulture)), question.Prompt);
    }

    private static void AssertSelection(ExerciseQuestion question, string expected)
    {
        Assert.IsInstanceOfType<SelectionAnswer>(question.Answer);
        var answer = (SelectionAnswer)question.Answer;
        Assert.IsNotNull(question.SelectionOptions);
        CollectionAssert.AreEqual(question.SelectionOptions.Select(option => option.Value).ToArray(),
            answer.AllowedValues.ToArray());
        Assert.AreEqual(answer.AllowedValues.Count, answer.AllowedValues.Distinct().Count());
        Assert.AreEqual(AnswerResult.Correct, answer.Check(expected), question.Prompt);
        foreach (var wrong in answer.AllowedValues.Where(value => value != expected))
        {
            Assert.AreEqual(AnswerResult.Incorrect, answer.Check(wrong), question.Prompt);
        }
    }
}
