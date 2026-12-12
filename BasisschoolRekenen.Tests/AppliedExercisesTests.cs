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
                    var rows = Match(question.Prompt, @"Packs: ([\d |]+)\nPencils: ([\d |?]+)\n");
                    var packsRow = rows.Groups[1].Value.Split(" | ").Select(int.Parse).ToArray();
                    var pencilsRow = rows.Groups[2].Value.Split(" | ");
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
                    var target = Match(question.Prompt, @"in (\d+) packs\?");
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
                        StringAssert.Contains(question.Prompt, "Each ■ represents 2 books");
                        var bars = Match(question.Prompt, @"Class A: (■+)\s+Class B: (■+)\s+Class C: (■+)");
                        AssertNumber(question, (bars.Groups[3].Length - bars.Groups[1].Length) * 2);
                    }
                    else if (level == 2)
                    {
                        var row = Match(question.Prompt,
                            @"class A: (\d+) books; class B: (\d+) books; class C: (\d+) books");
                        var a = Int(row, 1);
                        var b = Int(row, 2);
                        var c = Int(row, 3);
                        AssertNumber(question, a + b - c);
                    }
                    else
                    {
                        var row = Match(question.Prompt,
                            @"Class A: April (\d+), May (\d+); class B: April (\d+), May (\d+); class C: April (\d+), May (\d+)");
                        var increases = new[] { Int(row, 2) - Int(row, 1), Int(row, 4) - Int(row, 3), Int(row, 6) - Int(row, 5) };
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
                        var count = Int(Match(question.Prompt, @"buy (\d+) notebooks"), 1);
                        AssertNumber(question, prices[0] - count * prices[1]);
                    }
                    else
                    {
                        Assert.AreEqual(3, prices.Length);
                        var count = decimal.Floor((prices[0] - prices[1]) / prices[2]);
                        AssertNumber(question, level == 2 ? count : prices[0] - prices[1] - count * prices[2]);
                    }
                    break;
                }
                case ExerciseKind.CriticalReasoning:
                {
                    bool correct;
                    if (level == 1)
                    {
                        var row = Match(question.Prompt,
                            @"contains (\d+) pencils.*There are (\d+) pencils in (\d+) packs");
                        correct = Int(row, 1) * Int(row, 3) == Int(row, 2);
                    }
                    else if (level == 2)
                    {
                        var row = Match(question.Prompt,
                            @"Of the (\d+) pupils, (\d+) cycle.*'(\d+)%");
                        correct = Int(row, 2) * 100 == Int(row, 1) * Int(row, 3);
                    }
                    else
                    {
                        var row = Match(question.Prompt,
                            @"Monday Noor read (\d+) pages and on Tuesday (\d+) pages.*average of (\d+) pages");
                        correct = Int(row, 1) + Int(row, 2) == 2 * Int(row, 3);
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
                prompts.Add(en.Prompt);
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
