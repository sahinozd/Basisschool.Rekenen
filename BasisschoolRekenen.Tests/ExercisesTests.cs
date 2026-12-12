using System.Globalization;
using System.Text.RegularExpressions;
using BasisschoolRekenen_WinUI;

namespace BasisschoolRekenen.Tests;

[TestClass]
public sealed class ExercisesTests
{
    [TestMethod]
    public void EveryExerciseUsesOneFluentIconInBothLanguages()
    {
        var english = Exercises.ForGroup(8, true).ToDictionary(exercise => exercise.Kind);
        foreach (var exercise in Exercises.ForGroup(8))
        {
            Assert.AreEqual(1, exercise.Icon.Length, exercise.Kind.ToString());
            Assert.IsTrue(exercise.Icon[0] is >= '\uE000' and <= '\uF8FF', exercise.Kind.ToString());
            Assert.AreEqual(exercise.Icon, english[exercise.Kind].Icon, exercise.Kind.ToString());
        }
    }

    /// <summary>
    /// Checks that every exercise has guidance in Dutch and English.
    /// </summary>
    [TestMethod]
    public void EveryExerciseHasGuidanceInBothLanguages()
    {
        foreach (var exercise in Exercises.ForGroup(8))
        {
            var nl = ExerciseGuides.For(exercise.Kind, false);
            var en = ExerciseGuides.For(exercise.Kind, true);
            Assert.IsFalse(string.IsNullOrWhiteSpace(nl.Text), exercise.Kind.ToString());
            Assert.IsFalse(string.IsNullOrWhiteSpace(en.Text), exercise.Kind.ToString());
            Assert.AreNotEqual(nl.Text, en.Text, exercise.Kind.ToString());
            Assert.IsTrue(Uri.TryCreate(nl.Link, UriKind.Absolute, out var uri) && uri.Scheme == "https",
                exercise.Kind.ToString());
        }
    }

    /// <summary>
    /// Checks that English guidance links use English resources instead of Dutch ones.
    /// </summary>
    [TestMethod]
    public void EnglishGuidanceLinksMatchTheSelectedLanguage()
    {
        foreach (var exercise in Exercises.ForGroup(8))
        {
            var dutch = ExerciseGuides.For(exercise.Kind, false);
            var english = ExerciseGuides.For(exercise.Kind, true);
            Assert.IsTrue(Uri.TryCreate(english.Link, UriKind.Absolute, out var uri) && uri.Scheme == "https",
                exercise.Kind.ToString());
            if (dutch.Link is not null)
            {
                Assert.AreNotEqual(dutch.Link, english.Link, exercise.Kind.ToString());
            }

        }

        Assert.AreEqual("https://www.mathsisfun.com/long_division2.html",
            ExerciseGuides.For(ExerciseKind.LongDivision, true).Link);
        Assert.AreEqual(
            "https://www.rekenen-oefenen.nl/instruction/rekenen/getallen/basisbewerkingen/delen/staartdelen/staartdelen-1",
            ExerciseGuides.For(ExerciseKind.LongDivision, false).Link);
    }

    [TestMethod]
    [DataRow(ExerciseKind.WordProblem, false, "https://wijzeroverdebasisschool.nl/uitleg/redactiesommen#stappenplan")]
    [DataRow(ExerciseKind.WordProblem, true, "https://www.mathsisfun.com/algebra/word-questions-solving.html")]
    [DataRow(ExerciseKind.PlaceValue, false, "https://www.rekenen-oefenen.nl/instruction/rekenen/getallen/getallen-en-getalrelaties/getalbegrip/de-opbouw-van-getallen")]
    [DataRow(ExerciseKind.DigitalClock, false, "https://www.rekenen-oefenen.nl/instruction/rekenen/meten-en-meetkunde/tijd/klokkijken/de-digitale-klok/de-digitale-klok")]
    [DataRow(ExerciseKind.Remainder, false, "https://www.rekenen-oefenen.nl/instruction/rekenen/getallen/basisbewerkingen/delen/groepjes-maken-met-rest")]
    [DataRow(ExerciseKind.Remainder, true, "https://www.mathsisfun.com/numbers/division-remainder.html")]
    [DataRow(ExerciseKind.DecimalToFraction, false, "https://www.rekenen-oefenen.nl/instruction/rekenen/verhoudingen/procenten/relatie-tussen-breuken-procenten-en-kommagetallen/van-kommagetal-naar-breuk")]
    [DataRow(ExerciseKind.DecimalSubtract, false, "https://wijzeroverdebasisschool.nl/uitleg/kommagetallen-minsommen")]
    public void GuidanceLinksPointToExplanationsForTheExercise(ExerciseKind kind, bool english, string expectedLink)
    {
        Assert.AreEqual(expectedLink, ExerciseGuides.For(kind, english).Link);
    }

    /// <summary>
    /// Checks that Dutch and English questions use the same maths for the same random seed.
    /// </summary>
    [TestMethod]
    public void EnglishAndDutchGenerateTheSameMathsForEveryExercise()
    {
        var dutch = Exercises.ForGroup(8);
        var english = Exercises.ForGroup(8, true);
        Assert.AreEqual(dutch.Count, english.Count);
        foreach (var translated in english)
        {
            var original = dutch.Single(item => item.Kind == translated.Kind);
            Assert.AreNotEqual(original.Name, translated.Name, translated.Kind.ToString());
            Assert.AreNotEqual(original.Category, translated.Category, translated.Kind.ToString());
            for (var seed = 0; seed < 80; seed++)
            {
                var nl = Exercises.Create(8, 3, original, new Random(seed));
                var en = Exercises.Create(8, 3, translated, new Random(seed), english: true);
                Assert.AreEqual(nl.Answer.GetType(), en.Answer.GetType(), translated.Kind.ToString());
                Assert.AreEqual(nl.Answer.Example, en.Answer.Example, translated.Kind.ToString());
                Assert.AreEqual(AnswerResult.Correct, en.Answer.Check(en.Answer.ExampleFor(true)),
                    translated.Kind.ToString());
                Assert.IsFalse(string.IsNullOrWhiteSpace(en.Instruction));
                Assert.IsFalse(string.IsNullOrWhiteSpace(en.Hint));
                var dutchAgain = Exercises.Create(8, 3, original, new Random(seed));
                Assert.AreEqual(nl.Prompt, dutchAgain.Prompt);
                Assert.AreEqual(nl.Instruction, dutchAgain.Instruction);
                Assert.AreEqual(nl.Hint, dutchAgain.Hint);
                if (nl.Coins is not null)
                {
                    CollectionAssert.AreEqual(nl.Coins.ToArray(), en.Coins!.ToArray());
                }
            }
        }
    }

    /// <summary>
    /// Checks that English instructions and hints do not fall back to Dutch.
    /// </summary>
    [TestMethod]
    public void EveryEnglishExerciseContainsEnglishGuidanceWithoutDutchFallback()
    {
        for (var group = 3; group <= 8; group++)
        {
            foreach (var exercise in Exercises.ForGroup(group, true))
            {
                for (var level = 1; level <= 3; level++)
                {
                    var random = new Random(1984);
                    for (var i = 0; i < 60; i++)
                    {
                        var q = Exercises.Create(group, level, exercise, random, english: true);
                        var text = $"{q.Prompt} {q.Instruction} {q.Hint}";
                        Assert.IsFalse(Regex.IsMatch(text,
                                @"\b(?:hoeveel|schrijf|vul|denk|eerst|daarna|komma|breuk|noemer|teller|gelijknamig|wijzer|klok|munten|dagen|maanden|seconden|minuten|jaar|schrikkeljaar|antwoord|groepjes|tafel|getal|delen|deel|maal|kies|euro's|tienden|precies|afgerond)\b",
                                RegexOptions.IgnoreCase), $"{exercise.Kind}: {text}");
                        Assert.IsTrue(Regex.IsMatch(q.Instruction, @"[A-Za-z]"), exercise.Kind.ToString());
                        Assert.IsTrue(Regex.IsMatch(q.Hint, @"[A-Za-z]"), exercise.Kind.ToString());
                    }
                }
            }
        }
    }

    /// <summary>
    /// Checks that English examples and answers work alongside Dutch forms.
    /// </summary>
    [TestMethod]
    public void EnglishAnswersAndExamplesSupportBothLanguages()
    {
        var remainder = new RemainderAnswer(4, 2);
        Assert.AreEqual("4 remainder 2", remainder.ExampleFor(true));
        Assert.AreEqual(AnswerResult.Correct, remainder.Check("4 remainder 2"));
        Assert.AreEqual(AnswerResult.Correct, remainder.Check("4 rest 2"));
        Assert.AreEqual(AnswerResult.Incorrect, remainder.Check("4 remainder 1"));
        var common = new CommonDenominatorAnswer(1, 2, 1, 3);
        Assert.AreEqual("3/6 and 2/6", common.ExampleFor(true));
        Assert.AreEqual(AnswerResult.Correct, common.Check("3/6 and 2/6"));
        Assert.AreEqual(AnswerResult.Incorrect, common.Check("3/6 and 3/6"));
        Assert.AreEqual("1.25", new NumberAnswer(1.25m).ExampleFor(true));
    }

    /// <summary>
    /// Checks that English questions use English months, decimal notation and instructions.
    /// </summary>
    [TestMethod]
    public void EnglishPromptsLocalizeMonthsDecimalsAndInstructions()
    {
        var calendar = Exercises.ForGroup(8, true).Single(x => x.Kind == ExerciseKind.Calendar);
        var fraction = Exercises.ForGroup(8, true).Single(x => x.Kind == ExerciseKind.CommonDenominator);
        var decimals = Exercises.ForGroup(8, true).Single(x => x.Kind == ExerciseKind.DecimalAdd);
        var enFraction = Exercises.Create(8, 1, fraction, new Random(2), english: true);
        StringAssert.Contains(enFraction.Prompt, "and");
        StringAssert.Contains(enFraction.Instruction, "and");
        var enDecimals = Exercises.Create(8, 1, decimals, new Random(2), english: true);
        StringAssert.Contains(enDecimals.WorkLayout!, ".");
        var foundMonth = false;
        var random = new Random(5);
        for (var i = 0; i < 100; i++)
        {
            var question = Exercises.Create(8, 1, calendar, random, english: true);
            if (Regex.IsMatch(question.Prompt, @"^How many days are in [A-Z][a-z]+ 202[45]\?$"))
            {
                foundMonth = true;
            }
        }

        Assert.IsTrue(foundMonth);
    }

    /// <summary>
    /// Checks that every generated question accepts its own example answer.
    /// </summary>
    [TestMethod]
    public void EveryGeneratedQuestionAcceptsItsExampleAnswer()
    {
        var random = new Random(127);
        for (var group = 3; group <= 8; group++)
        for (var level = 1; level <= 3; level++)
        {
            foreach (var exercise in Exercises.ForGroup(group))
            {
                for (var i = 0; i < 50; i++)
                {
                    var question = Exercises.Create(group, level, exercise, random);
                    Assert.AreEqual(AnswerResult.Correct, question.Answer.Check(question.Answer.Example),
                        $"{exercise.Name}: {question.Prompt} / {question.Answer.Example}");
                    Assert.IsFalse(string.IsNullOrWhiteSpace(question.Hint));
                }
            }
        }
    }

    /// <summary>
    /// Checks Dutch number notation and equivalent fraction answers.
    /// </summary>
    [TestMethod]
    public void NumberAndFractionAnswersHandleDutchNotationAndEquivalence()
    {
        Assert.AreEqual(AnswerResult.Correct, new NumberAnswer(1.25m).Check("1,25"));
        Assert.AreEqual(AnswerResult.Correct, new NumberAnswer(1.25m).Check("1.25"));
        Assert.AreEqual(AnswerResult.Invalid, new NumberAnswer(1.25m).Check("1,2,5"));
        Assert.AreEqual(AnswerResult.Correct, new FractionAnswer(1, 2).Check("2/4"));
        Assert.AreEqual(AnswerResult.Correct, new FractionAnswer(3, 2).Check("1 1/2"));
        Assert.AreEqual(AnswerResult.Correct, new FractionAnswer(2, 1).Check("2"));
        Assert.AreEqual(AnswerResult.Incorrect, new FractionAnswer(3, 2, Improper: true).Check("1 1/2"));
        Assert.AreEqual(AnswerResult.Incorrect, new FractionAnswer(1, 2, true).Check("2/4"));
        Assert.AreEqual(AnswerResult.Invalid, new FractionAnswer(1, 2).Check("1/0"));
        Assert.AreEqual(AnswerResult.Correct, new DenominatorAnswer(6, 3).Check("6/3"));
        Assert.AreEqual(AnswerResult.Incorrect, new DenominatorAnswer(6, 3).Check("2/1"));
        Assert.AreEqual(AnswerResult.Incorrect, new DenominatorAnswer(6, 3).Check("2 0/3"));
    }

    /// <summary>
    /// Checks decimal division and rounding answers against the displayed question.
    /// </summary>
    [TestMethod]
    public void DecimalDivisionAndRoundingMatchTheDisplayedQuestion()
    {
        var catalog = Exercises.ForGroup(8);
        var divide = catalog.Single(e => e.Kind == ExerciseKind.DecimalDivide);
        var round = catalog.Single(e => e.Kind == ExerciseKind.DecimalRound);
        var culture = CultureInfo.GetCultureInfo("nl-NL");
        for (var level = 1; level <= 3; level++)
        {
            var random = new Random(level);
            for (var i = 0; i < 250; i++)
            {
                var division = Exercises.Create(8, level, divide, random);
                var parts = division.Prompt.Split(' ');
                var dividend = decimal.Parse(parts[0], culture);
                var divisor = decimal.Parse(parts[2], culture);
                Assert.AreEqual(dividend / divisor, ((NumberAnswer)division.Answer).Value, division.Prompt);
                if (dividend != decimal.Truncate(dividend))
                {
                    StringAssert.Contains(parts[0], ",");
                }

                var rounding = Exercises.Create(8, level, round, random);
                var match = Regex.Match(rounding.Prompt, @"Rond ([0-9,]+) af");
                Assert.IsTrue(match.Success, rounding.Prompt);
                var value = decimal.Parse(match.Groups[1].Value, culture);
                Assert.AreEqual(Math.Floor(value * 10m + 0.5m) / 10m,
                    ((NumberAnswer)rounding.Answer).Value, rounding.Prompt);
            }
        }
    }

    /// <summary>
    /// Checks the conversion factors used for weight and length.
    /// </summary>
    [TestMethod]
    public void AllWeightAndLengthConversionsUseCorrectFactors()
    {
        var units = new Dictionary<string, decimal>
        {
            ["kg"] = 1000m, ["g"] = 1m, ["mg"] = 0.001m,
            ["km"] = 1000m, ["m"] = 1m, ["dm"] = 0.1m,
            ["cm"] = 0.01m, ["mm"] = 0.001m
        };
        var dutchNames = new Dictionary<string, string>
        {
            ["kg"] = "kilogram", ["g"] = "gram", ["mg"] = "milligram",
            ["km"] = "kilometer", ["m"] = "meter", ["dm"] = "decimeter",
            ["cm"] = "centimeter", ["mm"] = "millimeter"
        };
        var englishNames = new Dictionary<string, string>
        {
            ["kg"] = "kilogram", ["g"] = "gram", ["mg"] = "milligram",
            ["km"] = "kilometre", ["m"] = "metre", ["dm"] = "decimetre",
            ["cm"] = "centimetre", ["mm"] = "millimetre"
        };
        var sawTwoKilograms = false;
        foreach (var exercise in Exercises.ForGroup(8).Where(e => e.Kind is ExerciseKind.Weight or ExerciseKind.Length))
        {
            var seen = new HashSet<string>();
            var english = Exercises.ForGroup(8, true).Single(e => e.Kind == exercise.Kind);
            for (var i = 0; i < 500; i++)
            {
                var question = Exercises.Create(8, 3, exercise, new Random(i));
                var translated = Exercises.Create(8, 3, english, new Random(i), english: true);
                var match = Regex.Match(question.Prompt, @"^Hoeveel (\w+) is (\d+) (\w+)\?$");
                Assert.IsTrue(match.Success, question.Prompt);
                string to = match.Groups[1].Value, from = match.Groups[3].Value;
                var amount = int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);
                if (from == "kg" && to == "g" && amount == 2)
                {
                    sawTwoKilograms = true;
                    Assert.AreEqual(AnswerResult.Correct, question.Answer.Check("2000"));
                }
                Assert.AreEqual(amount * units[from] / units[to], ((NumberAnswer)question.Answer).Value,
                    question.Prompt);
                StringAssert.Contains(question.Instruction, $"{from} = {dutchNames[from]}");
                StringAssert.Contains(question.Instruction, $"{to} = {dutchNames[to]}");
                StringAssert.Contains(translated.Instruction, $"{from} = {englishNames[from]}");
                StringAssert.Contains(translated.Instruction, $"{to} = {englishNames[to]}");
                seen.Add($"{from}-{to}");
            }

            Assert.AreEqual(exercise.Kind == ExerciseKind.Weight ? 4 : 8, seen.Count);
        }

        Assert.IsTrue(sawTwoKilograms);
        var weight = Exercises.ForGroup(4).Single(e => e.Kind == ExerciseKind.Weight);
        StringAssert.Contains(Exercises.Create(4, 1, weight, new Random(1)).Instruction, "kg = kilogram");
    }

    /// <summary>
    /// Checks that answers with multiple parts validate each part.
    /// </summary>
    [TestMethod]
    public void CompositeAnswersValidateBothParts()
    {
        var common = new CommonDenominatorAnswer(1, 2, 1, 3);
        Assert.AreEqual(AnswerResult.Correct, common.Check("3/6 en 2/6"));
        Assert.AreEqual(AnswerResult.Correct, common.Check("6/12; 4/12"));
        Assert.AreEqual(AnswerResult.Incorrect, common.Check("1/2 en 1/3"));
        Assert.AreEqual(AnswerResult.Incorrect, common.Check("3/6 en 3/6"));
        Assert.AreEqual(AnswerResult.Correct, new RemainderAnswer(4, 2).Check("4 rest 2"));
        Assert.AreEqual(AnswerResult.Incorrect, new RemainderAnswer(4, 2).Check("4 rest 1"));
        Assert.AreEqual(AnswerResult.Correct, new TimeAnswer(3, 5).Check("03:05"));
        Assert.AreEqual(AnswerResult.Invalid, new TimeAnswer(3, 5).Check("03:65"));
    }

    /// <summary>
    /// Checks that different valid combinations can be used to pay the same amount.
    /// </summary>
    [TestMethod]
    public void PaymentAcceptsDifferentValidCombinations()
    {
        var answer = new PaymentAnswer(30, [1, 2, 5, 10, 20]);
        Assert.AreEqual(AnswerResult.Correct, answer.Check("20;10"));
        Assert.AreEqual(AnswerResult.Correct, answer.Check("10;10;5;5"));
        Assert.AreEqual(AnswerResult.Incorrect, answer.Check("20;5"));
        Assert.AreEqual(AnswerResult.Invalid, answer.Check("30"));
    }

    /// <summary>
    /// Checks fraction answers for addition, subtraction, multiplication and division.
    /// </summary>
    [TestMethod]
    public void FractionCalculationsProduceCorrectResultsForAllFourOperations()
    {
        var exercise = Exercises.ForGroup(7).Single(item => item.Kind == ExerciseKind.FractionMath);
        var random = new Random(31);
        var operations = new HashSet<string>();
        for (var i = 0; i < 1000; i++)
        {
            var question = Exercises.Create(7, 3, exercise, random);
            var parts = question.Prompt.Split(' ');
            var first = parts[0].Split('/');
            var second = parts[2].Split('/');
            int a = int.Parse(first[0]), b = int.Parse(first[1]);
            int c = int.Parse(second[0]), d = int.Parse(second[1]);
            operations.Add(parts[1]);
            var (n, denominator) = parts[1] switch
            {
                "+" => (a * d + c * b, b * d),
                "−" => (a * d - c * b, b * d),
                "×" => (a * c, b * d),
                "÷" => (a * d, b * c),
                _ => throw new InvalidOperationException()
            };
            Assert.AreEqual(AnswerResult.Correct, question.Answer.Check($"{n}/{denominator}"), question.Prompt);
        }

        Assert.AreEqual(4, operations.Count);
    }

    /// <summary>
    /// Checks basic arithmetic and money answers against the values in their questions.
    /// </summary>
    [TestMethod]
    public void BasicArithmeticAndMoneyQuestionsMatchTheirShownValues()
    {
        var random = new Random(41);
        for (var group = 3; group <= 8; group++)
        for (var level = 1; level <= 3; level++)
        foreach (var exercise in Exercises.ForGroup(group).Where(e =>
                     e.Kind is ExerciseKind.Add or ExerciseKind.Subtract or ExerciseKind.AddTens or
                         ExerciseKind.SubtractFromTens or ExerciseKind.Tables or ExerciseKind.Multiply or
                         ExerciseKind.MultiplyTens or ExerciseKind.Divide or ExerciseKind.CoinValue or
                         ExerciseKind.CoinTotal))
        {
            for (var i = 0; i < 100; i++)
            {
                var question = Exercises.Create(group, level, exercise, random);
                var answer = (NumberAnswer)question.Answer;
                if (question.CoinChoices is not null)
                {
                    Assert.AreEqual(4, question.CoinChoices.Distinct().Count());
                    Assert.AreEqual(1, question.CoinChoices.Count(coin => coin / 100m == answer.Value));
                    continue;
                }

                if (question.Coins is not null)
                {
                    Assert.AreEqual(question.Coins.Sum() / 100m, answer.Value);
                    continue;
                }

                var match = Regex.Match(question.Prompt, @"^(\d+) ([+−×÷]) (\d+) = \?$");
                Assert.IsTrue(match.Success, question.Prompt);
                var a = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
                var b = int.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture);
                var expected = match.Groups[2].Value switch
                {
                    "+" => a + b,
                    "−" => a - b,
                    "×" => a * b,
                    "÷" => a / b,
                    _ => throw new InvalidOperationException()
                };
                if (match.Groups[2].Value == "÷")
                {
                    Assert.AreEqual(0, a % b);
                }

                Assert.AreEqual(expected, answer.Value);
            }
        }
    }

    /// <summary>
    /// Checks that coin recognition offers distinct choices in both languages for every group.
    /// </summary>
    [TestMethod]
    public void CoinRecognitionOffersDistinctImagesInBothLanguagesForEveryGroup()
    {
        for (var group = 3; group <= 8; group++)
        {
            var exercise = Exercises.ForGroup(group).Single(item => item.Kind == ExerciseKind.CoinValue);
            for (var seed = 0; seed < 100; seed++)
            {
                var nl = Exercises.Create(group, 1, exercise, new Random(seed));
                var en = Exercises.Create(group, 1, exercise, new Random(seed), english: true);
                Assert.IsNotNull(nl.CoinChoices);
                Assert.IsNotNull(en.CoinChoices);
                CollectionAssert.AreEqual(nl.CoinChoices.ToArray(), en.CoinChoices.ToArray());
                Assert.AreEqual(4, nl.CoinChoices.Distinct().Count());
                var answer = ((NumberAnswer)nl.Answer).Value;
                Assert.AreEqual(1, nl.CoinChoices.Count(coin => coin / 100m == answer));
                foreach (var coin in nl.CoinChoices)
                {
                    Assert.AreEqual(coin / 100m == answer ? AnswerResult.Correct : AnswerResult.Incorrect,
                        nl.Answer.Check((coin / 100m).ToString(CultureInfo.InvariantCulture)));
                }
            }
        }
    }

    /// <summary>
    /// Checks clock and division with remainder answers against the displayed values.
    /// </summary>
    [TestMethod]
    public void ClockAndRemainderQuestionsMatchTheirDisplayedValues()
    {
        var random = new Random(73);
        var catalog = Exercises.ForGroup(5);
        var clock = catalog.Single(item => item.Kind == ExerciseKind.Clock);
        var remainder = catalog.Single(item => item.Kind == ExerciseKind.Remainder);
        for (var i = 0; i < 500; i++)
        {
            var time = Exercises.Create(5, 2, clock, random);
            var timeAnswer = (TimeAnswer)time.Answer;
            Assert.AreEqual(time.ClockHour, timeAnswer.Hour);
            Assert.AreEqual(time.ClockMinute, timeAnswer.Minute);

            var division = Exercises.Create(5, 2, remainder, random);
            var match = Regex.Match(division.Prompt, @"^(\d+) ÷ (\d+) = \?$");
            Assert.IsTrue(match.Success);
            var dividend = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
            var divisor = int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);
            var answer = (RemainderAnswer)division.Answer;
            Assert.AreEqual(dividend / divisor, answer.Quotient);
            Assert.AreEqual(dividend % divisor, answer.Remainder);
        }

    }

    [TestMethod]
    public void AnalogueClockAcceptsBothTwelveAndTwentyFourHourTimes()
    {
        Assert.AreEqual(AnswerResult.Correct, new TimeAnswer(3, 30).Check("03:30"));
        Assert.AreEqual(AnswerResult.Correct, new TimeAnswer(3, 30).Check("15:30"));
        Assert.AreEqual(AnswerResult.Correct, new TimeAnswer(12, 0).Check("00:00"));
        Assert.AreEqual(AnswerResult.Correct, new TimeAnswer(12, 0).Check("12:00"));
        Assert.AreEqual(AnswerResult.Incorrect, new TimeAnswer(3, 30).Check("15:31"));
        Assert.AreEqual(AnswerResult.Invalid, new TimeAnswer(3, 30).Check("24:30"));
    }

    /// <summary>
    /// Checks that digital clock choices match the displayed time.
    /// </summary>
    [TestMethod]
    public void DigitalClockChoicesMatchTheDisplayedTwentyFourHourTime()
    {
        var random = new Random(12);
        var digitalClock = Exercises.ForGroup(5).Single(item => item.Kind == ExerciseKind.DigitalClock);
        for (var i = 0; i < 500; i++)
        {
            var question = Exercises.Create(5, 2, digitalClock, random);
            var match = Regex.Match(question.Prompt, @"bij (\d{2}):(\d{2})\?");
            Assert.IsTrue(match.Success);
            var hour = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
            var minute = int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);
            Assert.IsNotNull(question.ClockChoices);
            Assert.AreEqual(4, question.ClockChoices.Distinct().Count());
            ClockChoice correct = new((hour + 11) % 12 + 1, minute);
            Assert.AreEqual(1, question.ClockChoices.Count(choice => choice == correct));
            Assert.AreEqual(AnswerResult.Correct, question.Answer.Check(correct.Value));
            foreach (var other in question.ClockChoices.Where(choice => choice != correct))
            {
                Assert.AreEqual(AnswerResult.Incorrect, question.Answer.Check(other.Value));
            }
        }
    }

    /// <summary>
    /// Checks that written calculation operands match their questions and answers.
    /// </summary>
    [TestMethod]
    public void WrittenCalculationOperandsMatchTheQuestionsAndAnswers()
    {
        var random = new Random(248);
        foreach (var kind in new[] { ExerciseKind.WrittenMultiply, ExerciseKind.LongDivision })
        {
            var exercise = Exercises.ForGroup(5).Single(item => item.Kind == kind);
            for (var level = 1; level <= 3; level++)
            for (var i = 0; i < 300; i++)
            {
                var question = Exercises.Create(5, level, exercise, random);
                Assert.IsNotNull(question.Operands);
                var (left, right) = question.Operands;
                if (kind == ExerciseKind.WrittenMultiply)
                {
                    Assert.AreEqual(left * right, ((NumberAnswer)question.Answer).Value);
                    StringAssert.Contains(question.WorkLayout!, left.ToString());
                    StringAssert.Contains(question.WorkLayout!, right.ToString());
                }
                else
                {
                    var answer = (RemainderAnswer)question.Answer;
                    Assert.AreEqual(left / right, answer.Quotient);
                    Assert.AreEqual(left % right, answer.Remainder);
                    Assert.AreEqual($"{right} ⟌ {left}", question.WorkLayout);
                }
            }
        }
    }

    /// <summary>
    /// Checks that metric conversions use the correct ratios between units.
    /// </summary>
    [TestMethod]
    public void MetricConversionsUseCorrectUnitRatios()
    {
        var units = new Dictionary<string, decimal>
        {
            ["mm"] = 1,
            ["cm"] = 10,
            ["dm"] = 100,
            ["m"] = 1000,
            ["km"] = 1000000,
            ["mg"] = 1,
            ["g"] = 1000,
            ["kg"] = 1000000
        };
        var random = new Random(95);
        foreach (var exercise in Exercises.ForGroup(5).Where(e => e.Kind is ExerciseKind.Length or ExerciseKind.Weight))
        {
            for (var i = 0; i < 500; i++)
            {
                var question = Exercises.Create(5, 3, exercise, random);
                var match = Regex.Match(question.Prompt, @"^Hoeveel (\w+) is (\d+) (\w+)\?$");
                Assert.IsTrue(match.Success);
                string to = match.Groups[1].Value, from = match.Groups[3].Value;
                var amount = int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);
                Assert.AreEqual(amount * units[from] / units[to], ((NumberAnswer)question.Answer).Value);
            }
        }
    }

    /// <summary>
    /// Checks the results of decimal and written calculation questions.
    /// </summary>
    [TestMethod]
    public void DecimalAndWrittenQuestionsAreCalculatedCorrectly()
    {
        var random = new Random(91);
        var dutch = CultureInfo.GetCultureInfo("nl-NL");
        ExerciseKind[] kinds =
        [
            ExerciseKind.DecimalAdd, ExerciseKind.DecimalSubtract, ExerciseKind.DecimalMultiply,
            ExerciseKind.DecimalDivide, ExerciseKind.WrittenAdd, ExerciseKind.WrittenSubtract,
            ExerciseKind.WrittenMultiply
        ];
        foreach (var exercise in Exercises.ForGroup(6).Where(e => kinds.Contains(e.Kind)))
        {
            for (var i = 0; i < 250; i++)
            {
                var question = Exercises.Create(6, 3, exercise, random);
                decimal expected;
                if (question.WorkLayout is not null)
                {
                    var lines = question.WorkLayout.Split('\n');
                    var leftMatch = Regex.Match(lines[0], @"\d+(?:,\d+)?");
                    var rightMatch = Regex.Match(lines[1], @"\d+(?:,\d+)?");
                    Assert.IsTrue(leftMatch.Success && rightMatch.Success);
                    var left = decimal.Parse(leftMatch.Value, dutch);
                    var right = decimal.Parse(rightMatch.Value, dutch);
                    expected = lines[1].TrimStart()[0] switch
                    {
                        '+' => left + right,
                        '−' => left - right,
                        '×' => left * right,
                        _ => throw new InvalidOperationException()
                    };
                    if (exercise.Kind is ExerciseKind.DecimalAdd or ExerciseKind.DecimalSubtract)
                    {
                        Assert.AreEqual(lines[0].IndexOf(','), lines[1].IndexOf(','));
                    }
                }
                else
                {
                    var match = Regex.Match(question.Prompt, @"^(\d+(?:,\d+)?) ([×÷]) (\d+) = \?$");
                    Assert.IsTrue(match.Success);
                    var left = decimal.Parse(match.Groups[1].Value, dutch);
                    var right = int.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture);
                    expected = match.Groups[2].Value == "×" ? left * right : left / right;
                }

                Assert.AreEqual(expected, ((NumberAnswer)question.Answer).Value, question.Prompt);
            }
        }
    }

    /// <summary>
    /// Checks that calendar questions account for leap years.
    /// </summary>
    [TestMethod]
    public void CalendarMonthQuestionsAccountForLeapYears()
    {
        var random = new Random(136);
        var dutch = CultureInfo.GetCultureInfo("nl-NL");
        var calendar = Exercises.ForGroup(5).Single(item => item.Kind == ExerciseKind.Calendar);
        var observedYears = new HashSet<int>();
        for (var i = 0; i < 1000; i++)
        {
            var question = Exercises.Create(5, 1, calendar, random);
            var match = Regex.Match(question.Prompt, @"^Hoeveel dagen heeft (\w+) (202[45])\?$");
            if (!match.Success)
            {
                continue;
            }

            var month = Enumerable.Range(1, 12)
                .Single(m => dutch.DateTimeFormat.GetMonthName(m) == match.Groups[1].Value);
            var year = int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);
            observedYears.Add(year);
            Assert.AreEqual(DateTime.DaysInMonth(year, month), ((NumberAnswer)question.Answer).Value);
        }

        Assert.AreEqual(2, observedYears.Count);
    }

    /// <summary>
    /// Checks the available and correct choices for month and year length questions.
    /// </summary>
    [TestMethod]
    public void CalendarSelectionsMatchMonthAndYearLengths()
    {
        var observed = new HashSet<string>();
        var calendar = Exercises.ForGroup(5).Single(item => item.Kind == ExerciseKind.Calendar);
        for (var seed = 0; seed < 1000; seed++)
        {
            var nl = Exercises.Create(5, 1, calendar, new Random(seed));
            var en = Exercises.Create(5, 1, calendar, new Random(seed), english: true);
            if (nl.SelectionOptions is null)
            {
                continue;
            }

            Assert.IsNotNull(en.SelectionOptions);
            var rule = (SelectionAnswer)nl.Answer;
            var englishRule = (SelectionAnswer)en.Answer;
            CollectionAssert.AreEqual(rule.CorrectValues.ToArray(), englishRule.CorrectValues.ToArray());
            CollectionAssert.AreEqual(nl.SelectionOptions.Select(option => option.Value).ToArray(),
                en.SelectionOptions.Select(option => option.Value).ToArray());
            observed.Add(nl.Prompt);
            string[] expected = nl.Prompt switch
            {
                "Welke maanden hebben precies 30 dagen?" => ["4", "6", "9", "11"],
                "Welke maanden hebben precies 31 dagen?" => ["1", "3", "5", "7", "8", "10", "12"],
                "Hoeveel dagen kan een maand hebben?" => ["28", "29", "30", "31"],
                "Hoeveel dagen kan een jaar hebben?" => ["365", "366"],
                _ => throw new InvalidOperationException(nl.Prompt)
            };
            CollectionAssert.AreEquivalent(expected, rule.CorrectValues.ToArray());
            Assert.AreEqual(AnswerResult.Correct, rule.Check(string.Join(";", expected.Reverse())));
            Assert.AreEqual(AnswerResult.Incorrect, rule.Check(expected[0]));
            Assert.AreEqual(AnswerResult.Invalid, rule.Check(""));
            Assert.AreEqual(AnswerResult.Invalid, rule.Check("not-an-option"));
        }

        Assert.AreEqual(4, observed.Count);
    }

    /// <summary>
    /// Checks that place value answers contain the correct parts.
    /// </summary>
    [TestMethod]
    public void PlaceValueRequiresTheCorrectComponents()
    {
        var answer = new PlaceValueAnswer(425);
        Assert.AreEqual(AnswerResult.Correct, answer.Check("400 + 20 + 5"));
        Assert.AreEqual(AnswerResult.Correct, answer.Check("5 + 400 + 20 + 0"));
        Assert.AreEqual(AnswerResult.Incorrect, answer.Check("400 + 25"));
        Assert.AreEqual(AnswerResult.Incorrect, answer.Check("400 + 20 + 20"));
        Assert.AreEqual(AnswerResult.Invalid, answer.Check("400 +"));
    }

    /// <summary>
    /// Checks that exercise availability and level settings are validated.
    /// </summary>
    [TestMethod]
    public void ExerciseAvailabilityAndLevelsAreValidated()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Exercises.ForGroup(2));
        var fractions = Exercises.ForGroup(6).Single(item => item.Kind == ExerciseKind.FractionMath);
        Assert.ThrowsExactly<ArgumentException>(() => Exercises.Create(3, 1, fractions));
        var add = Exercises.ForGroup(3).Single(item => item.Kind == ExerciseKind.Add);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Exercises.Create(3, 0, add));
        var tables = Exercises.ForGroup(5).Single(item => item.Kind == ExerciseKind.Tables);
        var tableQuestion = Exercises.Create(5, 1, tables, table: 20, factor: 10);
        Assert.AreEqual("20 × 10 = ?", tableQuestion.Prompt);
        Assert.AreEqual(AnswerResult.Correct, tableQuestion.Answer.Check("200"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Exercises.Create(4, 1, tables, table: 20));
    }
}
