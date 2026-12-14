using System.Globalization;
using System.Text.RegularExpressions;
using BasisschoolRekenen_WinUI;

namespace BasisschoolRekenen.Tests;

[TestClass]
public sealed class MeasurementExercisesTests
{
    private static readonly ExerciseKind[] Kinds =
    [
        ExerciseKind.Perimeter, ExerciseKind.Area, ExerciseKind.Volume,
        ExerciseKind.Temperature, ExerciseKind.MapsScale
    ];

    [TestMethod]
    public void GeneratedAnswersMatchTheInformationInEnglishPrompts()
    {
        for (var group = 5; group <= 8; group++)
        for (var level = 1; level <= 3; level++)
        foreach (var kind in Kinds)
        for (var seed = 0; seed < 80; seed++)
        {
            var question = MeasurementExercises.Create(kind, group, level, new Random(seed), true);
            if (question.Answer is SelectionAnswer selection)
            {
                Assert.AreEqual(ExerciseKind.MapsScale, kind);
                var expectedDirection = question.Prompt switch
                {
                    var text when text.EndsWith("park relative to the school?") => "north",
                    var text when text.EndsWith("shop relative to the school?") => "east",
                    var text when text.EndsWith("shop relative to the library?") => "south",
                    var text when text.EndsWith("park relative to the library?") => "west",
                    _ => throw new AssertFailedException(question.Prompt)
                };
                Assert.AreEqual(AnswerResult.Correct, selection.Check(expectedDirection), question.Prompt);
                Assert.AreEqual(4, question.SelectionOptions!.Count);
                continue;
            }
            var tableText = question.Table is null ? "" : string.Join(" ", question.Table.Rows.SelectMany(row => row));
            var numbers = Regex.Matches(question.Table is null ? question.Prompt : tableText, @"-?\d+(?:\.\d+)?")
                .Select(match => decimal.Parse(match.Value, CultureInfo.InvariantCulture)).ToArray();
            var expected = kind switch
            {
                ExerciseKind.Perimeter => 2 * (numbers[0] + numbers[1]),
                ExerciseKind.Area => numbers[0] * numbers[1],
                ExerciseKind.Volume when question.Prompt.Contains("jug") => numbers[0] * 1000,
                ExerciseKind.Volume when question.Prompt.Contains("bottle") => numbers[0] / 1000,
                ExerciseKind.Volume when question.Prompt.Contains("block") => numbers[0] * numbers[1] * numbers[2],
                ExerciseKind.Volume when question.Prompt.Contains("container") => numbers[0] * numbers[1] * numbers[2] / 1000,
                ExerciseKind.Temperature when question.Prompt.Contains("rises") => numbers[0] + numbers[1],
                ExerciseKind.Temperature when question.Prompt.Contains("falls") => numbers[0] - numbers[1],
                ExerciseKind.MapsScale when question.Table is not null && tableText.EndsWith("? m")
                    => numbers[1] * numbers[2],
                ExerciseKind.MapsScale when question.Table is not null
                    => numbers[2] / numbers[1],
                ExerciseKind.MapsScale when question.Prompt.Contains("represents") => numbers[1] * numbers[2],
                ExerciseKind.MapsScale when question.Prompt.Contains("sections") => (numbers[4] + numbers[5]) * numbers[1] / 100,
                ExerciseKind.MapsScale => numbers[4] * numbers[1] / 100,
                _ => throw new AssertFailedException(question.Prompt)
            };

            var answer = question.Answer as NumberAnswer;
            Assert.IsNotNull(answer, question.Prompt);
            Assert.AreEqual(expected, answer.Value, question.Prompt);
            Assert.AreEqual(AnswerResult.Correct, answer.Check(answer.ExampleFor(true)), question.Prompt);
            Assert.AreEqual(AnswerResult.Incorrect,
                answer.Check((expected + 1).ToString(CultureInfo.InvariantCulture)), question.Prompt);
            Assert.IsFalse(string.IsNullOrWhiteSpace(question.Instruction));
            Assert.IsFalse(string.IsNullOrWhiteSpace(question.Hint));
            if (kind == ExerciseKind.Perimeter)
            {
                Assert.IsTrue(question.Prompt.EndsWith("perimeter in cm?") ||
                              question.Prompt.EndsWith("perimeter in m?"), question.Prompt);
            }
            else if (kind == ExerciseKind.Area)
            {
                Assert.IsTrue(question.Prompt.EndsWith("area in cm²?") ||
                              question.Prompt.EndsWith("area in m²?"), question.Prompt);
            }
            else if (kind == ExerciseKind.Temperature && group == 5)
            {
                Assert.IsTrue(numbers[0] >= 0 && answer.Value >= 0, question.Prompt);
            }
        }
    }

    [TestMethod]
    public void MapDirectionsMatchTheLocationsShownInTheDiagram()
    {
        var seen = new HashSet<string>();
        for (var group = 5; group <= 8; group++)
        for (var level = 1; level <= 3; level++)
        for (var seed = 0; seed < 100; seed++)
        {
            var question = MeasurementExercises.Create(ExerciseKind.MapsScale, group, level, new Random(seed), true);
            if (question.Map is null) continue;
            var map = question.Map;
            Assert.AreEqual(4, map.Places.Count);
            Assert.AreEqual(4, map.Places.Select(place => (place.Row, place.Column)).Distinct().Count());
            Assert.AreEqual(4, map.Places.Select(place => place.Kind).Distinct().Count());
            Assert.IsTrue(map.Places.All(place => place.Row is 0 or 1 && place.Column is 0 or 1));
            var (destination, origin) = question.Prompt switch
            {
                "Where is the park relative to the school?" => (MapPlaceKind.Park, MapPlaceKind.School),
                "Where is the shop relative to the school?" => (MapPlaceKind.Shop, MapPlaceKind.School),
                "Where is the shop relative to the library?" => (MapPlaceKind.Shop, MapPlaceKind.Library),
                "Where is the park relative to the library?" => (MapPlaceKind.Park, MapPlaceKind.Library),
                _ => throw new AssertFailedException(question.Prompt)
            };
            var to = map.Places.Single(place => place.Kind == destination);
            var from = map.Places.Single(place => place.Kind == origin);
            var direction = (to.Row - from.Row, to.Column - from.Column) switch
            {
                (-1, 0) => "north", (1, 0) => "south", (0, 1) => "east", (0, -1) => "west",
                _ => throw new AssertFailedException("Places are not adjacent.")
            };
            Assert.AreEqual(AnswerResult.Correct, question.Answer.Check(direction), question.Prompt);
            var translated = MeasurementExercises.Create(ExerciseKind.MapsScale, group, level, new Random(seed), false);
            Assert.IsNotNull(translated.Map);
            CollectionAssert.AreEqual(map.Places.ToArray(), translated.Map.Places.ToArray());
            seen.Add(direction);
        }
        CollectionAssert.AreEquivalent(new[] { "north", "east", "south", "west" }, seen.ToArray());
    }

    [TestMethod]
    public void RectangleGridsMatchTheDimensionsAndUnitsInTheQuestion()
    {
        var sawFractionalDimensions = false;
        foreach (var kind in new[] { ExerciseKind.Area, ExerciseKind.Perimeter })
        for (var group = 5; group <= 8; group++)
        for (var level = 1; level <= 3; level++)
        for (var seed = 0; seed < 50; seed++)
        {
            var question = MeasurementExercises.Create(kind, group, level, new Random(seed), true);
            var match = Regex.Match(question.Prompt, @"^A rectangle is ([\d.]+) (cm|m) long and ([\d.]+) \2 wide\.");
            Assert.IsTrue(match.Success, question.Prompt);
            var grid = question.RectangleGrid;
            Assert.IsNotNull(grid);
            Assert.AreEqual(decimal.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture), grid.Length);
            Assert.AreEqual(decimal.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture), grid.Width);
            Assert.AreEqual(match.Groups[2].Value, grid.Unit);
            Assert.AreEqual(grid, MeasurementExercises.Create(kind, group, level, new Random(seed), false).RectangleGrid);
            sawFractionalDimensions |= grid.Length % 1 != 0 || grid.Width % 1 != 0;
        }
        Assert.IsTrue(sawFractionalDimensions);
    }

    [TestMethod]
    public void LanguagesUseTheSameMathAndLocalizeDecimalSeparators()
    {
        var sawDecimal = false;
        for (var group = 5; group <= 8; group++)
        for (var level = 1; level <= 3; level++)
        foreach (var kind in Kinds)
        for (var seed = 0; seed < 40; seed++)
        {
            var nl = MeasurementExercises.Create(kind, group, level, new Random(seed), false);
            var en = MeasurementExercises.Create(kind, group, level, new Random(seed), true);
            Assert.AreEqual(nl.Answer.Example, en.Answer.Example, en.Prompt);
            Assert.AreNotEqual(nl.Prompt, en.Prompt);
            Assert.AreNotEqual(nl.Instruction, en.Instruction);
            if (Regex.IsMatch(en.Prompt, @"\d+\.\d+"))
            {
                sawDecimal = true;
                var englishNumbers = Regex.Matches(en.Prompt, @"-?\d+(?:\.\d+)?")
                    .Select(match => match.Value.Replace('.', ',')).ToArray();
                var dutchNumbers = Regex.Matches(nl.Prompt, @"-?\d+(?:,\d+)?")
                    .Select(match => match.Value).ToArray();
                CollectionAssert.AreEqual(englishNumbers, dutchNumbers, en.Prompt);
            }
        }

        Assert.IsTrue(sawDecimal);
    }

    [TestMethod]
    public void LaterQuestionsIncludeNegativeTemperaturesAndDifferentVolumeAndRouteTasks()
    {
        var sawNegativeStart = false;
        var sawCrossingZero = false;
        var sawBlock = false;
        var sawContainer = false;
        var sawRouteSections = false;
        for (var seed = 0; seed < 200; seed++)
        {
            var temperature = MeasurementExercises.Create(ExerciseKind.Temperature, 8, 3, new Random(seed), true);
            var numbers = Regex.Matches(temperature.Prompt, @"-?\d+")
                .Select(match => int.Parse(match.Value, CultureInfo.InvariantCulture)).ToArray();
            var result = ((NumberAnswer)temperature.Answer).Value;
            sawNegativeStart |= numbers[0] < 0;
            sawCrossingZero |= numbers[0] > 0 && result < 0 || numbers[0] < 0 && result > 0;

            var volume = MeasurementExercises.Create(ExerciseKind.Volume, 8, 3, new Random(seed), true);
            sawBlock |= volume.Prompt.Contains("block") && volume.Prompt.Contains("cm³");
            sawContainer |= volume.Prompt.Contains("container") && volume.Prompt.Contains("1000 cm³ is 1 L");
            var route = MeasurementExercises.Create(ExerciseKind.MapsScale, 8, 3, new Random(seed), true);
            sawRouteSections |= route.Prompt.Contains("sections") && route.Prompt.Contains("scale 1:");
        }

        Assert.IsTrue(sawNegativeStart);
        Assert.IsTrue(sawCrossingZero);
        Assert.IsTrue(sawBlock);
        Assert.IsTrue(sawContainer);
        Assert.IsTrue(sawRouteSections);
    }

    [TestMethod]
    public void ScaleTablesAskForBothMapAndActualDistances()
    {
        foreach (var group in new[] { 5, 8 })
        {
            var sawMissingMapDistance = false;
            var sawMissingActualDistance = false;
            for (var seed = 0; seed < 200; seed++)
            {
                var nl = MeasurementExercises.Create(ExerciseKind.MapsScale, group, 3, new Random(seed), false);
                var en = MeasurementExercises.Create(ExerciseKind.MapsScale, group, 3, new Random(seed), true);
                if (en.Table is null)
                {
                    continue;
                }

                StringAssert.Contains(nl.Prompt, "schaaltabel");
                Assert.IsNotNull(nl.Table);
                Assert.AreEqual("Kaartafstand", nl.Table.Rows[0][0]);
                Assert.AreEqual("Map distance", en.Table.Rows[0][0]);
                Assert.AreEqual("1 cm", en.Table.Rows[0][1]);
                Assert.AreEqual("Actual distance", en.Table.Rows[1][0]);
                var cells = en.Table.Rows.SelectMany(row => row).ToArray();
                Assert.AreEqual(1, cells.Count(cell => cell.StartsWith('?')));
                Assert.IsFalse(en.Prompt.Contains('—') || nl.Prompt.Contains('—'));
                sawMissingMapDistance |= en.Table.Rows[0][2] == "? cm";
                sawMissingActualDistance |= en.Table.Rows[1][2] == "? m";
            }

            Assert.IsTrue(sawMissingMapDistance);
            Assert.IsTrue(sawMissingActualDistance);
        }
    }

    [TestMethod]
    public void InvalidDifficultyAndUnknownKindsAreRejected()
    {
        foreach (var kind in Kinds)
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                MeasurementExercises.Create(kind, 4, 1, new Random(12), false));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                MeasurementExercises.Create(kind, 8, 4, new Random(12), false));
        }

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => MeasurementExercises.Create(ExerciseKind.Add, 5, 1, new Random(1), false));
    }
}
