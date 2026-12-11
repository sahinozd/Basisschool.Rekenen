# Basisschool Rekenen voor Windows 11

[![Ko-fi](https://img.shields.io/badge/Support%20me%20on-Ko--fi-FF5E5B?logo=ko-fi&logoColor=white)](https://ko-fi.com/sahinozd)

Dit is de nieuwe Windows 11-versie van Basisschool Rekenen. Kies groep 3 t/m 8,
een stap en een onderwerp. Het spel werkt zonder tijdslimiet: kinderen kunnen
antwoorden opnieuw proberen en om een tip vragen. Na elke ronde van tien
opdrachten verdienen ze sterren; na 1, 5 en 20 rondes volgt een oefeninsigne.

De oefeningen omvatten onder meer hoofdrekenen, plaatswaarde, een gekozen tafel
oefenen, delen met rest, schriftelijk rekenen, klokkijken, kalender, munten,
gepast betalen, geldsommen, kommagetallen, maten, breuken en procenten.
Bij schriftelijk vermenigvuldigen staan de getallen en antwoordvakken onder
elkaar, met optionele tussenproducten. Andere schriftelijke opdrachten bieden
een optioneel kladblok. Staartdelingen tonen de deler en het deeltal met aparte
vakjes voor het antwoord, de rest en uitgelijnde optionele tussenstappen.
Geld herkennen gebeurt door de juiste afbeelding te kiezen; bij geld tellen
vul je het totaal in. Gepast betalen kan met verschillende geldige combinaties
van de oorspronkelijke munten en biljetten. Tik op een gekozen afbeelding om
die weer weg te halen. Bij breuken zijn er aparte vakjes voor teller en noemer,
en waar nodig voor helen; bij gelijknamig maken zijn er twee breuken. Sommige
kalenderopdrachten vragen om meerdere antwoorden aan te vinken.
De oorspronkelijke achtergronden zijn lokaal met AI vergroot: het beginscherm
gebruikt het telraam en opdrachten tonen de bijbehorende afbeelding. Het model
schat details en kan kleine tekst en cijfers veranderen; de originele bestanden
blijven behouden. Voor geld is een nieuwe achtergrond met munten gemaakt.
Op kleinere vensters
schikken de knoppen zich opnieuw; scrol om alle onderdelen te bereiken.

De munten gebruiken afbeeldingen van 540 × 540 pixels van de gemeenschappelijke zijde,
afkomstig van de Europese Centrale Bank. Bronvermelding en bewerkingen staan
in `BasisschoolRekenen.WinUI\Assets\Geld\BRONNEN.txt` en in de publicatiemap.
De biljetten zijn officiële ECB-voorbeelden met de markering "specimen".
Hun resolutie is beperkt tot 72 dpi volgens de ECB-regels voor digitale
reproducties; ze zijn daarom niet in hoge resolutie beschikbaar.

Een kort, zacht geluid begeleidt goede en foute antwoorden. Met **Geluid**
bovenaan kan het geluid tijdens het spelen uit of aan; deze keuze geldt voor
de huidige sessie. De geschreven terugkoppeling blijft altijd zichtbaar.

De vorm en inhoud zijn opnieuw opgebouwd en zijn geen exacte kopie van het
telefoonspel. Anders dan op de telefoon mag een kind een fout antwoord
opnieuw proberen. Analoge kloktijden kun je invullen met de vakjes bij woorden
zoals "over" en "half", of typen met cijfers of in woorden met cijfers,
bijvoorbeeld `03:30` of `half 4`. Via **Taal / Language** op het beginscherm
kies je Nederlands (standaard) of Engels. De keuze wordt apart lokaal opgeslagen;
de taalinstelling van de oude telefoonversie wordt niet geïmporteerd. In de
onderzochte oude broncode is geen opgeslagen oefenvoortgang aangetroffen.
Groepen 7 en 8 waren in de oude versie nog niet uitgewerkt. Hun aanbod is een
eerste aanvulling, geen volledige leerlijn. Laat de inhoud door leerkrachten
beoordelen voordat deze als lesmateriaal wordt ingezet.

De app heeft geen account of internetverbinding nodig. Voortgang staat lokaal in
`%LOCALAPPDATA%\BasisschoolRekenen\progress.json`. Als lezen of opslaan mislukt,
meldt de app dat; onleesbare voortgang wordt niet automatisch overschreven.
De taalkeuze staat afzonderlijk in `%LOCALAPPDATA%\BasisschoolRekenen\language.txt`.
Via **Zo werkt het** is bij elke oefening uitleg met een voorbeeld en een tip
voor de huidige opgave beschikbaar. Sommige uitleg bevat een optionele link
naar Junior Einstein, Breuken.nl of Rekenen.nl. Bij Engels verwijzen de links
naar Engelstalige uitleg van Maths Is Fun of de Europese Centrale Bank.
De websites zijn extern en vereisen internet; sommige bieden ook betaalde
inhoud of accounts aan.

Decimale antwoorden accepteren zowel een punt als een komma; bij delen met rest
en gelijknamige breuken zijn zowel Nederlandse als Engelse woorden toegestaan.
De gebruikte SI-symbolen zijn onder andere `kg`, `g` (gram) en `mg`.

## English

Choose **English** in **Taal / Language** on the home screen. Exercise text,
hints and controls switch to English. Your choice is saved locally, separately
from progress. Optional learning links open English resources. The legacy phone
language setting is not imported; no persisted
exercise progress was found in the inspected phone source.

## Bouwen en testen

Hiervoor zijn Windows, de .NET 11 SDK en de benodigde Windows App SDK-tools nodig.
Voer vanuit deze map uit:

```powershell
dotnet build .\BasisschoolRekenen.WinUI\BasisschoolRekenen.WinUI.csproj -p:Platform=x64
dotnet test .\BasisschoolRekenen.Tests\BasisschoolRekenen.Tests.csproj
```

De oorspronkelijke achtergronden en hun HD-versies worden niet in Git
opgenomen, omdat hun distributierechten niet zijn vastgesteld. Een verse
checkout toont daar de basiskleur; de nieuwe geldachtergrond is wel opgenomen.
Gebruik de oorspronkelijke bestanden alleen met toestemming, of vervang ze
door afbeeldingen waarvoor distributie is toegestaan. Zie
[THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).

Een zelfstandige x64-versie staat in `Publish\win-x64-english-guides`. Start daar
`BasisschoolRekenen.WinUI.exe`; de andere bestanden in die map zijn ook nodig.
Deze lokale publicatiemap wordt niet in Git opgenomen; ze is dus niet aanwezig
in een verse checkout. Dit is een losse build, geen installer of automatisch
bijgewerkte Store-app.
Open [Basisschool.Rekenen.slnx](Basisschool.Rekenen.slnx) in Visual Studio met
de WinUI-workload om beide projecten samen te bekijken.

## Onderwijsbronnen

Groepen helpen bij het vinden van oefeningen, maar zijn geen harde grens voor
een kind. SLO beschrijft leerlijnen meestal per twee groepen en geeft aan dat
onderdelen per lesmethode op een ander moment kunnen worden aangeboden.

- [SLO: kerndoel 27, basisbewerkingen](https://www.slo.nl/thema/meer/tule/rekenen-wiskunde/kerndoel-27/)
- [SLO: kerndoel 33, meten en eenheden](https://www.slo.nl/thema/meer/tule/rekenen-wiskunde/kerndoel-33/)
- [Nationale Onderwijsgids: rekenfeiten per groep](https://www.nationaleonderwijsgids.nl/basisonderwijs/rekenfeiten-per-groep-wat-moet-een-basisschoolleerling-wanneer-beheersen/)

Deze bronnen zijn richtinggevend; de app dekt niet alle kerndoelen.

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
