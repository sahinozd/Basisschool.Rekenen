using System.Globalization;
using System.Text.RegularExpressions;
using BasisschoolRekenen_WinUI;

namespace BasisschoolRekenen.Tests;

[TestClass]
public sealed class DifficultyTests
{
    [TestMethod]
    public void YoungerGroupsPractiseFoundationalCalendarAndMeasurements()
    {
        var random = new Random(348);
        var calendarAnswers = new Dictionary<string, int>
        {
            ["Hoeveel dagen heeft een week?"] = 7,
            ["Hoeveel maanden heeft een jaar?"] = 12,
            ["Hoeveel uren zijn een dag?"] = 24,
            ["Hoeveel minuten heeft een uur?"] = 60,
            ["Hoeveel minuten zijn een half uur?"] = 30,
            ["Hoeveel minuten zijn een kwartier?"] = 15
        };
        for (var group = 3; group <= 4; group++)
        for (var level = 1; level <= 3; level++)
        {
            var calendar = Exercises.ForGroup(group).Single(item => item.Kind == ExerciseKind.Calendar);
            for (var i = 0; i < 200; i++)
            {
                var question = Exercises.Create(group, level, calendar, random);
                Assert.IsNull(question.SelectionOptions, question.Prompt);
                Assert.IsFalse(Regex.IsMatch(question.Prompt, @"schrikkel|millennium|eeuw|202[45]"),
                    question.Prompt);
                var weeks = Regex.Match(question.Prompt, @"Hoeveel dagen zijn (\d+) weken\?");
                if (weeks.Success)
                {
                    Assert.AreEqual(int.Parse(weeks.Groups[1].Value) * 7, ((NumberAnswer)question.Answer).Value);
                }
                else
                {
                    Assert.IsTrue(calendarAnswers.TryGetValue(question.Prompt, out var expected), question.Prompt);
                    Assert.AreEqual(expected, ((NumberAnswer)question.Answer).Value, question.Prompt);
                }
            }
        }

        foreach (var kind in new[] { ExerciseKind.Length, ExerciseKind.Weight })
        for (var level = 1; level <= 3; level++)
        {
            var exercise = Exercises.ForGroup(4).Single(item => item.Kind == kind);
            for (var i = 0; i < 200; i++)
            {
                var question = Exercises.Create(4, level, exercise, random);
                if (kind == ExerciseKind.Weight)
                {
                    var weights = Regex.Match(question.Prompt, @"weegt (\d+) kg en een doos (\d+) kg");
                    Assert.IsTrue(weights.Success, question.Prompt);
                    Assert.AreEqual(int.Parse(weights.Groups[1].Value) + int.Parse(weights.Groups[2].Value),
                        ((NumberAnswer)question.Answer).Value, question.Prompt);
                    continue;
                }

                var match = Regex.Match(question.Prompt, @"^Hoeveel (\w+) is (\d+) (\w+)\?$");
                Assert.IsTrue(match.Success, question.Prompt);
                var pair = $"{match.Groups[3].Value}-{match.Groups[1].Value}";
                Assert.IsTrue(pair is "m-cm" or "cm-mm", question.Prompt);
                var amount = int.Parse(match.Groups[2].Value);
                Assert.AreEqual(amount * (pair == "m-cm" ? 100 : 10),
                    ((NumberAnswer)question.Answer).Value, question.Prompt);
            }
        }

        for (var group = 5; group <= 6; group++)
        for (var level = 1; level <= 3; level++)
        {
            var weight = Exercises.ForGroup(group).Single(item => item.Kind == ExerciseKind.Weight);
            for (var i = 0; i < 100; i++)
            {
                var question = Exercises.Create(group, level, weight, random);
                Assert.IsFalse(question.Prompt.Contains("mg"), question.Prompt);
            }
        }
    }

    [TestMethod]
    public void GroupSixStartsFractionArithmeticWithCommonDenominators()
    {
        var exercise = Exercises.ForGroup(6).Single(item => item.Kind == ExerciseKind.FractionMath);
        var random = new Random(618);
        var operations = new HashSet<string>();
        for (var level = 1; level <= 3; level++)
        for (var i = 0; i < 300; i++)
        {
            var question = Exercises.Create(6, level, exercise, random);
            var match = Regex.Match(question.Prompt, @"^(\d+)/(\d+) ([+−]) (\d+)/(\d+) = \?$");
            Assert.IsTrue(match.Success, question.Prompt);
            var first = int.Parse(match.Groups[1].Value);
            var denominator = int.Parse(match.Groups[2].Value);
            var op = match.Groups[3].Value;
            var second = int.Parse(match.Groups[4].Value);
            Assert.AreEqual(denominator, int.Parse(match.Groups[5].Value), question.Prompt);
            operations.Add(op);
            var numerator = op == "+" ? first + second : first - second;
            Assert.AreEqual(AnswerResult.Correct, question.Answer.Check($"{numerator}/{denominator}"),
                question.Prompt);
        }

        CollectionAssert.AreEquivalent(new[] { "+", "−" }, operations.ToArray());
    }

    [TestMethod]
    public void AdjustedExercisesHaveEquivalentDutchAndEnglishAnswers()
    {
        var cases = new[]
        {
            (3, ExerciseKind.Calendar),
            (4, ExerciseKind.Calendar),
            (4, ExerciseKind.Length),
            (4, ExerciseKind.Weight),
            (5, ExerciseKind.Weight),
            (6, ExerciseKind.Weight),
            (6, ExerciseKind.FractionMath)
        };
        foreach (var (group, kind) in cases)
        for (var level = 1; level <= 3; level++)
        for (var seed = 0; seed < 30; seed++)
        {
            var nlExercise = Exercises.ForGroup(group).Single(item => item.Kind == kind);
            var enExercise = Exercises.ForGroup(group, true).Single(item => item.Kind == kind);
            var nl = Exercises.Create(group, level, nlExercise, new Random(seed));
            var en = Exercises.Create(group, level, enExercise, new Random(seed), english: true);
            Assert.AreEqual(nl.Answer.Example, en.Answer.Example, $"{kind}, group {group}, step {level}");
            Assert.AreEqual(AnswerResult.Correct, en.Answer.Check(en.Answer.ExampleFor(true)), en.Prompt);
        }

    }

    [TestMethod]
    public void UpperGroupArrivalTimesUseTwentyFourHoursAndCanCrossMidnight()
    {
        var crossedMidnight = false;
        for (var group = 7; group <= 8; group++)
        for (var level = 1; level <= 3; level++)
        {
            var nlExercise = Exercises.ForGroup(group).Single(item => item.Kind == ExerciseKind.Calendar);
            var enExercise = Exercises.ForGroup(group, true).Single(item => item.Kind == ExerciseKind.Calendar);
            var seen = 0;
            for (var seed = 0; seed < 1000; seed++)
            {
                var question = Exercises.Create(group, level, nlExercise, new Random(seed));
                if (question.Answer is not DigitalTimeAnswer answer)
                {
                    continue;
                }

                seen++;
                var match = Regex.Match(question.Prompt, @"om (\d{2}):(\d{2}) en rijdt (\d+) minuten");
                Assert.IsTrue(match.Success, question.Prompt);
                var start = int.Parse(match.Groups[1].Value) * 60 + int.Parse(match.Groups[2].Value);
                var duration = int.Parse(match.Groups[3].Value);
                var expected = (start + duration) % (24 * 60);
                Assert.AreEqual(expected, answer.Hour * 60 + answer.Minute, question.Prompt);
                crossedMidnight |= start + duration >= 24 * 60;
                Assert.AreEqual(AnswerResult.Correct, answer.Check($"{expected / 60:00}:{expected % 60:00}"));
                Assert.AreEqual(AnswerResult.Invalid, answer.Check("24:00"));

                var english = Exercises.Create(group, level, enExercise, new Random(seed), english: true);
                Assert.AreEqual(answer.Example, english.Answer.Example);
                Assert.IsInstanceOfType<DigitalTimeAnswer>(english.Answer);
            }

            Assert.IsTrue(seen > 0, $"group {group}, step {level}");
        }

        Assert.IsTrue(crossedMidnight);
        Assert.AreEqual(AnswerResult.Incorrect, new DigitalTimeAnswer(3, 30).Check("15:30"));
        Assert.AreEqual(AnswerResult.Invalid, new DigitalTimeAnswer(3, 30).Check("03:60"));
    }

    [TestMethod]
    public void MultiplicationAndDivisionGrowWithGroupAndStep()
    {
        var largestDivisionByStep = new int[3];
        for (var group = 4; group <= 8; group++)
        for (var level = 1; level <= 3; level++)
        {
            var random = new Random(group * 100 + level);
            var catalog = Exercises.ForGroup(group);
            foreach (var kind in new[] { ExerciseKind.Multiply, ExerciseKind.Divide })
            {
                var exercise = catalog.Single(item => item.Kind == kind);
                for (var i = 0; i < 500; i++)
                {
                    var question = Exercises.Create(group, level, exercise, random);
                    var match = Regex.Match(question.Prompt, @"^(\d+) ([×÷]) (\d+) = \?$");
                    Assert.IsTrue(match.Success, question.Prompt);
                    var left = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
                    var right = int.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture);
                    var answer = ((NumberAnswer)question.Answer).Value;
                    if (kind == ExerciseKind.Multiply)
                    {
                        Assert.AreEqual(left * right, answer, question.Prompt);
                        if (group == 8)
                        {
                            Assert.IsTrue(left >= 50 && right >= 4, question.Prompt);
                            Assert.IsTrue(left <= 999 && right <= 19, question.Prompt);
                        }
                    }
                    else
                    {
                        Assert.AreEqual(0, left % right, question.Prompt);
                        Assert.AreEqual(left / right, answer, question.Prompt);
                        if (group == 4)
                        {
                            Assert.IsTrue(left <= 100, question.Prompt);
                        }
                        if (group == 8)
                        {
                            Assert.IsTrue(left >= 100 && right >= 4 && answer >= 25, question.Prompt);
                            Assert.IsTrue(right <= 20 && answer <= 250, question.Prompt);
                            largestDivisionByStep[level - 1] = Math.Max(largestDivisionByStep[level - 1], (int)answer);
                        }
                    }
                }
            }
        }

        Assert.IsTrue(largestDivisionByStep[0] < largestDivisionByStep[1]);
        Assert.IsTrue(largestDivisionByStep[1] < largestDivisionByStep[2]);
        var tables = Exercises.ForGroup(8).Single(item => item.Kind == ExerciseKind.Tables);
        var review = Exercises.Create(8, 1, tables, table: 2, factor: 5);
        Assert.AreEqual("2 × 5 = ?", review.Prompt);
    }

    [TestMethod]
    public void LargerWrittenCalculationsAndRemaindersRemainCorrect()
    {
        var sawTwoDigitDivisor = false;
        var sawFourDigitDividend = false;
        for (var group = 5; group <= 8; group++)
        for (var level = 1; level <= 3; level++)
        {
            var random = new Random(group * 10 + level);
            foreach (var kind in new[] { ExerciseKind.WrittenMultiply, ExerciseKind.Remainder, ExerciseKind.LongDivision })
            {
                var exercise = Exercises.ForGroup(group).Single(item => item.Kind == kind);
                for (var i = 0; i < 200; i++)
                {
                    var question = Exercises.Create(group, level, exercise, random);
                    if (kind == ExerciseKind.WrittenMultiply)
                    {
                        var operands = question.Operands!;
                        Assert.AreEqual(operands.Left * operands.Right, ((NumberAnswer)question.Answer).Value);
                        Assert.IsTrue(operands.Left <= 9999 && operands.Right <= 99);
                        continue;
                    }

                    var match = Regex.Match(question.Prompt, @"^(\d+) ÷ (\d+) = \?$");
                    Assert.IsTrue(match.Success, question.Prompt);
                    var dividend = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
                    var divisor = int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);
                    var answer = (RemainderAnswer)question.Answer;
                    Assert.AreEqual(dividend / divisor, answer.Quotient);
                    Assert.AreEqual(dividend % divisor, answer.Remainder);
                    Assert.IsTrue(answer.Remainder > 0 && answer.Remainder < divisor);
                    if (kind == ExerciseKind.LongDivision)
                    {
                        Assert.AreEqual(new CalculationOperands(dividend, divisor), question.Operands);
                        Assert.IsTrue(dividend <= 9999);
                        if (group == 8)
                        {
                            sawTwoDigitDivisor |= divisor >= 10;
                            sawFourDigitDividend |= dividend >= 1000;
                        }
                    }
                }
            }
        }

        Assert.IsTrue(sawTwoDigitDivisor);
        Assert.IsTrue(sawFourDigitDividend);
    }

    [TestMethod]
    public void WordProblemsHaveCorrectAnswersInBothLanguagesForEveryGroupAndStep()
    {
        var culture = CultureInfo.GetCultureInfo("nl-NL");
        for (var group = 3; group <= 8; group++)
        for (var level = 1; level <= 3; level++)
        {
            var exercise = Exercises.ForGroup(group).Single(item => item.Kind == ExerciseKind.WordProblem);
            var englishExercise = Exercises.ForGroup(group, true).Single(item => item.Kind == ExerciseKind.WordProblem);
            var seen = new HashSet<int>();
            for (var seed = 0; seed < 100; seed++)
            {
                var question = Exercises.Create(group, level, exercise, new Random(seed));
                var english = Exercises.Create(group, level, englishExercise, new Random(seed), english: true);
                var numbers = Regex.Matches(question.Prompt, @"\d+(?:,\d+)?")
                    .Select(match => decimal.Parse(match.Value, culture)).ToArray();
                decimal expected;
                int type;
                if (group == 3)
                {
                    type = question.Prompt.Contains("boeken") ? 0 : question.Prompt.Contains("potloden") ? 1 : 2;
                    expected = type switch
                    {
                        0 => numbers[0] + numbers[1],
                        1 => numbers[0] - numbers[1],
                        _ => numbers[0] + numbers[1] - numbers[2]
                    };
                    Assert.IsTrue(expected <= 5 + level * 5, question.Prompt);
                }
                else if (group == 4)
                {
                    type = question.Prompt.Contains("blaadjes") ? 0 : question.Prompt.Contains("bakjes") ? 1 : 2;
                    expected = type switch
                    {
                        0 => numbers[0] + numbers[1],
                        1 => numbers[0] * numbers[1],
                        _ => numbers[0] / numbers[1]
                    };
                    Assert.IsTrue(expected <= 100, question.Prompt);
                }
                else if (group <= 6)
                {
                    type = question.Prompt.Contains("knutselmiddag") ? 0 : question.Prompt.Contains("stickers") ? 1 : 2;
                    expected = type switch
                    {
                        0 => numbers[0] * numbers[1] - numbers[2],
                        1 => numbers[0] / numbers[1],
                        _ => numbers[0] - numbers[1] - numbers[2]
                    };
                }
                else
                {
                    type = question.Prompt.Contains("fiets") ? 0 : question.Prompt.Contains("boeken") ? 1 : 2;
                    expected = type switch
                    {
                        0 => numbers[0] * (100 - numbers[1]) / 100,
                        1 => numbers[0] - numbers[0] / numbers[2] * numbers[1],
                        _ => numbers[1] / numbers[0] * numbers[2]
                    };
                }

                seen.Add(type);
                Assert.AreEqual(expected, ((NumberAnswer)question.Answer).Value, question.Prompt);
                Assert.AreEqual(expected, ((NumberAnswer)english.Answer).Value, english.Prompt);
                Assert.AreEqual(AnswerResult.Correct, question.Answer.Check(expected.ToString(culture)));
            }

            Assert.AreEqual(3, seen.Count, $"group {group}, step {level}");
        }
    }

    [TestMethod]
    public void MoneyAndElapsedTimeQuestionsMatchTheirDisplayedValues()
    {
        var culture = CultureInfo.GetCultureInfo("nl-NL");
        for (var group = 5; group <= 8; group++)
        for (var level = 1; level <= 3; level++)
        {
            var random = new Random(group * 100 + level);
            var money = Exercises.ForGroup(group).Single(item => item.Kind == ExerciseKind.MoneyMath);
            var calendar = Exercises.ForGroup(group).Single(item => item.Kind == ExerciseKind.Calendar);
            var sawElapsedTime = false;
            for (var i = 0; i < 200; i++)
            {
                var question = Exercises.Create(group, level, money, random);
                var amounts = Regex.Matches(question.Prompt, @"€ (\d+,\d{2})")
                    .Select(match => decimal.Parse(match.Groups[1].Value, culture)).ToArray();
                Assert.AreEqual(3, amounts.Length, question.Prompt);
                Assert.AreEqual(amounts[0] - amounts[1] - amounts[2], ((NumberAnswer)question.Answer).Value);

                var timeQuestion = Exercises.Create(group, level, calendar, random);
                var times = Regex.Matches(timeQuestion.Prompt, @"(\d{2}):(\d{2})");
                if (times.Count != 2)
                {
                    continue;
                }

                sawElapsedTime = true;
                int Minutes(Match match) => int.Parse(match.Groups[1].Value) * 60 + int.Parse(match.Groups[2].Value);
                var pause = Regex.Match(timeQuestion.Prompt, @"met (\d+) minuten pauze");
                var expected = Minutes(times[1]) - Minutes(times[0]) +
                               (pause.Success ? -int.Parse(pause.Groups[1].Value) : 0);
                Assert.AreEqual(expected, ((NumberAnswer)timeQuestion.Answer).Value, timeQuestion.Prompt);
                Assert.AreEqual(group >= 7, pause.Success, timeQuestion.Prompt);
            }

            Assert.IsTrue(sawElapsedTime);
        }
    }

    [TestMethod]
    public void AdvancedPercentagesAndPlaceValuesMatchTheirQuestions()
    {
        var sawNonHundredBase = false;
        var sawOverHundredPercent = false;
        var random = new Random(823);
        foreach (var kind in new[] { ExerciseKind.Percent, ExerciseKind.PlaceValue })
        {
            var exercise = Exercises.ForGroup(8).Single(item => item.Kind == kind);
            for (var level = 1; level <= 3; level++)
            for (var i = 0; i < 300; i++)
            {
                var question = Exercises.Create(8, level, exercise, random);
                if (kind == ExerciseKind.Percent)
                {
                    var match = Regex.Match(question.Prompt, @"(\d+)% van (\d+)");
                    Assert.IsTrue(match.Success, question.Prompt);
                    var percent = int.Parse(match.Groups[1].Value);
                    var number = int.Parse(match.Groups[2].Value);
                    Assert.AreEqual(number * percent / 100m, ((NumberAnswer)question.Answer).Value);
                    sawNonHundredBase |= number % 100 != 0;
                    sawOverHundredPercent |= percent > 100;
                }
                else
                {
                    var value = ((PlaceValueAnswer)question.Answer).Value;
                    Assert.IsTrue(value is >= 100000 and <= 999999, question.Prompt);
                    var parts = Enumerable.Range(0, 6).Select(power => (int)Math.Pow(10, power))
                        .Select(place => value / place % 10 * place).Where(part => part != 0);
                    Assert.AreEqual(AnswerResult.Correct, question.Answer.Check(string.Join(" + ", parts)));
                }
            }
        }

        Assert.IsTrue(sawNonHundredBase);
        Assert.IsTrue(sawOverHundredPercent);
    }

    [TestMethod]
    public void DecimalAndMoneySkillsProgressWithoutLosingAccuracy()
    {
        var culture = CultureInfo.GetCultureInfo("nl-NL");
        var random = new Random(993);
        for (var group = 5; group <= 8; group++)
        {
            var catalog = Exercises.ForGroup(group);
            var fraction = catalog.Single(item => item.Kind == ExerciseKind.DecimalToFraction);
            var multiply = catalog.Single(item => item.Kind == ExerciseKind.DecimalMultiply);
            var divide = catalog.Single(item => item.Kind == ExerciseKind.DecimalDivide);
            for (var level = 1; level <= 3; level++)
            for (var i = 0; i < 100; i++)
            {
                var conversion = Exercises.Create(group, level, fraction, random);
                var match = Regex.Match(conversion.Prompt, @"Schrijf (0,\d+) als");
                Assert.IsTrue(match.Success, conversion.Prompt);
                var number = decimal.Parse(match.Groups[1].Value, culture);
                var denominator = group >= 6 && (group >= 7 || level > 1) ? 100 : 10;
                Assert.AreEqual(denominator == 100 ? 2 : 1, match.Groups[1].Value.Split(',')[1].Length);
                Assert.AreEqual(AnswerResult.Correct,
                    conversion.Answer.Check($"{(int)(number * denominator)}/{denominator}"), conversion.Prompt);

                foreach (var exercise in new[] { multiply, divide })
                {
                    var question = Exercises.Create(group, level, exercise, random);
                    var parts = question.Prompt.Split(' ');
                    var left = decimal.Parse(parts[0], culture);
                    var right = decimal.Parse(parts[2], culture);
                    Assert.AreEqual(exercise.Kind == ExerciseKind.DecimalMultiply ? left * right : left / right,
                        ((NumberAnswer)question.Answer).Value, question.Prompt);
                    if (group >= 6 && level == 3)
                    {
                        Assert.IsTrue(right is >= 2 and <= 9, question.Prompt);
                    }
                }
            }
        }

        var coinValue = Exercises.ForGroup(3).Single(item => item.Kind == ExerciseKind.CoinValue);
        var seenEuros = new HashSet<int>();
        for (var i = 0; i < 100; i++)
        {
            var question = Exercises.Create(3, 1, coinValue, random);
            seenEuros.Add((int)(((NumberAnswer)question.Answer).Value * 100));
        }
        CollectionAssert.AreEquivalent(new[] { 100, 200, 500, 1000 }, seenEuros.ToArray());
    }
}
