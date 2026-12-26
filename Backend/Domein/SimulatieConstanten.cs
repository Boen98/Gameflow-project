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
