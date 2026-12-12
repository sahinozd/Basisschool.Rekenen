namespace BasisschoolRekenen_WinUI;

public sealed record ExerciseGuide(string Text, string? Link);

public static class ExerciseGuides
{
    private const string Fractions = "https://wijzeroverdebasisschool.nl/uitleg/breuken";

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
                "https://www.rekenen-oefenen.nl/instruction/rekenen/getallen/basisbewerkingen/optellen/erbijsommen-tm-20/erbijsommen-tot-en-met-20-met-sprong-over-het-tiental"),
            ExerciseKind.Subtract => (
                "Aftrekken is wegnemen. Bij 13 − 4 kun je eerst 3 wegnemen tot 10 en dan nog 1: 9.",
                "Subtraction takes away. For 13 − 4, take 3 away to reach 10, then take 1 more: 9.",
                "https://www.rekenen-oefenen.nl/instruction/rekenen/getallen/basisbewerkingen/aftrekken/erafsommen-tm-20/erafsom-met-het-rekenrek-2"),
            ExerciseKind.AddTens => (
                "Tel eerst de tientallen: 3 tientallen + 2 tientallen = 5 tientallen. Dus 30 + 20 = 50.",
                "Add the tens: 3 tens + 2 tens = 5 tens, so 30 + 20 = 50.",
                "https://www.rekenen-oefenen.nl/instruction/rekenen/getallen/basisbewerkingen/optellen/erbijsommen-tm-100/erbijsommen-tientallen-tot-en-met-100"),
            ExerciseKind.SubtractFromTens => (
                "Tel vanaf het getal dat je aftrekt omhoog. Van 7 naar 10 is 3 en naar 20 is nog 10: 20 − 7 = 13.",
                "Count up from the number you subtract. From 7 to 10 is 3, then 10 more to 20: 20 − 7 = 13.",
                "https://www.rekenen-oefenen.nl/instruction/rekenen/getallen/basisbewerkingen/aftrekken/erafsommen-tm-20/erafsom-met-het-rekenrek-2"),
            ExerciseKind.PlaceValue => (
                "Elk cijfer heeft een plaatswaarde. In 342 zijn er 3 honderdtallen, 4 tientallen en 2 eenheden: 300 + 40 + 2.",
                "Each digit has a place value. In 342 there are 3 hundreds, 4 tens and 2 ones: 300 + 40 + 2.", null),
            ExerciseKind.WordProblem => (
                "Lees rustig wat je weet en wat je moet uitrekenen. Bedenk welke bewerking past en of je meer dan één stap nodig hebt. Controleer of je antwoord bij het verhaal past.",
                "Read what you know and what you need to find. Choose the appropriate operation and decide whether you need more than one step. Check that your answer fits the story.",
                "https://wijzeroverdebasisschool.nl/uitleg/redactiesommen#stappenplan"),
            ExerciseKind.Clock => (
                "De korte wijzer wijst het uur aan en de lange wijzer de minuten. Een halve ronde is 30 minuten; half 4 is 03:30.",
                "The short hand shows the hour and the long hand the minutes. Half a turn is 30 minutes; half past 3 is 03:30.",
                null),
            ExerciseKind.DigitalClock => (
                "Lees eerst het uur en daarna de minuten. 15:30 is half vier in de middag; zoek de klok met de lange wijzer op de 6.",
                "Read the hour and then the minutes. 15:30 is half past three; find the clock with its long hand on 6.",
                null),
            ExerciseKind.Calendar => (
                "Een week heeft 7 dagen en een jaar 12 maanden. Een schrikkeljaar heeft 366 dagen. Bereken verstreken tijd door van begintijd tot eindtijd te tellen; haal een pauze er zo nodig af. Voor een eindtijd tel je de tijd bij de begintijd op. Na 23:59 begint een nieuwe dag.",
                "A week has 7 days and a year has 12 months. A leap year has 366 days. Find elapsed time by counting from the start to the end and subtracting any break. To find an end time, add the duration to the start time. A new day starts after 23:59.",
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
                "https://www.rekenen-oefenen.nl/instruction/rekenen/getallen/basisbewerkingen/vermenigvuldigen/wat-is-vermenigvuldigen"),
            ExerciseKind.MultiplyTens => (
                "Reken eerst met de cijfers zonder nullen. Bij 4 × 30 is 4 × 3 = 12; 30 is tien keer zo groot als 3, dus het antwoord is 120.",
                "First multiply without the zero. For 4 × 30, 4 × 3 = 12; 30 is ten times 3, so the answer is 120.",
                "https://www.rekenen-oefenen.nl/instruction/rekenen/getallen/basisbewerkingen/vermenigvuldigen/wat-is-vermenigvuldigen"),
            ExerciseKind.Divide => (
                "Delen is eerlijk verdelen of kijken hoeveel groepjes passen. 12 ÷ 3 = 4, want 3 × 4 = 12.",
                "Division shares equally or counts groups. 12 ÷ 3 = 4, because 3 × 4 = 12.",
                "https://www.rekenen-oefenen.nl/instruction/rekenen/getallen/basisbewerkingen/delen/wat-is-delen"),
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
                kind == ExerciseKind.LongDivision ? LongDivision :
                    "https://www.rekenen-oefenen.nl/instruction/rekenen/getallen/basisbewerkingen/delen/groepjes-maken-met-rest"),
            ExerciseKind.MoneyMath => (
                "Tel de prijzen bij elkaar op en trek ze af van het bedrag dat je hebt. Bijvoorbeeld € 5,00 − (€ 1,25 + € 2,50) = € 1,25.",
                "Add the prices and subtract them from the money you have. For example, €5.00 − (€1.25 + €2.50) = €1.25.", null),
            ExerciseKind.DecimalAdd or ExerciseKind.DecimalSubtract => (
                "Zet de komma's onder elkaar, zodat tienden en honderdsten op de juiste plek staan. Reken dan van rechts naar links.",
                "Line up the decimal points so tenths and hundredths are in the right columns. Calculate from right to left.",
                null),
            ExerciseKind.DecimalMultiply => (
                "Bij keer 10 wordt ieder cijfer tien keer zoveel waard: 2,4 × 10 = 24. Bij 2,4 × 3 kun je 24 tienden keer 3 rekenen: 72 tienden = 7,2.",
                "Multiplying by 10 makes each digit worth ten times as much: 2.4 × 10 = 24. For 2.4 × 3, multiply 24 tenths by 3: 72 tenths = 7.2.",
                null),
            ExerciseKind.DecimalDivide => (
                "Bij delen door 10 wordt ieder cijfer tien keer zo weinig waard: 2,4 ÷ 10 = 0,24. Bij 7,2 ÷ 3 deel je 72 tienden door 3: 24 tienden = 2,4.",
                "Dividing by 10 makes each digit worth one tenth as much: 2.4 ÷ 10 = 0.24. For 7.2 ÷ 3, divide 72 tenths by 3: 24 tenths = 2.4.",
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
                "Tel gewichten in dezelfde maat bij elkaar op: 2 kg + 3 kg = 5 kg. De symbolen zijn kg voor kilogram, g voor gram en mg voor milligram. 1 kg = 1.000 g en 1 g = 1.000 mg.",
                "Add weights in the same unit: 2 kg + 3 kg = 5 kg. The symbols are kg for kilogram, g for gram and mg for milligram. 1 kg = 1,000 g and 1 g = 1,000 mg.",
                null),
            ExerciseKind.DecimalToFraction => (
                "Het eerste cijfer na de komma zijn tienden en het tweede zijn honderdsten: 0,3 = 3/10 en 0,23 = 23/100. Je mag een gelijkwaardige breuk invullen.",
                "The first decimal place is tenths and the second is hundredths: 0.3 = 3/10 and 0.23 = 23/100. You may enter an equivalent fraction.",
                "https://www.rekenen-oefenen.nl/instruction/rekenen/verhoudingen/procenten/relatie-tussen-breuken-procenten-en-kommagetallen/van-kommagetal-naar-breuk"),
            ExerciseKind.WholeToFraction => (
                "Een hele bestaat uit evenveel delen als de noemer: 1 = 4/4. Dus 2 helen met noemer 4 zijn 8/4. Vul alleen teller en noemer in.",
                "One whole has as many parts as the denominator: 1 = 4/4. So 2 wholes with denominator 4 are 8/4. Enter numerator and denominator only.",
                Fractions),
            ExerciseKind.SimplifyFraction => (
                "Deel de teller en noemer door hetzelfde getal. Bijvoorbeeld 6/8 = 3/4. Ga door totdat ze niet meer door hetzelfde getal groter dan 1 kunnen.",
                "Divide the numerator and denominator by the same number. For example, 6/8 = 3/4. Continue until no common divisor greater than 1 remains.",
                "https://www.rekenen-oefenen.nl/instruction/rekenen/verhoudingen/breuken/breuken-vereenvoudigen"),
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
                "https://www.rekenen-oefenen.nl/instruction/rekenen/verhoudingen/breuken/breuken-gelijknamig-maken/hoe-maak-je-een-breuk-gelijknamig"),
            ExerciseKind.FractionMath => (
                "Bij optellen en aftrekken maak je eerst de noemers gelijk. Bij vermenigvuldigen doe je teller × teller en noemer × noemer. Bij delen vermenigvuldig je met de omgekeerde tweede breuk.",
                "For addition and subtraction, first make the denominators equal. To multiply, multiply numerators and denominators. To divide, multiply by the reciprocal of the second fraction.",
                Fractions),
            ExerciseKind.Percent => ("Procent betekent per honderd: 25% = 25/100 = 1/4. Een kwart van 100 is 25.",
                "Percent means per hundred: 25% = 25/100 = 1/4. One quarter of 100 is 25.", null),
            ExerciseKind.NumberLine => (
                "Op een getallenlijn staan de getallen op volgorde. Kijk hoeveel elke even grote stap waard is en tel verder.",
                "Numbers are in order on a number line. Find the value of each equal step and count along.",
                "https://wijzeroverdebasisschool.nl/uitleg/getallenlijn-maken"),
            ExerciseKind.CompareOrder => (
                "Vergelijk eerst de grootste plaatswaarde. Zet de getallen daarna van klein naar groot, of zoek het gevraagde getal.",
                "Compare the largest place value first. Then order the numbers or find the requested number.",
                "https://wijzeroverdebasisschool.nl/uitleg/getallenlijn-maken"),
            ExerciseKind.Shapes => (
                "Kijk naar de eigenschappen van een vorm: een driehoek heeft drie zijden en een vierkant vier even lange zijden.",
                "Look at the properties of a shape: a triangle has three sides and a square has four equal sides.",
                "https://wikikids.nl/Meetkunde"),
            ExerciseKind.Symmetry => (
                "Bij spiegelsymmetrie passen beide helften precies op elkaar als je langs de spiegelas vouwt.",
                "With reflection symmetry, the two halves match exactly when folded along the mirror line.",
                "https://wikikids.nl/Symmetrie"),
            ExerciseKind.PracticalMeasure => (
                "Meet vanaf de nulstreep. Begint het voorwerp niet bij nul, trek dan de beginstand van de eindstand af.",
                "Measure from the zero mark. If the object does not start at zero, subtract its start from its end.",
                "https://wijzeroverdebasisschool.nl/uitleg/meten"),
            ExerciseKind.Perimeter => (
                "De omtrek is de lengte rondom een figuur. Tel alle zijden op: een rechthoek van 3 bij 2 cm heeft omtrek 10 cm.",
                "Perimeter is the distance around a shape. Add all sides: a 3 by 2 cm rectangle has perimeter 10 cm.",
                "https://wijzeroverdebasisschool.nl/uitleg/omtrek-berekenen"),
            ExerciseKind.Area => (
                "Oppervlakte is hoeveel ruimte een vlak inneemt. Bij een rechthoek reken je lengte × breedte; gebruik vierkante eenheden.",
                "Area is the space inside a flat shape. For a rectangle multiply length by width and use square units.",
                "https://wijzeroverdebasisschool.nl/uitleg/oppervlakte-berekenen"),
            ExerciseKind.Volume => (
                "Inhoud vertelt hoeveel ergens in past. 1 liter is 1.000 milliliter en 1 kubieke decimeter is 1 liter.",
                "Capacity tells you how much fits inside. One litre is 1,000 millilitres and one cubic decimetre is one litre.",
                "https://wijzeroverdebasisschool.nl/uitleg/inhoud-berekenen"),
            ExerciseKind.Temperature => (
                "De thermometer meet temperatuur in graden Celsius (°C). Onder nul zijn de getallen negatief: −3 °C is kouder dan 2 °C.",
                "A thermometer measures temperature in degrees Celsius (°C). Below zero, numbers are negative: −3 °C is colder than 2 °C.",
                "https://wikikids.nl/Thermometer"),
            ExerciseKind.MapsScale => (
                "Bekijk de legenda of schaallijn. Een schaal van 1 cm op de kaart voor 2 km in werkelijkheid betekent: 3 cm is 6 km.",
                "Read the key or scale. If 1 cm on a map represents 2 km, then 3 cm represents 6 km.",
                "https://wijzeroverdebasisschool.nl/uitleg/schaal-berekenen"),
            ExerciseKind.Ratios => (
                "In een verhoudingstabel verandert elke rij met dezelfde factor. Verdubbel je het aantal, dan verdubbel je ook de bijbehorende hoeveelheid.",
                "In a ratio table both quantities change by the same factor. If one doubles, the corresponding amount doubles too.",
                "https://wijzeroverdebasisschool.nl/uitleg/verhoudingstabellen"),
            ExerciseKind.Speed => (
                "Snelheid geeft afstand per tijd aan. Bij constante snelheid geldt: afstand = snelheid × tijd en snelheid = afstand ÷ tijd.",
                "Speed is distance per unit of time. At constant speed: distance = speed × time and speed = distance ÷ time.",
                "https://nl.wikipedia.org/wiki/Snelheid"),
            ExerciseKind.Graphs => (
                "Lees de titel, de labels en de schaal. Vergelijk daarna de waarden of reken het gevraagde verschil uit.",
                "Read the title, labels and scale. Then compare the values or calculate the requested difference.",
                "https://wijzeroverdebasisschool.nl/uitleg/grafieken-tabellen"),
            ExerciseKind.Budget => (
                "Een budget is het bedrag dat je kunt uitgeven. Tel de kosten op en vergelijk ze met het budget; wat overblijft kun je sparen.",
                "A budget is the amount you can spend. Add the costs and compare them with the budget; you can save what remains.",
                "https://www.nibud.nl/onderwerpen/kinderen-en-jongeren/zakgeld-en-kleedgeld/"),
            ExerciseKind.CriticalReasoning => (
                "Lees de bewering en kijk welke gegevens je hebt. Reken na en controleer of de conclusie echt uit die gegevens volgt.",
                "Read the claim and identify the information given. Calculate and check whether the conclusion really follows.",
                "https://wijzeroverdebasisschool.nl/uitleg/redactiesommen#stappenplan"),
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
        link ??= kind switch
        {
            ExerciseKind.PlaceValue =>
                "https://www.rekenen-oefenen.nl/instruction/rekenen/getallen/getallen-en-getalrelaties/getalbegrip/de-opbouw-van-getallen",
            ExerciseKind.Clock =>
                "https://www.rekenen-oefenen.nl/instruction/rekenen/meten-en-meetkunde/tijd/klokkijken/de-analoge-klok/de-analoge-klok",
            ExerciseKind.DigitalClock =>
                "https://www.rekenen-oefenen.nl/instruction/rekenen/meten-en-meetkunde/tijd/klokkijken/de-digitale-klok/de-digitale-klok",
            ExerciseKind.Calendar =>
                "https://www.rekenen-oefenen.nl/instruction/rekenen/meten-en-meetkunde/tijd/kalender/verkenning-van-de-kalender/wat-is-een-kalender",
            ExerciseKind.CoinValue or ExerciseKind.CoinTotal =>
                "https://www.rekenen-oefenen.nl/instruction/rekenen/meten-en-meetkunde/geld/kennis-van-geld/hoeveel-geld-is-het-samen-briefjes-en-munten",
            ExerciseKind.Pay =>
                "https://www.rekenen-oefenen.nl/instruction/rekenen/meten-en-meetkunde/geld/rekenen-met-geld/gepast-betalen",
            ExerciseKind.MoneyMath =>
                "https://www.rekenen-oefenen.nl/instruction/rekenen/meten-en-meetkunde/geld/rekenen-met-geld/geldbedragen-aftrekken/hoeveel-geld-krijg-je-terug-2",
            ExerciseKind.WrittenAdd =>
                "https://www.rekenen-oefenen.nl/instruction/rekenen/getallen/basisbewerkingen/optellen/erbijsommen-tm-100/cijferend-optellen-tm-100/wat-is-cijferend-rekenen",
            ExerciseKind.WrittenSubtract => "https://wijzeroverdebasisschool.nl/uitleg/cijferend-aftrekken",
            ExerciseKind.WrittenMultiply =>
                "https://www.rekenen-oefenen.nl/instruction/rekenen/getallen/basisbewerkingen/vermenigvuldigen/cijferend-vermenigvuldigen/wat-is-cijferend-vermenigvuldigen",
            ExerciseKind.Length =>
                "https://www.rekenen-oefenen.nl/instruction/rekenen/meten-en-meetkunde/meten/meten/metriek-stelsel-voor-lengtematen",
            ExerciseKind.Weight =>
                "https://www.rekenen-oefenen.nl/instruction/rekenen/meten-en-meetkunde/meten/wegen/metriek-stelsel-voor-gewichtsmaten",
            ExerciseKind.DecimalDivide =>
                "https://wijzeroverdebasisschool.nl/uitleg/kommagetallen-delen#hoe-delen",
            ExerciseKind.DecimalMultiply =>
                "https://www.rekenen-oefenen.nl/instruction/rekenen/verhoudingen/kommagetallen/kommagetallen-vermenigvuldigen/kommagetallen-vermenigvuldigen-met-een-heel-getal",
            ExerciseKind.DecimalRound =>
                "https://www.rekenen-oefenen.nl/instruction/rekenen/verhoudingen/kommagetallen/kommagetallen-afronden/kommagetallen-afronden",
            ExerciseKind.DecimalAdd => "https://wijzeroverdebasisschool.nl/uitleg/kommagetallen-optellen",
            ExerciseKind.DecimalSubtract => "https://wijzeroverdebasisschool.nl/uitleg/kommagetallen-minsommen",
            ExerciseKind.Percent =>
                "https://www.rekenen-oefenen.nl/instruction/rekenen/verhoudingen/procenten/kennismaken-met-procenten",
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
            ExerciseKind.WordProblem => "https://www.mathsisfun.com/algebra/word-questions-solving.html",
            ExerciseKind.Clock or ExerciseKind.DigitalClock => "https://www.mathsisfun.com/time-clocks.html",
            ExerciseKind.Calendar => "https://www.mathsisfun.com/measure/day-week-month-year.html",
            ExerciseKind.CoinValue => "https://www.ecb.europa.eu/euro/coins/html/index.en.html",
            ExerciseKind.CoinTotal or ExerciseKind.Pay => "https://www.mathsisfun.com/adding-decimals.html",
            ExerciseKind.MoneyMath => "https://www.mathsisfun.com/subtracting-decimals.html",
            ExerciseKind.Tables => "https://www.mathsisfun.com/tables.html",
            ExerciseKind.Multiply => "https://www.mathsisfun.com/numbers/multiply-addition-repeat.html",
            ExerciseKind.MultiplyTens => "https://www.mathsisfun.com/numbers/multiply-by-ten-hundred.html",
            ExerciseKind.Divide => "https://www.mathsisfun.com/numbers/division.html",
            ExerciseKind.WrittenAdd => "https://www.mathsisfun.com/numbers/addition-column.html",
            ExerciseKind.WrittenSubtract => "https://www.mathsisfun.com/numbers/subtraction-regrouping.html",
            ExerciseKind.WrittenMultiply => "https://www.mathsisfun.com/numbers/multiplication-long.html",
            ExerciseKind.Remainder => "https://www.mathsisfun.com/numbers/division-remainder.html",
            ExerciseKind.LongDivision => "https://www.mathsisfun.com/long_division2.html",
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
            ExerciseKind.FractionMath => "https://www.mathsisfun.com/fractions.html",
            ExerciseKind.Percent => "https://www.mathsisfun.com/percentage.html",
            ExerciseKind.NumberLine or ExerciseKind.CompareOrder => "https://www.mathsisfun.com/number-line.html",
            ExerciseKind.Shapes => "https://www.mathsisfun.com/geometry/plane-geometry.html",
            ExerciseKind.Symmetry => "https://www.mathsisfun.com/geometry/symmetry.html",
            ExerciseKind.PracticalMeasure => "https://www.mathsisfun.com/measure/metric-length.html",
            ExerciseKind.Perimeter => "https://www.mathsisfun.com/geometry/perimeter.html",
            ExerciseKind.Area => "https://www.mathsisfun.com/geometry/area.html",
            ExerciseKind.Volume => "https://www.mathsisfun.com/measure/metric-volume.html",
            ExerciseKind.Temperature => "https://www.mathsisfun.com/measure/thermometer.html",
            ExerciseKind.MapsScale or ExerciseKind.Ratios => "https://www.mathsisfun.com/numbers/ratio.html",
            ExerciseKind.Speed => "https://www.mathsisfun.com/measure/speed-velocity.html",
            ExerciseKind.Graphs => "https://www.mathsisfun.com/data/bar-graphs.html",
            ExerciseKind.Budget => "https://www.mathsisfun.com/money/budget.html",
            ExerciseKind.CriticalReasoning => "https://www.mathsisfun.com/algebra/word-questions-solving.html",
            _ => null
        };
    }
}
