using System.Globalization;

namespace BasisschoolRekenen_WinUI;

internal static class MeasurementExercises
{
    public static ExerciseQuestion Create(ExerciseKind kind, int group, int level, Random random, bool english)
    {
        ArgumentNullException.ThrowIfNull(random);
        ArgumentOutOfRangeException.ThrowIfLessThan(group, 5);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(group, 8);
        ArgumentOutOfRangeException.ThrowIfLessThan(level, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(level, 3);
        var tier = Math.Min(group - 5 + level, 6);
        string L(string nl, string en) => english ? en : nl;
        string F(decimal value) => value.ToString("0.##", CultureInfo.GetCultureInfo(english ? "en-US" : "nl-NL"));
        ExerciseQuestion Number(string prompt, string hint, decimal answer, RectangleGridDiagram? rectangleGrid = null) =>
            new(prompt, rectangleGrid is null
                    ? L("Vul alleen het getal in.", "Enter the number only.")
                    : L($"Elk heel hokje is 1 {rectangleGrid.Unit} bij 1 {rectangleGrid.Unit}. Vul alleen het getal in.",
                        $"Each whole square is 1 {rectangleGrid.Unit} by 1 {rectangleGrid.Unit}. Enter the number only."),
                hint, new NumberAnswer(answer), RectangleGrid: rectangleGrid);

        switch (kind)
        {
            case ExerciseKind.Perimeter:
            case ExerciseKind.Area:
            {
                var width = (decimal)random.Next(2, 8 + tier);
                var length = width + random.Next(1, 5 + tier);
                if (tier >= 4)
                {
                    width += random.Next(1, 10) / 10m;
                    length += random.Next(1, 10) / 10m;
                }

                var unit = tier >= 3 && random.Next(2) == 0 ? "m" : "cm";
                var rectangle = new RectangleGridDiagram(length, width, unit);
                if (kind == ExerciseKind.Perimeter)
                {
                    return Number(
                        L($"Een rechthoek is {F(length)} {unit} lang en {F(width)} {unit} breed. Wat is de omtrek in {unit}?",
                          $"A rectangle is {F(length)} {unit} long and {F(width)} {unit} wide. What is its perimeter in {unit}?"),
                        L("Tel alle vier de zijden op: twee keer de lengte en twee keer de breedte.",
                          "Add all four sides: twice the length and twice the width."),
                        2 * (length + width), rectangle);
                }

                return Number(
                    L($"Een rechthoek is {F(length)} {unit} lang en {F(width)} {unit} breed. Wat is de oppervlakte in {unit}²?",
                      $"A rectangle is {F(length)} {unit} long and {F(width)} {unit} wide. What is its area in {unit}²?"),
                    L("Vermenigvuldig de lengte met de breedte.", "Multiply the length by the width."),
                    length * width, rectangle);
            }
            case ExerciseKind.Volume:
            {
                if (tier == 1)
                {
                    var liters = random.Next(1, 10);
                    return Number(
                        L($"Een kan heeft een inhoud van {liters} L. Hoeveel mL is dat?",
                          $"A jug has a capacity of {liters} L. How many mL is that?"),
                        L("1 L is 1000 mL.", "1 L is 1000 mL."), liters * 1000);
                }

                if (tier == 2)
                {
                    var milliliters = random.Next(1, 30) * 100;
                    return Number(
                        L($"Een fles heeft een inhoud van {milliliters} mL. Hoeveel L is dat?",
                          $"A bottle has a capacity of {milliliters} mL. How many L is that?"),
                        L("Deel het aantal mL door 1000.", "Divide the number of mL by 1000."),
                        milliliters / 1000m);
                }

                if (tier == 3)
                {
                    var liters = random.Next(11, 80) / 10m;
                    return Number(
                        L($"Een kan heeft een inhoud van {F(liters)} L. Hoeveel mL is dat?",
                          $"A jug has a capacity of {F(liters)} L. How many mL is that?"),
                        L("1 L is 1000 mL.", "1 L is 1000 mL."), liters * 1000);
                }

                var length = random.Next(3, 10 + tier);
                var width = random.Next(2, 8 + tier);
                var height = random.Next(2, 7 + tier);
                var cubicCentimeters = length * width * height;
                if (tier == 4 || (tier == 6 && random.Next(2) == 0))
                {
                    return Number(
                        L($"Een rechthoekig blok is {length} cm lang, {width} cm breed en {height} cm hoog. Wat is het volume in cm³?",
                          $"A rectangular block is {length} cm long, {width} cm wide and {height} cm high. What is its volume in cm³?"),
                        L("Vermenigvuldig lengte, breedte en hoogte.", "Multiply length, width and height."),
                        cubicCentimeters);
                }

                return Number(
                    L($"Een rechthoekige bak heeft binnenmaten van {length} cm lang, {width} cm breed en {height} cm hoog. Hoeveel L past er maximaal in? 1000 cm³ is 1 L.",
                      $"A rectangular container has inside dimensions of {length} cm long, {width} cm wide and {height} cm high. What is its capacity in L? 1000 cm³ is 1 L."),
                    L("Bereken eerst de inhoud in cm³ en deel door 1000.",
                      "First calculate the volume in cm³, then divide by 1000."),
                    cubicCentimeters / 1000m);
            }
            case ExerciseKind.Temperature:
            {
                var start = tier < 4 ? random.Next(10, 25) : random.Next(-10, 16);
                var change = random.Next(1, tier < 4 ? 9 : 13);
                var rises = random.Next(2) == 0;
                return Number(
                    rises
                        ? L($"De temperatuur is {start} °C. Hij stijgt met {change} °C. Wat is de nieuwe temperatuur in °C?",
                            $"The temperature is {start} °C. It rises by {change} °C. What is the new temperature in °C?")
                        : L($"De temperatuur is {start} °C. Hij daalt met {change} °C. Wat is de nieuwe temperatuur in °C?",
                            $"The temperature is {start} °C. It falls by {change} °C. What is the new temperature in °C?"),
                    L("Tel bij een stijging op en trek bij een daling af.",
                      "Add for a rise and subtract for a fall."),
                    rises ? start + change : start - change);
            }
            case ExerciseKind.MapsScale:
            {
                var type = random.Next(3);
                if (type == 0)
                {
                    var map = new MapDiagram(new MapPlace[]
                    {
                        new(MapPlaceKind.Park, 0, 0), new(MapPlaceKind.Library, 0, 1),
                        new(MapPlaceKind.School, 1, 0), new(MapPlaceKind.Shop, 1, 1)
                    });
                    var positions = new[]
                    {
                        (Nl: "Waar ligt het park ten opzichte van de school?", En: "Where is the park relative to the school?", Answer: "north"),
                        (Nl: "Waar ligt de winkel ten opzichte van de school?", En: "Where is the shop relative to the school?", Answer: "east"),
                        (Nl: "Waar ligt de winkel ten opzichte van de bibliotheek?", En: "Where is the shop relative to the library?", Answer: "south"),
                        (Nl: "Waar ligt het park ten opzichte van de bibliotheek?", En: "Where is the park relative to the library?", Answer: "west")
                    };
                    var position = positions[random.Next(positions.Length)];
                    SelectionOption[] options =
                    [
                        new("north", L("Noord", "North")),
                        new("east", L("Oost", "East")),
                        new("south", L("Zuid", "South")),
                        new("west", L("West", "West"))
                    ];
                    return new ExerciseQuestion(
                        L(position.Nl, position.En),
                        L("Bekijk de plattegrond en kies één windrichting.", "Look at the map and choose one compass direction."),
                        L("Zoek beide plekken op de plattegrond en kijk welke kant je op gaat.",
                          "Find both places on the map and see which direction you travel."),
                        new SelectionAnswer(new[] { position.Answer }, options.Select(option => option.Value).ToArray()),
                        SelectionOptions: options, Map: map);
                }

                if (type == 1)
                {
                    var metersPerCentimeter = random.Next(1, 6) * (tier <= 2 ? 10 : 25);
                    var mapDistance = tier >= 4 ? random.Next(4, 20 + tier) / 2m : random.Next(2, 8 + tier);
                    var scalePrompt = L("Bekijk de schaaltabel. Welk getal hoort op de plaats van het vraagteken?",
                        "Look at the scale table. What number belongs in the missing cell?");
                    QuestionTable ScaleTable(string map, string actual) => new(
                    [
                        [L("Kaartafstand", "Map distance"), "1 cm", map],
                        [L("Werkelijke afstand", "Actual distance"), $"{metersPerCentimeter} m", actual]
                    ]);
                    if (random.Next(2) == 0)
                    {
                        return Number(scalePrompt,
                            L("Vermenigvuldig de kaartafstand met het aantal meters per centimeter.",
                              "Multiply the map distance by the number of metres per centimetre."),
                            mapDistance * metersPerCentimeter) with
                        {
                            Table = ScaleTable($"{F(mapDistance)} cm", "? m")
                        };
                    }

                    return Number(scalePrompt,
                        L("Deel de werkelijke afstand door het aantal meters per centimeter.",
                          "Divide the actual distance by the number of metres per centimetre."),
                        mapDistance) with
                    {
                        Table = ScaleTable("? cm", $"{F(mapDistance * metersPerCentimeter)} m")
                    };
                }

                if (tier <= 2)
                {
                    var metersPerCentimeter = random.Next(1, 6) * (tier == 1 ? 10 : 25);
                    var distance = random.Next(2, 8 + tier);
                    return Number(
                        L($"Op een kaart stelt 1 cm in werkelijkheid {metersPerCentimeter} m voor. Een route is {distance} cm op de kaart. Hoeveel m is de route in werkelijkheid?",
                          $"On a map, 1 cm represents {metersPerCentimeter} m in reality. A route is {distance} cm on the map. How many m long is the actual route?"),
                        L("Vermenigvuldig de kaartafstand met het aantal meters per centimeter.",
                          "Multiply the map distance by the number of metres per centimetre."),
                        metersPerCentimeter * distance);
                }

                var scale = random.Next(1, 6) * (tier == 3 ? 100 : 1000);
                var first = random.Next(1, 8 + tier);
                if (tier == 3)
                {
                    return Number(
                        L($"Een kaart heeft schaal 1:{scale}: 1 cm op de kaart is {scale} cm in werkelijkheid. Een route is {first} cm op de kaart. Hoeveel m is de route in werkelijkheid?",
                          $"A map has scale 1:{scale}: 1 cm on the map is {scale} cm in reality. A route is {first} cm on the map. How many m long is the actual route?"),
                        L("Bereken eerst de afstand in cm. Deel daarna door 100 voor meters.",
                          "First calculate the distance in cm. Then divide by 100 for metres."),
                        first * scale / 100m);
                }

                var second = random.Next(1, 8 + tier);
                return Number(
                    L($"Een kaart heeft schaal 1:{scale}: 1 cm op de kaart is {scale} cm in werkelijkheid. Een route bestaat uit stukken van {first} cm en {second} cm op de kaart. Hoeveel m is de hele route in werkelijkheid?",
                      $"A map has scale 1:{scale}: 1 cm on the map is {scale} cm in reality. A route consists of sections of {first} cm and {second} cm on the map. How many m long is the whole actual route?"),
                    L("Tel de kaartafstanden op, vermenigvuldig met de schaal en deel door 100 voor meters.",
                      "Add the map distances, multiply by the scale and divide by 100 for metres."),
                    (first + second) * scale / 100m);
            }
            default:
                throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unsupported measurement exercise.");
        }
    }
}
