using System.Globalization;

namespace BasisschoolRekenen_WinUI;

internal static class AppliedExercises
{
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
        ExerciseQuestion Number(string prompt, decimal answer, string hint) =>
            new(prompt, L("Vul het antwoord als getal in.", "Enter the answer as a number."), hint,
                new NumberAnswer(answer));
        ExerciseQuestion Select(string prompt, string hint, string correct, params SelectionOption[] options) =>
            new(prompt, L("Kies één antwoord.", "Choose one answer."), hint,
                new SelectionAnswer(new[] { correct }, options.Select(option => option.Value).ToArray()),
                SelectionOptions: options);

        switch (kind)
        {
            case ExerciseKind.Ratios:
            {
                var rate = random.Next(2, group == 8 ? 13 : 10);
                var first = level == 1 ? 1 : random.Next(2, 6);
                var second = first + random.Next(2, 5);
                var target = level == 1 ? random.Next(2, 7) : level == 2 ? first + 1 : second + 1;
                var packs = level == 3 ? $"{first} | {second} | {target}" : $"{first} | {target}";
                var pencils = level == 3 ? $"{first * rate} | {second * rate} | ?" : $"{first * rate} | ?";
                return Number(
                    L($"Alle pakken bevatten evenveel potloden. Verhoudingstabel:\nPakken: {packs}\nPotloden: {pencils}\nHoeveel potloden zitten in {target} pakken?",
                        $"All packs contain the same number of pencils. Ratio table:\nPacks: {packs}\nPencils: {pencils}\nHow many pencils are in {target} packs?"),
                    target * rate,
                    L("Bereken eerst het aantal potloden per pak en gebruik dat voor het gevraagde aantal pakken.",
                        "First find the number of pencils per pack, then use it for the requested number of packs."));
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
                if (level == 1)
                {
                    var barsA = random.Next(2, group == 8 ? 7 : 6);
                    var barsB = barsA + random.Next(1, 3);
                    var barsC = barsB + random.Next(1, 3);
                    var chart = L(
                        $"Staafgrafiek van gelezen boeken. Elk ■ staat voor 2 boeken.\nKlas A: {new string('■', barsA)}\nKlas B: {new string('■', barsB)}\nKlas C: {new string('■', barsC)}",
                        $"Bar chart of books read. Each ■ represents 2 books.\nClass A: {new string('■', barsA)}\nClass B: {new string('■', barsB)}\nClass C: {new string('■', barsC)}");
                    return Number(
                        L($"{chart}\nHoeveel boeken meer las klas C dan klas A?",
                            $"{chart}\nHow many more books did class C read than class A?"),
                        (barsC - barsA) * 2,
                        L("Vergelijk de aantallen blokjes van klas C en A. Elk blokje staat voor 2 boeken.",
                            "Compare the numbers of blocks for classes C and A. Each block represents 2 books."));
                }

                var a = random.Next(10, group == 8 ? 31 : 21);
                var b = a + random.Next(2, 8);
                var c = b + random.Next(2, 8);
                if (level == 2)
                {
                    return Number(
                        L($"Tabel met gelezen boeken: klas A: {a} boeken; klas B: {b} boeken; klas C: {c} boeken. Hoeveel boeken meer lazen klas A en B samen dan klas C?",
                            $"Table of books read: class A: {a} books; class B: {b} books; class C: {c} books. How many more books did classes A and B together read than class C?"),
                        a + b - c,
                        L("Tel de aantallen van klas A en B op en trek het aantal van klas C af.",
                            "Add the counts for classes A and B, then subtract the count for class C."));
                }

                var rises = new[] { random.Next(1, 4), random.Next(4, 7), random.Next(7, 10) };
                var winner = random.Next(3);
                var riseA = rises[(5 - winner) % 3];
                var riseB = rises[(6 - winner) % 3];
                var riseC = rises[(7 - winner) % 3];
                return Select(
                    L($"Tabel met gelezen boeken per maand. Klas A: april {a}, mei {a + riseA}; klas B: april {b}, mei {b + riseB}; klas C: april {c}, mei {c + riseC}. Welke klas las in mei het grootste aantal boeken méér dan in april?",
                        $"Table of books read per month. Class A: April {a}, May {a + riseA}; class B: April {b}, May {b + riseB}; class C: April {c}, May {c + riseC}. Which class had the largest increase in books read from April to May?"),
                    L("Bereken voor elke klas: aantal in mei min aantal in april. Vergelijk de toenames.",
                        "For each class subtract April's count from May's count. Compare the increases."),
                    ((char)('A' + winner)).ToString(),
                    new SelectionOption("A", L("Klas A", "Class A")),
                    new SelectionOption("B", L("Klas B", "Class B")),
                    new SelectionOption("C", L("Klas C", "Class C")));
            }
            case ExerciseKind.Budget:
            {
                var price = random.Next(5, group == 8 ? 21 : 16) * 25;
                var count = random.Next(2, 5);
                if (level == 1)
                {
                    var budget = count * price + random.Next(1, 9) * 50;
                    return Number(
                        L($"Je budget is € {Money(budget)}. Je koopt {count} schriften van € {Money(price)} per stuk. Hoeveel euro houd je over?",
                            $"Your budget is € {Money(budget)}. You buy {count} notebooks at € {Money(price)} each. How many euros remain?"),
                        (budget - count * price) / 100m,
                        L("Bereken de prijs van alle schriften samen en trek die af van het budget.",
                            "Find the total cost of the notebooks and subtract it from the budget."));
                }

                var fee = random.Next(2, 9) * 50;
                var remainder = random.Next(price);
                var available = count * price + remainder;
                var total = available + fee;
                if (level == 2)
                {
                    return Number(
                        L($"Je budget is € {Money(total)}. De verzendkosten zijn eenmalig € {Money(fee)} en elk schrift kost € {Money(price)}. Hoeveel schriften kun je maximaal kopen? Je betaalt ook de verzendkosten.",
                            $"Your budget is € {Money(total)}. Shipping costs € {Money(fee)} once and each notebook costs € {Money(price)}. What is the maximum number of notebooks you can buy? You also pay the shipping cost."),
                        count,
                        L("Trek eerst de verzendkosten af en kijk hoeveel hele schriften je met de rest kunt betalen.",
                            "Subtract shipping first, then find how many whole notebooks the remainder can buy."));
                }

                return Number(
                    L($"Je budget is € {Money(total)}. De verzendkosten zijn eenmalig € {Money(fee)} en elk schrift kost € {Money(price)}. Je koopt zoveel mogelijk hele schriften en betaalt de verzendkosten. Hoeveel euro houd je over?",
                        $"Your budget is € {Money(total)}. Shipping costs € {Money(fee)} once and each notebook costs € {Money(price)}. You buy as many whole notebooks as possible and pay for shipping. How many euros remain?"),
                    remainder / 100m,
                    L("Trek de verzendkosten af, koop zoveel mogelijk hele schriften en bereken wat overblijft.",
                        "Subtract shipping, buy as many whole notebooks as possible and calculate what is left."));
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
                    prompt = L($"Elk pak bevat {perPack} potloden. Sam zegt: 'In {packs} pakken zitten {claimed} potloden.' Klopt Sams uitspraak?",
                        $"Each pack contains {perPack} pencils. Sam says: 'There are {claimed} pencils in {packs} packs.' Is Sam's claim correct?");
                    hint = L("Vermenigvuldig het aantal pakken met het aantal potloden per pak en vergelijk met de uitspraak.",
                        "Multiply the number of packs by the pencils per pack and compare with the claim.");
                }
                else if (level == 2)
                {
                    var total = random.Next(4, group == 8 ? 13 : 9) * 10;
                    var part = total / 2;
                    var claimed = isCorrect ? 50 : 25;
                    prompt = L($"Van de {total} leerlingen komen er {part} op de fiets. Sam zegt: '{claimed}% van deze leerlingen komt op de fiets.' Klopt Sams uitspraak?",
                        $"Of the {total} pupils, {part} cycle to school. Sam says: '{claimed}% of these pupils cycle to school.' Is Sam's claim correct?");
                    hint = L("Vergelijk het aantal fietsers met het totale aantal leerlingen en bepaal welk percentage dat is.",
                        "Compare the number of cyclists with the total number of pupils and find the percentage.");
                }
                else
                {
                    var average = random.Next(5, group == 8 ? 21 : 16);
                    var difference = random.Next(1, 5);
                    var claimed = average + (isCorrect ? 0 : 1);
                    prompt = L($"Op maandag las Noor {average - difference} bladzijden en op dinsdag {average + difference} bladzijden. Sam zegt: 'Noor las gemiddeld {claimed} bladzijden per dag over deze twee dagen.' Klopt Sams uitspraak?",
                        $"On Monday Noor read {average - difference} pages and on Tuesday {average + difference} pages. Sam says: 'Noor read an average of {claimed} pages per day over these two days.' Is Sam's claim correct?");
                    hint = L("Tel de bladzijden van beide dagen op en deel door twee.",
                        "Add the pages from both days and divide by two.");
                }

                return Select(prompt, hint, isCorrect ? "yes" : "no",
                    new SelectionOption("yes", L("Ja", "Yes")),
                    new SelectionOption("no", L("Nee", "No")));
            }
            default:
                throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unsupported applied exercise kind.");
        }
    }
}
