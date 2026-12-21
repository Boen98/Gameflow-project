## Wat je nodig hebt
1. dotnet --version, zorg dat je 10.x hebt 
2.  Pas de connection string aan in `appsettings.json` naar je eigen server:
3. `dotnet ef database update`

## testen
Swagger staat op `jouwpoort/swagger` 

## Unit Testen
`dotnet test`

## Een volledig restaurantspel spelen

1. Werk de database bij met `dotnet ef database update --project Backend --startup-project Backend` vanuit de hoofdmap.
2. Maak als beheerder een gamesessie met vijf rondes aan. Geef iedere ronde een startmoment en eventueel een marktevent. Deel het sessienummer en de teamcode met de spelers.
3. Kies als speler een restauranttype, hoofddoel en strategie. Vanaf het startmoment kan het team de eerstvolgende ronde spelen. Bereken een prognose en dien de keuzes in.
4. Na ronde vijf verschijnt de eindscore. De ranglijst toont de afgeronde teams. Kortere oefensessies tonen rondescores en een tussenstand.

Als zelfs de minimale uitgaven niet betaalbaar zijn, kan het team verder met twee medewerkers, veertig maaltijden voorraad en zonder extra budgetten. Het tekort blijft zichtbaar in de kas.
