internal static class SimulatieConstanten
{
    // De drie prijsniveaus en hun effecten op de vraag komen uit §6.1 van het spelontwerp.
    public const decimal LageMenuprijs = 0.80m;
    public const decimal NormaleMenuprijs = 1.00m;
    public const decimal HogeMenuprijs = 1.20m;

    public const decimal LagePrijsVraagfactor = 1.30m;
    public const decimal NormalePrijsVraagfactor = 1.00m;
    public const decimal HogePrijsVraagfactor = 0.70m;

    // Bij bereikfactor 1,00 levert elke euro 10 bereik op. Daarom is 10.000 bereik gelijk aan € 1.000 budget.
    public const decimal MarketingBudgetschaal = 1_000m;
    public const decimal MaximaleMarketingtoename = 0.25m;

    // Volgens §2 van het spelontwerp kost elke medewerker € 100 per ronde.
    public const decimal LoonPerMedewerkerPerRonde = 100m;

    // In de standaardronde werken drie medewerkers.
    public const int StandaardAantalMedewerkers = 3;

    // Basisvraag en inkoopprijs per gast uit §2 van het spelontwerp.
    public const int FastfoodBasisvraag = 90;
    public const decimal FastfoodKostprijs = 4m;
    public const int CafeBasisvraag = 75;
    public const decimal CafeKostprijs = 3m;
    public const int BistroBasisvraag = 60;
    public const decimal BistroKostprijs = 8m;
    public const int LuxeRestaurantBasisvraag = 40;
    public const decimal LuxeRestaurantKostprijs = 15m;
    public const int FoodtruckBasisvraag = 65;
    public const decimal FoodtruckKostprijs = 5m;

    // Voorlopig wordt het inkoopoverschot omgezet in de kwaliteitsstappen van € 0, € 50 en € 100.
    public const decimal KwaliteitsbudgetStap = 50m;
    public const decimal MaximaalKwaliteitsbudget = 100m;

    // Voorlopige duurzaamheidsregel: € 100 per punt op een schaal van 0 tot 100.
    public const decimal DuurzaamheidsbudgetPerPunt = 100m;
    public const decimal MaximaleDuurzaamheid = 100m;

    // Volgens §6.2 telt elke € 20 kwaliteitsbudget als één punt klanttevredenheid.
    public const decimal KwaliteitsbudgetPerPunt = 20m;
    public const decimal LagePrijsbonus = 3m;
    public const decimal HogePrijsbonus = -3m;

    // Vanaf 95% bediende vraag geldt een vaste bonus. Daaronder groeit de straf met de gemiste vraag.
    public const decimal ServiceDrempel = 0.95m;
    public const decimal GoedeServicebonus = 5m;
    public const decimal ServiceStraffactor = 15m;
    public const decimal MaximaleTevredenheid = 100m;
}
