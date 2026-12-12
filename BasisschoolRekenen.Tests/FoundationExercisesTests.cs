using System.Text.RegularExpressions;
using BasisschoolRekenen_WinUI;

namespace BasisschoolRekenen.Tests;

[TestClass]
public sealed class FoundationExercisesTests
{
    private static readonly ExerciseKind[] Kinds =
    [
        ExerciseKind.NumberLine, ExerciseKind.CompareOrder, ExerciseKind.Shapes,
        ExerciseKind.Symmetry, ExerciseKind.PracticalMeasure
    ];

    [TestMethod]
    public void SeededQuestionsHaveMatchingAnswersAndUsableChoicesInBothLanguages()
    {
        foreach (var kind in Kinds)
        for (var group = 3; group <= 8; group++)
        for (var level = 1; level <= 3; level++)
        for (var seed = 0; seed < 30; seed++)
        {
            var nl = FoundationExercises.Create(kind, group, level, new Random(seed), false);
            var en = FoundationExercises.Create(kind, group, level, new Random(seed), true);
            Assert.AreEqual(nl.Answer.GetType(), en.Answer.GetType());
            Assert.AreEqual(nl.Answer.Example, en.Answer.Example);
            Assert.AreEqual(AnswerResult.Correct, en.Answer.Check(en.Answer.ExampleFor(true)));
            Assert.IsFalse(string.IsNullOrWhiteSpace(en.Instruction));
            Assert.IsFalse(string.IsNullOrWhiteSpace(en.Hint));
            Assert.IsFalse(Regex.IsMatch($"{en.Prompt} {en.Instruction} {en.Hint}",
                @"\b(?:hoeveel|schrijf|vul|denk|eerst|daarna|komma|breuk|noemer|teller|gelijknamig|wijzer|klok|munten|dagen|maanden|seconden|minuten|jaar|schrikkeljaar|antwoord|groepjes|tafel|getal|delen|deel|maal|kies|euro's|tienden|precies|afgerond)\b",
                RegexOptions.IgnoreCase), en.Prompt);
            if (en.Answer is SelectionAnswer selection)
            {
                var options = en.SelectionOptions!;
                Assert.AreEqual(options.Count, options.Select(option => option.Value).Distinct().Count());
                CollectionAssert.AreEqual(nl.SelectionOptions!.Select(x => x.Value).ToArray(),
                    options.Select(x => x.Value).ToArray());
                Assert.AreEqual(1, options.Count(option => selection.Check(option.Value) == AnswerResult.Correct));
                Assert.AreEqual(AnswerResult.Incorrect, selection.Check(string.Join(";", options.Select(x => x.Value))));
            }
        }
    }

    [TestMethod]
    public void NumberLinesUseFourEqualIntervalsAndMissingInteriorMark()
    {
        for (var group = 3; group <= 8; group++)
        for (var level = 1; level <= 3; level++)
        for (var seed = 0; seed < 100; seed++)
        {
            var q = FoundationExercises.Create(ExerciseKind.NumberLine, group, level, new Random(seed), true);
            var marks = q.Prompt["Equally spaced marks: ".Length..].Split(" → ");
            Assert.AreEqual(5, marks.Length);
            var start = int.Parse(marks[0]);
            var end = int.Parse(marks[4]);
            var missing = Array.IndexOf(marks, "?");
            Assert.IsTrue(missing >= 1 && missing <= 3);
            Assert.AreEqual(0, (end - start) % 4);
            Assert.AreEqual(start + missing * (end - start) / 4, ((NumberAnswer)q.Answer).Value);
        }
    }

    [TestMethod]
    public void ComparisonAndOrderingChoicesMatchDisplayedNumbers()
    {
        var sawComparison = false;
        var sawOrder = false;
        for (var group = 3; group <= 8; group++)
        for (var level = 1; level <= 3; level++)
        for (var seed = 0; seed < 100; seed++)
        {
            var q = FoundationExercises.Create(ExerciseKind.CompareOrder, group, level, new Random(seed), true);
            var options = q.SelectionOptions ?? throw new AssertFailedException(q.Prompt);
            var selected = options.Single(x => q.Answer.Check(x.Value) == AnswerResult.Correct);
            var match = Regex.Match(q.Prompt, @"^Which sign makes this true\? (\d+) \? (\d+)$");
            if (match.Success)
            {
                sawComparison = true;
                var left = int.Parse(match.Groups[1].Value);
                var right = int.Parse(match.Groups[2].Value);
                Assert.AreEqual(left < right ? "<" : left > right ? ">" : "=", selected.Label);
            }
            else
            {
                sawOrder = true;
                var ascending = q.Prompt.Contains("smallest to largest");
                var rows = options.Select(option =>
                    option.Label.Split(" → ").Select(int.Parse).ToArray()).ToArray();
                Assert.AreEqual(1, rows.Count(row => ascending
                    ? row[0] < row[1] && row[1] < row[2]
                    : row[0] > row[1] && row[1] > row[2]));
                var chosen = selected.Label.Split(" → ").Select(int.Parse).ToArray();
                Assert.IsTrue(ascending ? chosen[0] < chosen[1] && chosen[1] < chosen[2]
                    : chosen[0] > chosen[1] && chosen[1] > chosen[2]);
                CollectionAssert.AreEquivalent(rows[0], rows[1]);
                CollectionAssert.AreEquivalent(rows[0], rows[2]);
            }
        }

        Assert.IsTrue(sawComparison);
        Assert.IsTrue(sawOrder);
    }

    [TestMethod]
    public void ShapeDescriptionsIdentifyOnlyTheChosenShape()
    {
        var expected = new Dictionary<string, string>
        {
            ["three straight sides"] = "triangle",
            ["four equal straight sides and four right angles"] = "square",
            ["four right angles and two long and two short sides"] = "non-square rectangle",
            ["a round boundary with no straight sides"] = "circle",
            ["six square faces"] = "cube",
            ["four triangular faces"] = "triangular pyramid",
            ["two circular flat faces and one curved surface"] = "cylinder",
            ["one curved surface and no flat faces"] = "sphere"
        };
        var drawings = new Dictionary<string, ShapeDiagram>
        {
            ["triangle"] = ShapeDiagram.Triangle, ["square"] = ShapeDiagram.Square,
            ["non-square rectangle"] = ShapeDiagram.Rectangle, ["circle"] = ShapeDiagram.Circle,
            ["cube"] = ShapeDiagram.Cube, ["triangular pyramid"] = ShapeDiagram.Pyramid,
            ["cylinder"] = ShapeDiagram.Cylinder, ["sphere"] = ShapeDiagram.Sphere
        };
        var seen = new HashSet<string>();
        for (var group = 3; group <= 8; group++)
        for (var level = 1; level <= 3; level++)
        for (var seed = 0; seed < 100; seed++)
        {
            var q = FoundationExercises.Create(ExerciseKind.Shapes, group, level, new Random(seed), true);
            var description = q.Prompt["Which shape has ".Length..^1];
            var chosen = q.SelectionOptions!.Single(option => q.Answer.Check(option.Value) == AnswerResult.Correct);
            Assert.AreEqual(expected[description], chosen.Label);
            var options = q.SelectionOptions!;
            Assert.IsTrue(options.All(option => option.Shape.HasValue));
            Assert.AreEqual(options.Count, options.Select(option => option.Shape).Distinct().Count());
            foreach (var option in options) Assert.AreEqual(drawings[option.Label], option.Shape);
            seen.Add(description);
        }

        Assert.AreEqual(expected.Count, seen.Count);
    }

    [TestMethod]
    public void SymmetryChoicesHaveOneCorrectReflectionAndShareTheOriginalHalf()
    {
        var sawHorizontal = false;
        var sawVertical = false;
        for (var group = 3; group <= 8; group++)
        for (var level = 1; level <= 3; level++)
        for (var seed = 0; seed < 100; seed++)
        {
            var q = FoundationExercises.Create(ExerciseKind.Symmetry, group, level, new Random(seed), true);
            var nl = FoundationExercises.Create(ExerciseKind.Symmetry, group, level, new Random(seed), false);
            var diagrams = q.SelectionOptions!.Select(option => option.Mirror!).ToArray();
            Assert.AreEqual(3, diagrams.Length);
            var original = diagrams.Single((diagram) =>
                q.Answer.Check(q.SelectionOptions!.Single(option => option.Mirror == diagram).Value) == AnswerResult.Correct);
            Assert.AreEqual(3, diagrams.Select(diagram => string.Join("/", diagram.Rows)).Distinct().Count());
            foreach (var option in q.SelectionOptions!)
            {
                var diagram = option.Mirror!;
                Assert.AreEqual(original.HorizontalAxis, diagram.HorizontalAxis);
                var height = diagram.Rows.Count;
                var width = diagram.Rows[0].Length;
                Assert.IsTrue(diagram.Rows.All(row => row.Length == width && row.All(cell => cell is '0' or '1')));
                Assert.AreEqual(0, (diagram.HorizontalAxis ? height : width) % 2);
                var mirrored = true;
                for (var y = 0; y < height; y++)
                for (var x = 0; x < width; x++)
                {
                    var inSource = diagram.HorizontalAxis ? y < height / 2 : x < width / 2;
                    if (inSource) Assert.AreEqual(original.Rows[y][x], diagram.Rows[y][x]);
                    var opposite = diagram.HorizontalAxis ? diagram.Rows[height - 1 - y][x] : diagram.Rows[y][width - 1 - x];
                    mirrored &= diagram.Rows[y][x] == opposite;
                }
                Assert.AreEqual(mirrored, q.Answer.Check(option.Value) == AnswerResult.Correct);
                var translated = nl.SelectionOptions!.Single(item => item.Value == option.Value).Mirror!;
                Assert.AreEqual(diagram.HorizontalAxis, translated.HorizontalAxis);
                CollectionAssert.AreEqual(diagram.Rows.ToArray(), translated.Rows.ToArray());
                sawHorizontal |= diagram.HorizontalAxis;
                sawVertical |= !diagram.HorizontalAxis;
            }
        }
        Assert.IsTrue(sawHorizontal);
        Assert.IsTrue(sawVertical);
    }

    [TestMethod]
    public void RulerLengthIsDifferenceBetweenDisplayedMarks()
    {
        var sawNonZeroStart = false;
        var sawMillimetres = false;
        for (var group = 3; group <= 8; group++)
        for (var level = 1; level <= 3; level++)
        for (var seed = 0; seed < 100; seed++)
        {
            var q = FoundationExercises.Create(ExerciseKind.PracticalMeasure, group, level, new Random(seed), true);
            var match = Regex.Match(q.Prompt,
                @"^A pencil starts at the (\d+) (cm|mm) mark on a ruler and ends at the (\d+) \2 mark\.");
            Assert.IsTrue(match.Success, q.Prompt);
            var start = int.Parse(match.Groups[1].Value);
            var end = int.Parse(match.Groups[3].Value);
            Assert.AreEqual(end - start, ((NumberAnswer)q.Answer).Value);
            Assert.AreEqual(new RulerDiagram(start, end, match.Groups[2].Value), q.Ruler);
            sawNonZeroStart |= start != 0;
            sawMillimetres |= match.Groups[2].Value == "mm";
            if (group == 3 && level == 1) Assert.AreEqual(0, start);
        }

        Assert.IsTrue(sawNonZeroStart);
        Assert.IsTrue(sawMillimetres);
    }

    [TestMethod]
    public void InvalidInputsAreRejected()
    {
        var random = new Random(1);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            FoundationExercises.Create(ExerciseKind.NumberLine, 2, 1, random, false));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            FoundationExercises.Create(ExerciseKind.NumberLine, 9, 1, random, false));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            FoundationExercises.Create(ExerciseKind.NumberLine, 3, 0, random, false));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            FoundationExercises.Create(ExerciseKind.NumberLine, 3, 4, random, false));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            FoundationExercises.Create(ExerciseKind.Add, 3, 1, random, false));
        Assert.ThrowsExactly<ArgumentNullException>(() =>
            FoundationExercises.Create(ExerciseKind.NumberLine, 3, 1, null!, false));
    }
}
