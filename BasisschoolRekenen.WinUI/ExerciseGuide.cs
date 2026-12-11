namespace BasisschoolRekenen_WinUI;

public sealed record ExerciseGuide(string Text, string? Link);

public static class ExerciseGuides
{
    private const string Fractions = "https://www.breuken.nl/";

    private const string LongDivision =
        "https://www.rekenen-oefenen.nl/instruction/rekenen/getallen/basisbewerkingen/delen/staartdelen/staartdelen-1";

    /// <summary>
    /// Returns an explanation and an optional learning link for the selected exercise and language.
    /// </summary>
    /// <param name="kind">The type of exercise to explain.</param>
    /// <param name="english">Whether to return the explanation in English instead of Dutch.</param>
    /// <returns>The explanation and, when available, a link for further learning.</returns>
    public static ExerciseGuide For(ExerciseKind kind, bool english)
    {
        var (nl, en, link) = kind switch
        {
            ExerciseKind.Add => (
                "Optellen is samenvoegen. Tel bijvoorbeeld 7 + 4: eerst 7 + 3 = 10, dan nog 1 erbij: 11.",
                "Addition puts amounts together. For 7 + 4, first add 3 to make 10, then add 1: 11.",
                "https://www.rekenen.nl/plussommen/"),
            ExerciseKind.Subtract => (
                "Aftrekken is wegnemen. Bij 13 − 4 kun je eerst 3 wegnemen tot 10 en dan nog 1: 9.",
                "Subtraction takes away. For 13 − 4, take 3 away to reach 10, then take 1 more: 9.",
                "https://www.rekenen.nl/minsommen/"),
            ExerciseKind.AddTens => (
                "Tel eerst de tientallen: 3 tientallen + 2 tientallen = 5 tientallen. Dus 30 + 20 = 50.",
                "Add the tens: 3 tens + 2 tens = 5 tens, so 30 + 20 = 50.", "https://www.rekenen.nl/plussommen/"),
            ExerciseKind.SubtractFromTens => (
                "Tel vanaf het getal dat je aftrekt omhoog. Van 7 naar 10 is 3 en naar 20 is nog 10: 20 − 7 = 13.",
                "Count up from the number you subtract. From 7 to 10 is 3, then 10 more to 20: 20 − 7 = 13.",
                "https://www.rekenen.nl/minsommen/"),
            ExerciseKind.PlaceValue => (
                "Elk cijfer heeft een plaatswaarde. In 342 zijn er 3 honderdtallen, 4 tientallen en 2 eenheden: 300 + 40 + 2.",
                "Each digit has a place value. In 342 there are 3 hundreds, 4 tens and 2 ones: 300 + 40 + 2.", null),
            ExerciseKind.Clock => (
                "De korte wijzer wijst het uur aan en de lange wijzer de minuten. Een halve ronde is 30 minuten; half 4 is 03:30.",
                "The short hand shows the hour and the long hand the minutes. Half a turn is 30 minutes; half past 3 is 03:30.",
                null),
            ExerciseKind.DigitalClock => (
                "Lees eerst het uur en daarna de minuten. 15:30 is half vier in de middag; zoek de klok met de lange wijzer op de 6.",
                "Read the hour and then the minutes. 15:30 is half past three; find the clock with its long hand on 6.",
                null),
            ExerciseKind.Calendar => (
                "Een week heeft 7 dagen en een jaar 12 maanden. Een gewoon jaar heeft 365 dagen; een schrikkeljaar 366 en februari heeft dan 29 dagen.",
                "A week has 7 days and a year 12 months. A normal year has 365 days; a leap year has 366 and February has 29 days.",
                null),
            ExerciseKind.CoinValue => (
                "Kijk naar het getal en naar cent of euro op het geld. 100 cent is 1 euro; 20 cent is € 0,20.",
                "Look at the number and whether it says cent or euro. 100 cents make 1 euro; 20 cents is €0.20.", null),
            ExerciseKind.CoinTotal => (
                "Tel eerst de centen en euro's bij elkaar op. 50 cent + 20 cent = 70 cent = € 0,70. Honderd cent is één euro.",
                "Add the cents and euros. 50 cents + 20 cents = 70 cents = €0.70. One hundred cents make one euro.",
                null),
            ExerciseKind.Pay => (
                "Kies munten en biljetten die samen precies de prijs zijn. Voor 30 cent kun je 20 en 10 cent kiezen, of drie munten van 10 cent.",
                "Choose coins and notes that add up exactly to the price. For 30 cents, choose 20 and 10 cents, or three 10-cent coins.",
                null),
            ExerciseKind.Tables or ExerciseKind.Multiply => (
                "Keer betekent gelijke groepjes tellen. 3 × 4 is 3 groepjes van 4: 4 + 4 + 4 = 12. Gebruik de tafel als hulp.",
                "Multiplication counts equal groups. 3 × 4 is 3 groups of 4: 4 + 4 + 4 = 12. Use your times tables.",
                "https://www.rekenen.nl/tafels-oefenen/"),
            ExerciseKind.MultiplyTens => (
                "Reken eerst met de cijfers zonder nullen. Bij 4 × 30 is 4 × 3 = 12; 30 is tien keer zo groot als 3, dus het antwoord is 120.",
                "First multiply without the zero. For 4 × 30, 4 × 3 = 12; 30 is ten times 3, so the answer is 120.",
                "https://www.rekenen.nl/keersommen/"),
            ExerciseKind.Divide => (
                "Delen is eerlijk verdelen of kijken hoeveel groepjes passen. 12 ÷ 3 = 4, want 3 × 4 = 12.",
                "Division shares equally or counts groups. 12 ÷ 3 = 4, because 3 × 4 = 12.",
                "https://www.rekenen.nl/delen/"),
            ExerciseKind.WrittenAdd => (
                "Zet eenheden onder eenheden en tientallen onder tientallen. Tel van rechts naar links; bij 10 of meer neem je een tiental mee.",
                "Line up ones under ones and tens under tens. Add from right to left; carry when the sum is 10 or more.",
                null),
            ExerciseKind.WrittenSubtract => (
                "Zet de getallen netjes onder elkaar en trek van rechts naar links af. Is een cijfer te klein, wissel dan één tiental voor tien eenheden.",
                "Line up the digits and subtract from right to left. If a digit is too small, exchange one ten for ten ones.",
                null),
            ExerciseKind.WrittenMultiply => (
                "Vermenigvuldig van rechts naar links met elk cijfer. Schrijf de tussenuitkomsten onder elkaar en tel ze op; let op de plaats van tientallen.",
                "Multiply from right to left by each digit. Write the partial results underneath and add them, keeping tens in their correct place.",
                null),
            ExerciseKind.Remainder or ExerciseKind.LongDivision => (
                "Zoek hoeveel keer de deler past. Vermenigvuldig, trek af en haal het volgende cijfer naar beneden. Herhaal dit. Wat aan het eind overblijft is de rest, kleiner dan de deler. Bijvoorbeeld 19 ÷ 4 = 4 rest 3.",
                "Find how many times the divisor fits. Multiply, subtract and bring down the next digit. Repeat. The final remainder must be smaller than the divisor. For example, 19 ÷ 4 = 4 remainder 3.",
                LongDivision),
            ExerciseKind.MoneyMath => (
                "Trek de prijs af van het bedrag dat je hebt. Reken met euro's en centen; bijvoorbeeld € 2,00 − € 0,75 = € 1,25.",
                "Subtract the price from the money you have. For example, €2.00 − €0.75 = €1.25.", null),
            ExerciseKind.DecimalAdd or ExerciseKind.DecimalSubtract => (
                "Zet de komma's onder elkaar, zodat tienden en honderdsten op de juiste plek staan. Reken dan van rechts naar links.",
                "Line up the decimal points so tenths and hundredths are in the right columns. Calculate from right to left.",
                null),
            ExerciseKind.DecimalMultiply => (
                "Bij keer 10 wordt ieder cijfer tien keer zoveel waard. Bijvoorbeeld 2,4 × 10 = 24. Bij keer 100 is dat 240.",
                "Multiplying by 10 makes each digit worth ten times as much. For example, 2.4 × 10 = 24; multiplying by 100 gives 240.",
                null),
            ExerciseKind.DecimalDivide => (
                "Bij delen door 10 wordt ieder cijfer tien keer zo weinig waard: 2,4 ÷ 10 = 0,24. Bij delen door 100 is het 0,024.",
                "Dividing by 10 makes each digit worth one tenth as much: 2.4 ÷ 10 = 0.24. Dividing by 100 gives 0.024.",
                null),
            ExerciseKind.DecimalRound => (
                "Kijk één plaats verder dan de plaats waarop je afrondt. Bij 0 t/m 4 blijft het cijfer staan, bij 5 t/m 9 gaat het één omhoog. Bijvoorbeeld 2,35 wordt 2,4 op één cijfer achter de komma.",
                "Look one place beyond the place you are rounding to. For 0–4 keep the digit; for 5–9 increase it by one. For example, 2.35 rounds to 2.4 to one decimal place.",
                null),
            ExerciseKind.Length => (
                "Kies eerst de juiste maat. 1 km = 1.000 m; 1 m = 10 dm = 100 cm; 1 cm = 10 mm. Naar kleinere maten krijg je meer eenheden.",
                "Choose the unit first. 1 km = 1,000 m; 1 m = 10 dm = 100 cm; 1 cm = 10 mm. Smaller units give a larger count.",
                null),
            ExerciseKind.Weight => (
                "De symbolen zijn kg voor kilogram, g voor gram en mg voor milligram. 1 kg = 1.000 g en 1 g = 1.000 mg. Naar gram is 2 kg dus 2.000 g.",
                "The symbols are kg for kilogram, g for gram and mg for milligram. 1 kg = 1,000 g and 1 g = 1,000 mg, so 2 kg = 2,000 g.",
                null),
            ExerciseKind.DecimalToFraction => (
                "Het eerste cijfer na de komma zijn tienden: 0,3 = 3/10. Je mag een gelijkwaardige breuk invullen.",
                "The first decimal place is tenths: 0.3 = 3/10. You may enter an equivalent fraction.", Fractions),
            ExerciseKind.WholeToFraction => (
                "Een hele bestaat uit evenveel delen als de noemer: 1 = 4/4. Dus 2 helen met noemer 4 zijn 8/4. Vul alleen teller en noemer in.",
                "One whole has as many parts as the denominator: 1 = 4/4. So 2 wholes with denominator 4 are 8/4. Enter numerator and denominator only.",
                Fractions),
            ExerciseKind.SimplifyFraction => (
                "Deel de teller en noemer door hetzelfde getal. Bijvoorbeeld 6/8 = 3/4. Ga door totdat ze niet meer door hetzelfde getal groter dan 1 kunnen.",
                "Divide the numerator and denominator by the same number. For example, 6/8 = 3/4. Continue until no common divisor greater than 1 remains.",
                "https://www.breuken.nl/vereenvoudigen/"),
            ExerciseKind.MixedToFraction => (
                "Een gemengde breuk heeft helen en een breuk. Maak van elke hele evenveel stukjes als de noemer en tel de teller erbij: 2 1/4 = (2 × 4 + 1)/4 = 9/4. Vul alleen teller en noemer in.",
                "A mixed number has whole parts and a fraction. Multiply the wholes by the denominator and add the numerator: 2 1/4 = (2 × 4 + 1)/4 = 9/4. Enter numerator and denominator only.",
                Fractions),
            ExerciseKind.DivisionToFraction => (
                "Een deelstreep betekent delen. Het eerste getal komt boven en het getal waardoor je deelt onder: 3 ÷ 4 = 3/4.",
                "A fraction bar means division. Put the first number above and the divisor below: 3 ÷ 4 = 3/4.",
                Fractions),
            ExerciseKind.CommonDenominator => (
                "Zoek een noemer die in beide tafels voorkomt. Vermenigvuldig bij elke breuk teller en noemer met hetzelfde getal: 1/2 = 3/6 en 1/3 = 2/6.",
                "Find a denominator in both times tables. Multiply each numerator and denominator by the same number: 1/2 = 3/6 and 1/3 = 2/6.",
                "https://www.breuken.nl/gelijknamig-maken/"),
            ExerciseKind.FractionMath => (
                "Bij optellen en aftrekken maak je eerst de noemers gelijk. Bij vermenigvuldigen doe je teller × teller en noemer × noemer. Bij delen vermenigvuldig je met de omgekeerde tweede breuk.",
                "For addition and subtraction, first make the denominators equal. To multiply, multiply numerators and denominators. To divide, multiply by the reciprocal of the second fraction.",
                Fractions),
            ExerciseKind.Percent => ("Procent betekent per honderd: 25% = 25/100 = 1/4. Een kwart van 100 is 25.",
                "Percent means per hundred: 25% = 25/100 = 1/4. One quarter of 100 is 25.", null),
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
        link ??= kind switch
        {
            ExerciseKind.Clock or ExerciseKind.DigitalClock =>
                "https://www.rekenen-oefenen.nl/instruction/rekenen/meten-en-meetkunde/tijd/klokkijken",
            ExerciseKind.Calendar =>
                "https://www.rekenen-oefenen.nl/instruction/rekenen/meten-en-meetkunde/tijd/kalender",
            ExerciseKind.CoinValue or ExerciseKind.CoinTotal or ExerciseKind.Pay or ExerciseKind.MoneyMath =>
                "https://www.rekenen-oefenen.nl/instruction/rekenen/meten-en-meetkunde/geld",
            ExerciseKind.Length => "https://www.rekenen-oefenen.nl/instruction/rekenen/meten-en-meetkunde/meten/meten",
            ExerciseKind.Weight => "https://www.rekenen-oefenen.nl/instruction/rekenen/meten-en-meetkunde/meten/wegen",
            ExerciseKind.DecimalDivide =>
                "https://www.rekenen-oefenen.nl/instruction/rekenen/verhoudingen/kommagetallen/kommagetallen-delen",
            ExerciseKind.DecimalMultiply =>
                "https://www.rekenen-oefenen.nl/instruction/rekenen/verhoudingen/kommagetallen/kommagetallen-vermenigvuldigen",
            ExerciseKind.DecimalRound =>
                "https://www.rekenen-oefenen.nl/instruction/rekenen/verhoudingen/kommagetallen/kommagetallen-afronden",
            ExerciseKind.DecimalAdd or ExerciseKind.DecimalSubtract =>
                "https://www.rekenen-oefenen.nl/instruction/rekenen/verhoudingen/kommagetallen",
            ExerciseKind.Percent => "https://www.rekenen-oefenen.nl/instruction/rekenen/verhoudingen/procenten",
            _ => null
        };
        return new ExerciseGuide(english ? en : nl, english ? EnglishLink(kind) : link);
    }

    private static string? EnglishLink(ExerciseKind kind)
    {
        return kind switch
        {
            ExerciseKind.Add or ExerciseKind.AddTens => "https://www.mathsisfun.com/numbers/addition.html",
            ExerciseKind.Subtract or ExerciseKind.SubtractFromTens =>
                "https://www.mathsisfun.com/numbers/subtraction.html",
            ExerciseKind.PlaceValue => "https://www.mathsisfun.com/place-value.html",
            ExerciseKind.Clock or ExerciseKind.DigitalClock => "https://www.mathsisfun.com/time-clocks.html",
            ExerciseKind.Calendar => "https://www.mathsisfun.com/measure/day-week-month-year.html",
            ExerciseKind.CoinValue => "https://www.ecb.europa.eu/euro/coins/html/index.en.html",
            ExerciseKind.CoinTotal or ExerciseKind.Pay or ExerciseKind.MoneyMath =>
                "https://www.mathsisfun.com/money/money-master.html",
            ExerciseKind.Tables => "https://www.mathsisfun.com/tables.html",
            ExerciseKind.Multiply or ExerciseKind.MultiplyTens =>
                "https://www.mathsisfun.com/numbers/multiplication.html",
            ExerciseKind.Divide => "https://www.mathsisfun.com/numbers/division.html",
            ExerciseKind.WrittenAdd => "https://www.mathsisfun.com/numbers/addition-column.html",
            ExerciseKind.WrittenSubtract => "https://www.mathsisfun.com/numbers/subtraction-regrouping.html",
            ExerciseKind.WrittenMultiply => "https://www.mathsisfun.com/numbers/multiplication-long.html",
            ExerciseKind.Remainder or ExerciseKind.LongDivision => "https://www.mathsisfun.com/long_division2.html",
            ExerciseKind.DecimalAdd => "https://www.mathsisfun.com/adding-decimals.html",
            ExerciseKind.DecimalSubtract => "https://www.mathsisfun.com/subtracting-decimals.html",
            ExerciseKind.DecimalMultiply => "https://www.mathsisfun.com/multiplying-decimals.html",
            ExerciseKind.DecimalDivide => "https://www.mathsisfun.com/dividing-decimals.html",
            ExerciseKind.DecimalRound => "https://www.mathsisfun.com/rounding-numbers.html",
            ExerciseKind.Length => "https://www.mathsisfun.com/measure/metric-length.html",
            ExerciseKind.Weight => "https://www.mathsisfun.com/measure/metric-mass.html",
            ExerciseKind.DecimalToFraction => "https://www.mathsisfun.com/converting-decimals-fractions.html",
            ExerciseKind.WholeToFraction or ExerciseKind.DivisionToFraction => "https://www.mathsisfun.com/fractions.html",
            ExerciseKind.SimplifyFraction => "https://www.mathsisfun.com/simplifying-fractions.html",
            ExerciseKind.MixedToFraction => "https://www.mathsisfun.com/mixed-fractions.html",
            ExerciseKind.CommonDenominator => "https://www.mathsisfun.com/numbers/common-denominator.html",
            ExerciseKind.FractionMath => "https://www.mathsisfun.com/fractions-menu.html",
            ExerciseKind.Percent => "https://www.mathsisfun.com/percentage.html",
            _ => null
        };
    }
}
