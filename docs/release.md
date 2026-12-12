# Publiceren voor Windows

## GitHub-download

De workflow **Windows release** draait handmatig of bij een tag die begint met
`v`. Hij test het project en maakt een zelfstandige Windows x64-ZIP als
workflowartifact. Bij een tag voegt hij de ZIP ook toe aan een GitHub Release.
Voor het maken van de release moet GitHub Actions schrijfrechten voor repository
contents hebben. Een handmatige run publiceert geen release.

Pak de volledige ZIP uit en start `BasisschoolRekenen.WinUI.exe`. De EXE heeft
de overige bestanden in de map nodig; het is geen enkele zelfstandige EXE of
installer. Deze download is niet ondertekend en kan een Windows SmartScreen-
waarschuwing geven. Hij wordt niet automatisch bijgewerkt. Dit is een x64-build.

## Microsoft Store

1. Maak een ontwikkelaarsaccount aan in Partner Center en reserveer de appnaam.
2. Zoek bij de app de **package identity name**, **publisher** (exact, inclusief
   `CN=`) en de gewenste **publisher display name** op. Dit zijn geen
   certificaatwachtwoorden; plaats nooit wachtwoorden of privésleutels in de code.
3. Start de workflow **Microsoft Store package** handmatig met die drie waarden
   en een pakketversie zoals `1.0.0.0`. Voor Store-pakketten is het laatste
   versiedeel `0`; verhoog de versie bij volgende indieningen.
4. Download het MSIX-workflowartifact en controleer de identiteit en versie.
   Het pakket is niet ondertekend voor rechtstreekse installatie; de Store
   ondertekent het na succesvolle indiening. De workflow dient niets automatisch
   in en publiceert niets zonder actie in Partner Center.
5. Maak de Store-vermelding, vul categorie, prijs, markten, leeftijdsvragen en
   overige verplichte gegevens in, upload de screenshots en het MSIX-pakket,
   en dien het in voor certificering. Het pakket en de vermelding moeten nog
   door Partner Center worden gevalideerd; een lokale build is geen garantie
   op goedkeuring. Gebruik de concepttekst in het
   [Nederlands](store-listing.nl.md) of [Engels](store-listing.en.md) als basis.
   De bijbehorende screenshots staan in [de Nederlandse map](store-screenshots)
   en [de Engelse map](store-screenshots/en).

Voor volledig automatische Store-indiening zijn aanvullende Partner Center- en
Microsoft Entra-instellingen nodig. Microsoft vereist voor de Submission API
onder meer een bestaande app en een eerste indiening inclusief
leeftijdsvragen. Gebruik hiervoor aparte beveiligde secrets; deel geen
clientgeheimen in issues, logs of chat. Zie de
[Submission API-documentatie](https://learn.microsoft.com/en-us/windows/uwp/monetize/create-and-manage-submissions-using-windows-store-services)
en de [Store-submissionchecklist](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/create-app-submission).

## Voor publicatie controleren

- Controleer de gebruiksrechten van alle afbeeldingen en afhankelijkheden,
  inclusief het ECB-materiaal, conform [bronnen](../THIRD_PARTY_NOTICES.md).
- Controleer de screenshots en de Nederlandse en Engelse Store-vermeldingen.
  Maak een privacyverklaring en supportcontact waar toepasselijk en beantwoord
  de Store-vragen overeenkomstig de uiteindelijke gegevensverwerking en
  externe links. De leeftijdsclassificatie wordt in Partner Center bepaald.
- Test de download en het uiteindelijke Store-pakket op een schone Windows
  11-machine en doorloop de Windows App Certification Kit en Partner Center-
  validatie. Onderzoek of ondertekening voor de losse GitHub-download gewenst is.
- Controleer dat de package identity exact overeenkomt met de gereserveerde
  Store-app. Het voorbeeldpakket met een testidentiteit is niet publiceerbaar.
