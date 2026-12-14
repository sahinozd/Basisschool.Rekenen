using System.Globalization;

namespace BasisschoolRekenen_WinUI;

internal static class AppliedExercises
{
    internal static readonly string[] Names =
    [
        "Sam", "Noor", "Daan", "Fatima", "Mila", "Yusuf", "Lotte", "Mohammed", "Emma", "Liam",
        "Sara", "Bram", "Aylin", "Jesse", "Zoë", "Milan", "Nadia", "Ravi", "Femke", "Kofi",
        "Julia", "Omar", "Lieke", "Thijs", "Ines", "Mehmet", "Saar", "Finn", "Amira", "Luuk"
    ];

    // Containers that hold a number of the same things, for ratio tables and claims.
    private sealed record Container(
        bool NlDeWord, string NlOne, string NlMany, string NlThings,
        string EnOne, string EnMany, string EnThings);

    private static readonly Container[] Containers =
    [
        new(false, "pak", "pakken", "potloden", "pack", "packs", "pencils"),
        new(true, "doos", "dozen", "eieren", "box", "boxes", "eggs"),
        new(false, "zakje", "zakjes", "knikkers", "bag", "bags", "marbles"),
        new(false, "krat", "kratten", "flessen", "crate", "crates", "bottles"),
        new(false, "pak", "pakken", "koeken", "packet", "packets", "biscuits"),
        new(true, "zak", "zakken", "appels", "sack", "sacks", "apples"),
        new(false, "bakje", "bakjes", "aardbeien", "punnet", "punnets", "strawberries"),
        new(true, "doos", "dozen", "krijtjes", "box", "boxes", "pieces of chalk"),
        new(true, "mand", "manden", "broodjes", "basket", "baskets", "bread rolls"),
        new(false, "netje", "netjes", "mandarijnen", "net", "nets", "tangerines"),
        new(true, "trommel", "trommels", "kleurpotloden", "tin", "tins", "colouring pencils"),
        new(true, "kist", "kisten", "sinaasappels", "case", "cases", "oranges")
    ];

    private sealed record Item(string NlOne, string NlMany, string EnOne, string EnMany);

    private sealed record ShoppingTheme(string NlOccasion, string EnOccasion, Item[] Items);

    private static readonly ShoppingTheme[] ShoppingThemes =
    [
        new("voor het klassenfeest", "for the class party",
        [
            new("pak ballonnen", "pakken ballonnen", "packet of balloons", "packets of balloons"),
            new("slinger", "slingers", "garland", "garlands"),
            new("fles limonade", "flessen limonade", "bottle of squash", "bottles of squash")
        ]),
        new("voor de sportdag", "for sports day",
        [
            new("springtouw", "springtouwen", "skipping rope", "skipping ropes"),
            new("frisbee", "frisbees", "frisbee", "frisbees"),
            new("pionnenset", "pionnensets", "set of cones", "sets of cones")
        ]),
        new("voor het schoolkamp", "for school camp",
        [
            new("zaklamp", "zaklampen", "torch", "torches"),
            new("waterfles", "waterflessen", "water bottle", "water bottles"),
            new("spel kaarten", "spellen kaarten", "deck of cards", "decks of cards")
        ]),
        new("voor de schooltuin", "for the school garden",
        [
            new("plantje", "plantjes", "small plant", "small plants"),
            new("zakje zaad", "zakjes zaad", "packet of seeds", "packets of seeds"),
            new("gieter", "gieters", "watering can", "watering cans")
        ]),
        new("voor de klassenbibliotheek", "for the class library",
        [
            new("stripboek", "stripboeken", "comic", "comics"),
            new("puzzelboek", "puzzelboeken", "puzzle book", "puzzle books"),
            new("boekensteun", "boekensteunen", "bookend", "bookends")
        ]),
        new("voor een knutselmiddag", "for a craft afternoon",
        [
            new("doos stiften", "dozen stiften", "box of felt-tip pens", "boxes of felt-tip pens"),
            new("tube lijm", "tubes lijm", "tube of glue", "tubes of glue"),
            new("rol plakband", "rollen plakband", "roll of sticky tape", "rolls of sticky tape")
        ]),
        new("voor het nieuwe schooljaar", "for the new school year",
        [
            new("schrift", "schriften", "notebook", "notebooks"),
            new("etui", "etuis", "pencil case", "pencil cases"),
            new("agenda", "agenda's", "school planner", "school planners")
        ]),
        new("voor de kerstmarkt", "for the Christmas market",
        [
            new("kaars", "kaarsen", "candle", "candles"),
            new("potje glitter", "potjes glitter", "pot of glitter", "pots of glitter"),
            new("pak kaarten", "pakken kaarten", "pack of greeting cards", "packs of greeting cards")
        ])
    ];

    // Who spends the money. Every buyer is used in the third person singular.
    private static readonly (string Nl, string En)[] GroupBuyers =
    [
        ("de klas", "the class"), ("de juf", "the teacher"), ("de meester", "the teacher"),
        ("de ouderraad", "the parents' committee"), ("de leerlingenraad", "the pupil council")
    ];

    private static readonly (string Nl, string En)[] OneOffCosts =
    [
        ("verzendkosten", "shipping charge"), ("bezorgkosten", "delivery charge"),
        ("servicekosten", "service charge")
    ];

    private sealed record ShareContext(Func<int, int, string> Nl, Func<int, int, string> En);

    private static readonly ShareContext[] ShareContexts =
    [
        new((t, p) => $"Van de {t} leerlingen komen er {p} op de fiets naar school.",
            (t, p) => $"Of the {t} pupils, {p} cycle to school."),
        new((t, p) => $"Van de {t} appels in de kist zijn er {p} rood.",
            (t, p) => $"Of the {t} apples in the crate, {p} are red."),
        new((t, p) => $"Van de {t} kinderen op het schoolplein dragen er {p} een pet.",
            (t, p) => $"Of the {t} children in the playground, {p} are wearing a cap."),
        new((t, p) => $"Van de {t} knikkers in de pot zijn er {p} blauw.",
            (t, p) => $"Of the {t} marbles in the jar, {p} are blue."),
        new((t, p) => $"Van de {t} bezoekers van de bibliotheek lenen er {p} een stripboek.",
            (t, p) => $"Of the {t} library visitors, {p} borrow a comic."),
        new((t, p) => $"Van de {t} kinderen die stemden, kozen er {p} voor een uitje naar de dierentuin.",
            (t, p) => $"Of the {t} children who voted, {p} chose a trip to the zoo."),
        new((t, p) => $"Van de {t} tulpen in de schooltuin zijn er {p} geel.",
            (t, p) => $"Of the {t} tulips in the school garden, {p} are yellow."),
        new((t, p) => $"Van de {t} gasten op het schoolfeest drinken er {p} thee.",
            (t, p) => $"Of the {t} guests at the school party, {p} drink tea.")
    ];

    private sealed record Activity(
        Func<string, string, int, string, int, string> NlFact, Func<string, int, string> NlClaim,
        Func<string, string, int, string, int, string> EnFact, Func<string, int, string> EnClaim,
        string NlHint, string EnHint);

    private static readonly Activity[] Activities =
    [
        new((n, d1, a, d2, b) => $"Op {d1} las {n} {a} bladzijden en op {d2} {b} bladzijden.",
            (n, c) => $"{n} las gemiddeld {c} bladzijden per dag.",
            (n, d1, a, d2, b) => $"On {d1} {n} read {a} pages and on {d2} {b} pages.",
            (n, c) => $"{n} read an average of {c} pages per day.",
            "bladzijden", "pages"),
        new((n, d1, a, d2, b) => $"Op {d1} fietste {n} {a} km en op {d2} {b} km.",
            (n, c) => $"{n} fietste gemiddeld {c} km per dag.",
            (n, d1, a, d2, b) => $"On {d1} {n} cycled {a} km and on {d2} {b} km.",
            (n, c) => $"{n} cycled an average of {c} km per day.",
            "kilometers", "kilometres"),
        new((n, d1, a, d2, b) => $"Op {d1} zwom {n} {a} baantjes en op {d2} {b} baantjes.",
            (n, c) => $"{n} zwom gemiddeld {c} baantjes per dag.",
            (n, d1, a, d2, b) => $"On {d1} {n} swam {a} lengths and on {d2} {b} lengths.",
            (n, c) => $"{n} swam an average of {c} lengths per day.",
            "baantjes", "lengths"),
        new((n, d1, a, d2, b) => $"Op {d1} oefende {n} {a} minuten op de piano en op {d2} {b} minuten.",
            (n, c) => $"{n} oefende gemiddeld {c} minuten per dag.",
            (n, d1, a, d2, b) => $"On {d1} {n} practised the piano for {a} minutes and on {d2} for {b} minutes.",
            (n, c) => $"{n} practised for an average of {c} minutes per day.",
            "minuten", "practice times"),
        new((n, d1, a, d2, b) => $"Op {d1} spaarde {n} {a} euro en op {d2} {b} euro.",
            (n, c) => $"{n} spaarde gemiddeld {c} euro per dag.",
            (n, d1, a, d2, b) => $"On {d1} {n} saved {a} euros and on {d2} {b} euros.",
            (n, c) => $"{n} saved an average of {c} euros per day.",
            "bedragen", "amounts"),
        new((n, d1, a, d2, b) => $"Op {d1} liep {n} {a} rondjes om het veld en op {d2} {b} rondjes.",
            (n, c) => $"{n} liep gemiddeld {c} rondjes per dag.",
            (n, d1, a, d2, b) => $"On {d1} {n} ran {a} laps of the field and on {d2} {b} laps.",
            (n, c) => $"{n} ran an average of {c} laps per day.",
            "rondjes", "laps")
    ];

    private static readonly (string Nl1, string Nl2, string En1, string En2)[] DayPairs =
    [
        ("maandag", "dinsdag", "Monday", "Tuesday"),
        ("woensdag", "donderdag", "Wednesday", "Thursday"),
        ("vrijdag", "zaterdag", "Friday", "Saturday"),
        ("zaterdag", "zondag", "Saturday", "Sunday")
    ];

    // What is counted in a graph or table, with the verb forms the sentences need.
    private sealed record GraphTopic(
        string NlThings, string NlPastOne, string NlPastMany, string NlParticiple,
        string EnThings, string EnPast, string EnBase);

    private static readonly GraphTopic[] GraphTopics =
    [
        new("boeken", "las", "lazen", "gelezen", "books", "read", "read"),
        new("doelpunten", "maakte", "maakten", "gemaakt", "goals", "scored", "score"),
        new("appels", "plukte", "plukten", "geplukt", "apples", "picked", "pick"),
        new("vogels", "telde", "telden", "geteld", "birds", "counted", "count"),
        new("kaartjes", "verkocht", "verkochten", "verkocht", "tickets", "sold", "sell"),
        new("kilometers", "fietste", "fietsten", "gefietst", "kilometres", "cycled", "cycle")
    ];

    // The three groups compared in a graph or table, as written inside a sentence.
    private sealed record GraphGroup(string NlWord, bool NlDeWord, string EnWord, string[] Nl, string[] En);

    private static readonly GraphGroup[] GraphGroups =
    [
        new("klas", true, "class", ["klas A", "klas B", "klas C"], ["class A", "class B", "class C"]),
        new("team", false, "team", ["team Rood", "team Blauw", "team Geel"], ["team Red", "team Blue", "team Yellow"])
    ];

    private static readonly (string Nl1, string Nl2, string En1, string En2)[] MonthPairs =
    [
        ("januari", "februari", "January", "February"),
        ("maart", "april", "March", "April"),
        ("april", "mei", "April", "May"),
        ("september", "oktober", "September", "October")
    ];

    public static ExerciseQuestion Create(ExerciseKind kind, int group, int level, Random random, bool english)
    {
        ArgumentNullException.ThrowIfNull(random);
        ArgumentOutOfRangeException.ThrowIfLessThan(group, 7);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(group, 8);
        ArgumentOutOfRangeException.ThrowIfLessThan(level, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(level, 3);

        string L(string nl, string en) => english ? en : nl;
        string Money(int cents) => (cents / 100m).ToString("0.00",
            CultureInfo.GetCultureInfo(english ? "en-US" : "nl-NL"));
        T Pick<T>(IReadOnlyList<T> items) => items[random.Next(items.Count)];
        ExerciseQuestion Number(string prompt, decimal answer, string hint, QuestionTable? table = null) =>
            new(prompt, L("Vul het antwoord als getal in.", "Enter the answer as a number."), hint,
                new NumberAnswer(answer), Table: table);
        ExerciseQuestion Select(string prompt, string hint, string correct, QuestionTable? table,
            params SelectionOption[] options) =>
            new(prompt, L("Kies één antwoord.", "Choose one answer."), hint,
                new SelectionAnswer(new[] { correct }, options.Select(option => option.Value).ToArray()),
                SelectionOptions: options, Table: table);

        switch (kind)
        {
            case ExerciseKind.Ratios:
            {
                var rate = random.Next(2, group == 8 ? 13 : 10);
                var first = level == 1 ? 1 : random.Next(2, 6);
                var second = first + random.Next(2, 5);
                var target = level == 1 ? random.Next(2, 7) : level == 2 ? first + 1 : second + 1;
                var container = Pick(Containers);
                var many = L(container.NlMany, container.EnMany);
                var things = L(container.NlThings, container.EnThings);
                string[] countRow = level == 3
                    ? [Capitalize(many), $"{first}", $"{second}", $"{target}"]
                    : [Capitalize(many), $"{first}", $"{target}"];
                string[] thingsRow = level == 3
                    ? [Capitalize(things), $"{first * rate}", $"{second * rate}", "?"]
                    : [Capitalize(things), $"{first * rate}", "?"];
                return Number(
                    L($"Alle {many} bevatten evenveel {things}. Bekijk de verhoudingstabel. Hoeveel {things} zitten in {target} {many}?",
                        $"All {many} contain the same number of {things}. Look at the ratio table. How many {things} are in {target} {many}?"),
                    target * rate,
                    L($"Bereken eerst hoeveel {things} er in één {container.NlOne} zitten en gebruik dat voor het gevraagde aantal {many}.",
                        $"First find how many {things} are in one {container.EnOne}, then use it for the requested number of {many}."),
                    new QuestionTable([countRow, thingsRow]));
            }
            case ExerciseKind.Speed:
            {
                var speed = 4 * random.Next(3, group == 8 ? 16 : 12);
                if (level == 1)
                {
                    var hours = random.Next(2, 5);
                    return Number(
                        L($"Een voertuig rijdt steeds {speed} km per uur. Hoeveel km rijdt het in {hours} uur?",
                            $"A vehicle travels at a constant {speed} km per hour. How many km does it travel in {hours} hours?"),
                        speed * hours,
                        L("Vermenigvuldig de snelheid in km per uur met het aantal uren.",
                            "Multiply the speed in km per hour by the number of hours."));
                }

                int[] durations = [15, 30, 45];
                var minutes = durations[random.Next(durations.Length)];
                var distance = speed * minutes / 60;
                if (level == 2)
                {
                    return Number(
                        L($"Een voertuig rijdt steeds {speed} km per uur. Hoeveel km rijdt het in {minutes} minuten?",
                            $"A vehicle travels at a constant {speed} km per hour. How many km does it travel in {minutes} minutes?"),
                        distance,
                        L("Een uur is 60 minuten. Neem het passende deel van de afstand per uur.",
                            "An hour is 60 minutes. Take the appropriate fraction of the distance per hour."));
                }

                if (random.Next(2) == 0)
                {
                    return Number(
                        L($"Een voertuig rijdt met constante snelheid {distance} km in {minutes} minuten. Hoeveel km per uur is de snelheid?",
                            $"A vehicle travels at a constant speed for {distance} km in {minutes} minutes. What is its speed in km per hour?"),
                        speed,
                        L("Deel de afstand door de tijd in uren. Een uur heeft 60 minuten.",
                            "Divide the distance by the time in hours. There are 60 minutes in an hour."));
                }

                return Number(
                    L($"Een voertuig rijdt steeds {speed} km per uur en legt {distance} km af. Hoeveel minuten duurt de rit?",
                        $"A vehicle travels at a constant {speed} km per hour and covers {distance} km. How many minutes does the journey take?"),
                    minutes,
                    L("Deel de afstand door de afstand per uur en reken uren om naar minuten.",
                        "Divide the distance by the distance per hour and convert hours to minutes."));
            }
            case ExerciseKind.Graphs:
            {
                // The numbers are drawn first; the story around them is chosen afterwards.
                (GraphTopic Topic, GraphGroup Who) Context()
                {
                    var topic = Pick(GraphTopics);
                    var kind = random.Next(3);
                    if (kind < 2)
                    {
                        return (topic, GraphGroups[kind]);
                    }

                    var names = Names.OrderBy(_ => random.Next()).Take(3).ToArray();
                    return (topic, new GraphGroup("kind", false, "child", names, names));
                }

                if (level == 1)
                {
                    var barsA = random.Next(2, group == 8 ? 7 : 6);
                    var barsB = barsA + random.Next(1, 3);
                    var barsC = barsB + random.Next(1, 3);
                    var (topic, who) = Context();
                    var things = L(topic.NlThings, topic.EnThings);
                    var labels = english ? who.En : who.Nl;
                    var word = L(who.NlWord, who.EnWord);
                    var bars = $"{Capitalize(labels[0])}: {new string('■', barsA)}\n{Capitalize(labels[1])}: {new string('■', barsB)}\n{Capitalize(labels[2])}: {new string('■', barsC)}";
                    return Number(
                        L($"Staafgrafiek van het aantal {things} per {word}.\nElk ■ staat voor 2 {things}.\n{bars}\nHoeveel {things} meer {topic.NlPastOne} {labels[2]} dan {labels[0]}?",
                            $"Bar chart of the number of {things} per {word}.\nEach ■ represents 2 {things}.\n{bars}\nHow many more {things} did {labels[2]} {topic.EnBase} than {labels[0]}?"),
                        (barsC - barsA) * 2,
                        L($"Vergelijk de aantallen blokjes van {labels[2]} en {labels[0]}. Elk blokje staat voor 2 {things}.",
                            $"Compare the numbers of blocks for {labels[2]} and {labels[0]}. Each block represents 2 {things}."));
                }

                var a = random.Next(10, group == 8 ? 31 : 21);
                var b = a + random.Next(2, 8);
                var c = b + random.Next(2, 8);
                if (level == 2)
                {
                    var (topic, who) = Context();
                    var things = L(topic.NlThings, topic.EnThings);
                    var l = english ? who.En : who.Nl;
                    var word = L(who.NlWord, who.EnWord);
                    var each = who.NlDeWord ? "elke" : "elk";
                    return Number(
                        L($"De tabel laat zien hoeveel {things} {each} {word} heeft {topic.NlParticiple}. Hoeveel {things} meer {topic.NlPastMany} {l[0]} en {l[1]} samen dan {l[2]}?",
                            $"The table shows how many {things} each {word} {topic.EnPast}. How many more {things} did {l[0]} and {l[1]} together {topic.EnBase} than {l[2]}?"),
                        a + b - c,
                        L($"Tel de aantallen van {l[0]} en {l[1]} op en trek het aantal van {l[2]} af.",
                            $"Add the counts for {l[0]} and {l[1]}, then subtract the count for {l[2]}."),
                        new QuestionTable(
                        [
                            [Capitalize(word), Capitalize(things)],
                            [Capitalize(l[0]), $"{a}"],
                            [Capitalize(l[1]), $"{b}"],
                            [Capitalize(l[2]), $"{c}"]
                        ], HasHeaderRow: true));
                }

                var rises = new[] { random.Next(1, 4), random.Next(4, 7), random.Next(7, 10) };
                var winner = random.Next(3);
                var riseA = rises[(5 - winner) % 3];
                var riseB = rises[(6 - winner) % 3];
                var riseC = rises[(7 - winner) % 3];
                {
                    var (topic, who) = Context();
                    var months = Pick(MonthPairs);
                    var things = L(topic.NlThings, topic.EnThings);
                    var l = english ? who.En : who.Nl;
                    var word = L(who.NlWord, who.EnWord);
                    var each = who.NlDeWord ? "elke" : "elk";
                    var which = who.NlDeWord ? "Welke" : "Welk";
                    var first = L(months.Nl1, months.En1);
                    var second = L(months.Nl2, months.En2);
                    return Select(
                        L($"De tabel laat zien hoeveel {things} {each} {word} in {first} en {second} heeft {topic.NlParticiple}. {which} {word} {topic.NlPastOne} in {second} het grootste aantal {things} méér dan in {first}?",
                            $"The table shows how many {things} each {word} {topic.EnPast} in {first} and {second}. Which {word} had the largest increase in {things} from {first} to {second}?"),
                        L($"Bereken voor {each} {word}: aantal in {second} min aantal in {first}. Vergelijk de toenames.",
                            $"For each {word} subtract the {first} count from the {second} count. Compare the increases."),
                        ((char)('A' + winner)).ToString(),
                        new QuestionTable(
                        [
                            [Capitalize(word), Capitalize(first), Capitalize(second)],
                            [Capitalize(l[0]), $"{a}", $"{a + riseA}"],
                            [Capitalize(l[1]), $"{b}", $"{b + riseB}"],
                            [Capitalize(l[2]), $"{c}", $"{c + riseC}"]
                        ], HasHeaderRow: true),
                        new SelectionOption("A", Capitalize(l[0])),
                        new SelectionOption("B", Capitalize(l[1])),
                        new SelectionOption("C", Capitalize(l[2])));
                }
            }
            case ExerciseKind.Budget:
            {
                var price = random.Next(5, group == 8 ? 21 : 16) * 25;
                var count = random.Next(2, 5);
                // The amounts are drawn first; the story around them is chosen afterwards.
                var budget = level == 1 ? count * price + random.Next(1, 9) * 50 : 0;
                var fee = level == 1 ? 0 : random.Next(2, 9) * 50;
                var remainder = level == 1 ? 0 : random.Next(price);
                var total = count * price + remainder + fee;

                var theme = Pick(ShoppingThemes);
                var item = Pick(theme.Items);
                var (nlBuyer, enBuyer) = random.Next(3) == 0 ? Pick(GroupBuyers) : Both(Pick(Names));
                var buyer = L(nlBuyer, enBuyer);
                var occasion = L(theme.NlOccasion, theme.EnOccasion);
                var one = L(item.NlOne, item.EnOne);
                var many = L(item.NlMany, item.EnMany);

                if (level == 1)
                {
                    return Number(
                        L($"{Capitalize(buyer)} heeft € {Money(budget)} te besteden {occasion}. {Capitalize(buyer)} koopt {count} {many} van € {Money(price)} per stuk. Hoeveel euro houdt {buyer} over?",
                            $"{Capitalize(buyer)} has € {Money(budget)} to spend {occasion}. {Capitalize(buyer)} buys {count} {many} at € {Money(price)} each. How many euros does {buyer} have left?"),
                        (budget - count * price) / 100m,
                        L($"Bereken de prijs van alle {many} samen en trek die af van het budget.",
                            $"Find the total cost of the {many} and subtract it from the budget."));
                }

                var (nlCost, enCost) = Pick(OneOffCosts);
                var setup = L(
                    $"{Capitalize(buyer)} bestelt {many} {occasion} en heeft € {Money(total)} te besteden. Eén {one} kost € {Money(price)}. Daarnaast zijn er eenmalig € {Money(fee)} {nlCost}.",
                    $"{Capitalize(buyer)} is ordering {many} {occasion} and has € {Money(total)} to spend. One {one} costs € {Money(price)}. There is also a one-off {enCost} of € {Money(fee)}.");
                if (level == 2)
                {
                    return Number(
                        L($"{setup} Hoeveel {many} kan {buyer} maximaal kopen?",
                            $"{setup} What is the maximum number of {many} {buyer} can buy?"),
                        count,
                        L($"Trek eerst de {nlCost} af en kijk hoeveel hele {many} je met de rest kunt betalen.",
                            $"Subtract the {enCost} first, then find how many whole {many} the rest can buy."));
                }

                return Number(
                    L($"{setup} {Capitalize(buyer)} koopt zoveel mogelijk {many}. Hoeveel euro houdt {buyer} over?",
                        $"{setup} {Capitalize(buyer)} buys as many {many} as possible. How many euros does {buyer} have left?"),
                    remainder / 100m,
                    L($"Trek de {nlCost} af, koop zoveel mogelijk hele {many} en bereken wat overblijft.",
                        $"Subtract the {enCost}, buy as many whole {many} as possible and calculate what is left."));
            }
            case ExerciseKind.CriticalReasoning:
            {
                var isCorrect = random.Next(2) == 0;
                string prompt;
                string hint;
                if (level == 1)
                {
                    var packs = random.Next(2, 5);
                    var perPack = random.Next(3, group == 8 ? 13 : 10);
                    var claimed = packs * perPack + (isCorrect ? 0 : perPack);
                    var container = Pick(Containers);
                    var speaker = Pick(Names);
                    var nlEach = container.NlDeWord ? "Elke" : "Elk";
                    prompt = L(
                        $"{nlEach} {container.NlOne} bevat {perPack} {container.NlThings}. {speaker} zegt: 'In {packs} {container.NlMany} zitten {claimed} {container.NlThings}.' Klopt wat {speaker} zegt?",
                        $"Each {container.EnOne} contains {perPack} {container.EnThings}. {speaker} says: 'There are {claimed} {container.EnThings} in {packs} {container.EnMany}.' Is {speaker} right?");
                    hint = L($"Vermenigvuldig het aantal {container.NlMany} met het aantal {container.NlThings} per {container.NlOne} en vergelijk met de uitspraak.",
                        $"Multiply the number of {container.EnMany} by the {container.EnThings} per {container.EnOne} and compare with the claim.");
                }
                else if (level == 2)
                {
                    var total = random.Next(4, group == 8 ? 13 : 9) * 10;
                    int[] possible = total % 20 == 0 ? [10, 20, 25, 50] : [10, 20, 50];
                    var actual = Pick(possible);
                    int[] others = [.. new[] { 10, 20, 25, 50, 75 }.Where(value => value != actual)];
                    var claimed = isCorrect ? actual : Pick(others);
                    var part = total * actual / 100;
                    var context = Pick(ShareContexts);
                    var speaker = Pick(Names);
                    prompt = L(
                        $"{context.Nl(total, part)} {speaker} zegt: 'Dat is {claimed}% van het totaal.' Klopt wat {speaker} zegt?",
                        $"{context.En(total, part)} {speaker} says: 'That is {claimed}% of the total.' Is {speaker} right?");
                    hint = L("Deel het deel door het totaal en reken dat om naar een percentage.",
                        "Divide the part by the total and turn that into a percentage.");
                }
                else
                {
                    var average = random.Next(5, group == 8 ? 21 : 16);
                    var difference = random.Next(1, 5);
                    var offset = random.Next(1, 3) * (random.Next(2) == 0 ? 1 : -1);
                    var claimed = average + (isCorrect ? 0 : offset);
                    var activity = Pick(Activities);
                    var days = Pick(DayPairs);
                    var actor = Pick(Names);
                    var speaker = Pick(Names.Where(name => name != actor).ToArray());
                    prompt = L(
                        $"{activity.NlFact(actor, days.Nl1, average - difference, days.Nl2, average + difference)} {speaker} zegt: '{activity.NlClaim(actor, claimed)}' Klopt wat {speaker} zegt?",
                        $"{activity.EnFact(actor, days.En1, average - difference, days.En2, average + difference)} {speaker} says: '{activity.EnClaim(actor, claimed)}' Is {speaker} right?");
                    hint = L($"Tel de {activity.NlHint} van beide dagen op en deel door twee.",
                        $"Add the {activity.EnHint} from both days and divide by two.");
                }

                return Select(prompt, hint, isCorrect ? "yes" : "no", null,
                    new SelectionOption("yes", L("Ja", "Yes")),
                    new SelectionOption("no", L("Nee", "No")));
            }
            default:
                throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unsupported applied exercise kind.");
        }
    }

    private static (string Nl, string En) Both(string name) => (name, name);

    private static string Capitalize(string text) =>
        text.Length == 0 ? text : char.ToUpper(text[0], CultureInfo.InvariantCulture) + text[1..];
}
