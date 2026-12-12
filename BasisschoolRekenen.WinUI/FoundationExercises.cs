namespace BasisschoolRekenen_WinUI;

internal static class FoundationExercises
{
    public static ExerciseQuestion Create(ExerciseKind kind, int group, int level, Random random, bool english)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(group, 3);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(group, 8);
        ArgumentOutOfRangeException.ThrowIfLessThan(level, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(level, 3);
        ArgumentNullException.ThrowIfNull(random);

        return kind switch
        {
            ExerciseKind.NumberLine => NumberLine(group, level, random, english),
            ExerciseKind.CompareOrder => CompareOrder(group, level, random, english),
            ExerciseKind.Shapes => Shapes(group, level, random, english),
            ExerciseKind.Symmetry => Symmetry(group, level, random, english),
            ExerciseKind.PracticalMeasure => PracticalMeasure(group, level, random, english),
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
    }

    private static int Maximum(int group, int level)
    {
        int[] maxima = [20, 100, 1000, 10000, 100000, 1000000];
        var maximum = maxima[group - 3];
        return level switch { 1 => maximum / 2, 2 => maximum * 3 / 4, _ => maximum };
    }

    private static ExerciseQuestion NumberLine(int group, int level, Random random, bool english)
    {
        int[] steps = group switch
        {
            3 => [1, 1, 2],
            4 => [1, 2, 5],
            5 => [5, 10, 20],
            6 => [50, 100, 200],
            7 => [500, 1000, 2000],
            _ => [5000, 10000, 20000]
        };
        var step = steps[level - 1];
        var start = random.Next(Maximum(group, level) - 4 * step + 1);
        var missing = random.Next(1, 4);
        string[] marks = [start.ToString(), "•", "•", "•", (start + 4 * step).ToString()];
        marks[missing] = "?";
        var line = string.Join(" → ", marks);
        return new ExerciseQuestion(
            english ? $"Equally spaced marks: {line}" : $"Streepjes met gelijke tussenruimte: {line}",
            english ? "Enter the number at the question mark." : "Vul het getal bij het vraagteken in.",
            english ? "There are four equal jumps between the first and last marks."
                : "Tussen het eerste en laatste streepje zijn vier even grote sprongen.",
            new NumberAnswer(start + missing * step));
    }

    private static ExerciseQuestion CompareOrder(int group, int level, Random random, bool english)
    {
        var maximum = Maximum(group, level);
        if (random.Next(2) == 0)
        {
            var left = random.Next(maximum + 1);
            var relation = random.Next(3);
            // Construct a strict inequality without ever leaving the chosen range.
            if (relation == 0 && left == maximum) left--;
            if (relation == 2 && left == 0) left++;
            var right = relation switch
            {
                0 => random.Next(left + 1, maximum + 1),
                1 => left,
                _ => random.Next(left)
            };
            SelectionOption[] options = [new("<", "<"), new("=", "="), new(">", ">")];
            var correct = relation switch { 0 => "<", 1 => "=", _ => ">" };
            return Choice(
                english ? $"Which sign makes this true? {left} ? {right}"
                    : $"Welk teken maakt dit waar? {left} ? {right}",
                english ? "Compare the numbers, then choose one sign."
                    : "Vergelijk de getallen en kies één teken.",
                english ? "The open side of < or > faces the larger number."
                    : "De open kant van < of > wijst naar het grootste getal.",
                options, correct);
        }

        var numbers = new HashSet<int>();
        while (numbers.Count < 3) numbers.Add(random.Next(maximum + 1));
        var sorted = numbers.Order().ToArray();
        var ascending = random.Next(2) == 0;
        var correctOrder = ascending ? sorted : sorted.Reverse().ToArray();
        var orders = new[]
        {
            correctOrder,
            new[] { correctOrder[1], correctOrder[0], correctOrder[2] },
            new[] { correctOrder[0], correctOrder[2], correctOrder[1] }
        };
        var choices = orders.Select((order, index) =>
            new SelectionOption(index.ToString(), string.Join(" → ", order))).ToArray();
        Shuffle(choices, random);
        var direction = english
            ? ascending ? "smallest to largest" : "largest to smallest"
            : ascending ? "klein naar groot" : "groot naar klein";
        return Choice(
            english ? $"Which row goes from {direction}?" : $"Welke rij gaat van {direction}?",
            english ? "Choose one row." : "Kies één rij.",
            english ? "Compare the numbers from left to right."
                : "Vergelijk de getallen van links naar rechts.",
            choices, "0");
    }

    private static ExerciseQuestion Shapes(int group, int level, Random random, bool english)
    {
        var solid = group >= 5 && level > 1 && (level == 3 || random.Next(2) == 0);
        var labels = solid
            ? english ? new[] { "cube", "triangular pyramid", "cylinder", "sphere" }
                : new[] { "kubus", "driehoekige piramide", "cilinder", "bol" }
            : english ? new[] { "triangle", "square", "non-square rectangle", "circle" }
                : new[] { "driehoek", "vierkant", "rechthoek die geen vierkant is", "cirkel" };
        ShapeDiagram[] diagrams = solid
            ? [ShapeDiagram.Cube, ShapeDiagram.Pyramid, ShapeDiagram.Cylinder, ShapeDiagram.Sphere]
            : [ShapeDiagram.Triangle, ShapeDiagram.Square, ShapeDiagram.Rectangle, ShapeDiagram.Circle];
        var descriptions = solid
            ? english
                ? new[] { "six square faces", "four triangular faces", "two circular flat faces and one curved surface", "one curved surface and no flat faces" }
                : new[] { "zes vierkante vlakken", "vier driehoekige vlakken", "twee ronde platte vlakken en één gebogen oppervlak", "één gebogen oppervlak en geen platte vlakken" }
            : english
                ? new[] { "three straight sides", "four equal straight sides and four right angles", "four right angles and two long and two short sides", "a round boundary with no straight sides" }
                : new[] { "drie rechte zijden", "vier even lange rechte zijden en vier rechte hoeken", "vier rechte hoeken en twee lange en twee korte zijden", "een ronde rand zonder rechte zijden" };
        var indices = group <= 4 && level == 1 ? new[] { 0, 1, 3 } : new[] { 0, 1, 2, 3 };
        var answer = indices[random.Next(indices.Length)];
        var options = indices.Select(index => new SelectionOption(index.ToString(), labels[index], diagrams[index])).ToArray();
        Shuffle(options, random);
        return Choice(
            english ? $"Which shape has {descriptions[answer]}?" : $"Welke vorm heeft {descriptions[answer]}?",
            english ? "Choose one shape." : "Kies één vorm.",
            english ? "Look at the sides, angles or surfaces named in the description."
                : "Let op de zijden, hoeken of vlakken in de beschrijving.",
            options, answer.ToString());
    }

    private static ExerciseQuestion Symmetry(int group, int level, Random random, bool english)
    {
        var half = group <= 4 ? 2 : group <= 6 ? 3 : 4;
        var cross = (group <= 4 ? 3 : group <= 6 ? 4 : 5) + level - 1;
        var horizontal = group >= 5 && level >= 2 && random.Next(2) == 0;
        var source = new bool[cross, half];
        for (var i = 0; i < cross; i++)
        for (var j = 0; j < half; j++)
            source[i, j] = random.Next(2) == 0;

        MirrorDiagram Diagram(int wrongIndex)
        {
            var height = horizontal ? half * 2 : cross;
            var width = horizontal ? cross : half * 2;
            var rows = new string[height];
            for (var y = 0; y < height; y++)
            {
                var cells = new char[width];
                for (var x = 0; x < width; x++)
                {
                    var along = horizontal ? x : y;
                    var distance = horizontal ? y : x;
                    var reflected = distance >= half;
                    var sourceIndex = reflected ? 2 * half - 1 - distance : distance;
                    var filled = source[along, sourceIndex];
                    if (reflected && along * half + sourceIndex == wrongIndex) filled = !filled;
                    cells[x] = filled ? '1' : '0';
                }
                rows[y] = new string(cells);
            }

            return new MirrorDiagram(rows, horizontal);
        }

        var firstWrong = random.Next(cross * half);
        var secondWrong = (firstWrong + random.Next(1, cross * half)) % (cross * half);
        var options = new[]
        {
            new SelectionOption("0", "", Mirror: Diagram(-1)),
            new SelectionOption("1", "", Mirror: Diagram(firstWrong)),
            new SelectionOption("2", "", Mirror: Diagram(secondWrong))
        };
        Shuffle(options, random);
        for (var i = 0; i < options.Length; i++)
            options[i] = options[i] with { Label = english ? $"Pattern {i + 1}" : $"Patroon {i + 1}" };
        return Choice(
            english
                ? "Which pattern is correctly reflected across the red mirror line?"
                : "Welk patroon is goed gespiegeld over de rode spiegelas?",
            english ? "Choose one pattern. Compare the coloured squares on both sides."
                : "Kies één patroon. Vergelijk de gekleurde vakjes aan beide kanten.",
            english ? "Each square must match the square equally far from the mirror line on the other side."
                : "Elk vakje moet gelijk zijn aan het vakje even ver van de spiegelas aan de andere kant.",
            options, "0");
    }

    private static ExerciseQuestion PracticalMeasure(int group, int level, Random random, bool english)
    {
        var unit = group >= 5 && level >= 2 ? "mm" : "cm";
        var maxLength = unit == "mm" ? 20 + 5 * level : group <= 4 ? 10 + 5 * level : 30;
        var length = random.Next(1, maxLength + 1);
        var start = group == 3 && level == 1 ? 0 : random.Next(0, 11);
        var end = start + length;
        return new ExerciseQuestion(
            english
                ? $"A pencil starts at the {start} {unit} mark on a ruler and ends at the {end} {unit} mark. How long is it in {unit}?"
                : $"Een potlood begint bij het streepje {start} {unit} op een liniaal en eindigt bij {end} {unit}. Hoe lang is het in {unit}?",
            english ? $"Enter the length in {unit}. The drawing is not actual size."
                : $"Vul de lengte in {unit} in. De tekening is niet op ware grootte.",
            english ? "Measure the distance between the two marks, not the number at the end."
                : "Meet de afstand tussen de twee streepjes, niet het getal aan het einde.",
            new NumberAnswer(length), Ruler: new RulerDiagram(start, end, unit));
    }

    private static ExerciseQuestion Choice(string prompt, string instruction, string hint,
        SelectionOption[] options, string correct)
    {
        return new ExerciseQuestion(prompt, instruction, hint,
            new SelectionAnswer(new[] { correct }, options.Select(option => option.Value).ToArray()),
            SelectionOptions: options);
    }

    private static void Shuffle<T>(T[] items, Random random)
    {
        for (var i = items.Length - 1; i > 0; i--)
        {
            var j = random.Next(i + 1);
            (items[i], items[j]) = (items[j], items[i]);
        }
    }
}
