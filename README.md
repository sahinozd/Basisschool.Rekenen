# Basisschool Rekenen voor Windows 11

[![Ko-fi](https://img.shields.io/badge/Support%20me%20on-Ko--fi-FF5E5B?logo=ko-fi&logoColor=white)](https://ko-fi.com/sahinozd)

## Het verhaal achter de app

In 2014 begon ik aan Basisschool Rekenen voor Windows Phone. Ik wilde kinderen
een laagdrempelige manier geven om met rekenen te oefenen, juist wanneer ze
wat extra tijd of uitleg nodig hebben. Een van de mooiste reacties kwam van
een kind dat liet weten hoeveel plezier en hulp het aan de oefeningen had.
Dat persoonlijke bericht is me altijd bijgebleven.

Later begon ik aan een overstap naar Windows 8. Door tijdgebrek is die versie
nooit afgemaakt en heb ik de code uiteindelijk gearchiveerd. Nu krijgt het
project een nieuw leven voor Windows 11, met hulp van AI en GitHub Copilot.
De techniek is vernieuwd en het aanbod is uitgebreid, met hetzelfde doel als
toen: kinderen helpen om met meer vertrouwen te rekenen.

Rekenen is belangrijk, op school én daarbuiten: van klokkijken en boodschappen
doen tot het begrijpen van verhoudingen en gegevens. Het rekenonderwijs is in
de loop der jaren veranderd en er zijn zorgen over de beheersing van
basisvaardigheden. Onderwijsresultaten hebben veel mogelijke oorzaken; deze
app doet geen uitspraak over één verklaring of onderwijsmethode. Mijn eigen
schooltijd kende veel aandacht voor rekenen en wiskunde. Ik hoop dat dit
programma een extra mogelijkheid biedt om die vaardigheden te oefenen,
uitleg op te zoeken en stap voor stap sterker te worden.

Iedere leerling leert anders. Daarom is er geen tijdslimiet en zijn fouten
maken, opnieuw proberen en om een tip vragen onderdeel van het oefenen.
De app is een aanvulling op lessen en begeleiding, geen vervanging van een
leerkracht of een volledige lesmethode. Feedback van kinderen, ouders en
onderwijsprofessionals is van harte welkom.

## Spelen en oefenen

Kies groep 3 t/m 8, een stap en een onderwerp. Oefen zonder tijdslimiet,
probeer antwoorden opnieuw en gebruik **Zo werkt het** voor uitleg en tips.
Na een ronde van tien opdrachten verdien je sterren; na 1, 5 en 20 rondes
volgt een oefeninsigne.

De app bevat onder meer:

- Hoofdrekenen, plaatswaarde, tafels, delen met rest en schriftelijk rekenen.
- Verhaalsommen, klokkijken, kalender, geld, kommagetallen, breuken en procenten.
- Getallenlijnen, vergelijken, vormen, symmetrie en praktisch meten.
- Vanaf groep 5: omtrek, oppervlakte, inhoud, temperatuur en plattegronden.
- Vanaf groep 7: verhoudingen, snelheid, grafieken, budgetteren en kritisch
  redeneren.

Vormen, spiegelopgaven, omtrek, oppervlakte en plattegronden worden met
afbeeldingen of roosters verduidelijkt. Bij schriftelijk rekenen zijn een
kladblok of tussenstappen beschikbaar. De tussenstappen bij staartdelen worden
niet gecontroleerd; ze kunnen op het hele deeltal of per cijfer worden
uitgelijnd.

De moeilijkheid verschilt per groep en stap. Groepen zijn een richtlijn, geen
harde leernorm, en de app dekt niet de volledige leerlijn. Laat de inhoud door
leerkrachten beoordelen voordat deze als lesmateriaal wordt ingezet.

Analoge kloktijden kun je invullen met de vakjes of typen, bijvoorbeeld
`03:30` of `half 4`. Decimale antwoorden accepteren een punt of een komma.

Kies Nederlands of Engels via **Taal / Language**. Met **Geluid** kun je de
geluiden tijdens het spelen aan- of uitzetten; de keuze geldt voor de huidige
sessie. Op kleinere vensters kun je scrollen om alle onderdelen te bereiken.

De app heeft geen account of internetverbinding nodig. Voortgang en taalkeuze
staan lokaal in `%LOCALAPPDATA%\BasisschoolRekenen\progress.json` en
`%LOCALAPPDATA%\BasisschoolRekenen\language.txt`. Als lezen of opslaan mislukt,
meldt de app dat; onleesbare voortgang wordt niet automatisch overschreven.
De optionele links bij uitleg openen externe websites en hebben wel internet
nodig; sommige websites bieden ook betaalde inhoud of accounts aan.

## English

Choose **English** in **Taal / Language** on the home screen. Exercise text,
hints and controls switch to English. Your choice and progress are saved
locally. Optional learning links open external websites.

## Bouwen en testen

Hiervoor zijn Windows, de .NET 11 SDK en de benodigde Windows App SDK-tools nodig.
Voer vanuit deze map uit:

```powershell
dotnet build .\BasisschoolRekenen.WinUI\BasisschoolRekenen.WinUI.csproj -p:Platform=x64
dotnet test .\BasisschoolRekenen.Tests\BasisschoolRekenen.Tests.csproj
```

Voor debuggen in VS Code open je de projectmap als werkruimte, kies je bij
**Run and Debug** de configuratie **Basisschool Rekenen (x64)** en druk je op
F5. Deze configuratie bouwt en start het Windows-programma rechtstreeks; een
start via de DLL met `dotnet` kan een XAML-fout veroorzaken.

De releaseworkflow maakt een zelfstandige Windows x64-versie als ZIP. Pak de
volledige ZIP uit en start `BasisschoolRekenen.WinUI.exe`; de andere bestanden
zijn ook nodig. Deze download is geen installer en werkt zichzelf niet bij.
De Store-workflow maakt daarnaast een afzonderlijk MSIX-pakket voor handmatige
indiening. Zie [release-instructies](docs/release.md) voor de vereiste
Partner Center-gegevens, beperkingen en controles vóór publicatie.
Open [Basisschool.Rekenen.slnx](Basisschool.Rekenen.slnx) in Visual Studio met
de WinUI-workload om beide projecten samen te bekijken.

## Onderwijsbronnen

Groepen helpen bij het vinden van oefeningen, maar zijn geen harde grens voor
een kind. De onderstaande SLO-TULE-uitwerkingen bij de eerdere kerndoelen
geven voorbeelden per twee groepen; onderdelen kunnen per lesmethode op een
ander moment worden aangeboden. De nieuwe kerndoelen voor rekenen en wiskunde
zijn in 2026 wettelijk vastgelegd en beschrijven doelen voor het einde van
het basisonderwijs, niet voor iedere groep afzonderlijk.

- [SLO: nieuwe kerndoelen rekenen en wiskunde](https://www.slo.nl/over-slo/nieuws/@26504/nieuwe-kerndoelen-nederlands-rekenen/)
- [SLO: tussendoelen rekenen-wiskunde per leerjaar](https://www.slo.nl/thema/vakspecifieke-thema/rekenen-wiskunde/leerlijnen/@4587/tussendoelen-rekenen/)
- [SLO TULE: kerndoel 26, getallen en breuken](https://www.slo.nl/thema/meer/tule/rekenen-wiskunde/kerndoel-26/)
- [SLO: kerndoel 27, basisbewerkingen](https://www.slo.nl/thema/meer/tule/rekenen-wiskunde/kerndoel-27/)
- [SLO: kerndoel 29, handig rekenen en toepassen](https://www.slo.nl/thema/meer/tule/rekenen-wiskunde/kerndoel-29/)
- [SLO TULE: kerndoel 30, schriftelijk rekenen](https://www.slo.nl/thema/meer/tule/rekenen-wiskunde/kerndoel-30/)
- [SLO: kerndoel 33, meten en eenheden](https://www.slo.nl/thema/meer/tule/rekenen-wiskunde/kerndoel-33/)
- [Nationale Onderwijsgids: rekenfeiten per groep](https://www.nationaleonderwijsgids.nl/basisonderwijs/rekenfeiten-per-groep-wat-moet-een-basisschoolleerling-wanneer-beheersen/)
- [Redactiesommen.nl: voorbeelden per groep](https://www.redactiesommen.nl/werkbladmaken.php)

Deze bronnen zijn richtinggevend; de opgaven zijn zelf geformuleerd. De
groeps- en stapgrenzen zijn praktische richtlijnen, geen officieel vastgestelde
getalbereiken. De app dekt niet alle kerndoelen.

## Bijdragen

Foutmeldingen, ideeën, verbeteringen aan uitleg en bijdragen aan de code zijn
welkom. Zie [CONTRIBUTING.md](CONTRIBUTING.md) en de
[gedragscode](CODE_OF_CONDUCT.md). Meld beveiligingsproblemen niet publiekelijk;
zie [SECURITY.md](SECURITY.md).

## Licentie en beeldmateriaal

De projectcode is beschikbaar onder de [MIT-licentie](LICENSE). Voor afbeeldingen
en andere materialen van derden kunnen aparte rechten en voorwaarden gelden;
zie [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md). Controleer deze rechten
voordat je bestanden of een build verspreidt.

## ☕ Steunen

Vind je dit project nuttig? Je kunt de maker steunen door
[een kopje koffie aan te bieden](https://ko-fi.com/sahinozd).
