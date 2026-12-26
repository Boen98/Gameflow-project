public static class Simulatie
{
    /// <summary>
    /// Berekent de vraag op basis van de basisvraag, het marketingbudget en het gekozen prijsniveau.
    /// </summary>
    /// <param name="basisvraag">Het verwachte aantal gasten bij de normale prijs, vóór marketing.</param>
    /// <param name="marketingbudget">Het marketingbudget van deze ronde in euro's.</param>
    /// <param name="relatieveMenuprijs">De gekozen prijs als fractie van de normale menuprijs: 0,80, 1,00 of 1,20.</param>
    public static int BerekenVraag(int basisvraag, decimal marketingbudget, decimal relatieveMenuprijs)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(basisvraag);
        ArgumentOutOfRangeException.ThrowIfNegative(marketingbudget);

        var (prijsfactor, _) = BepaalPrijseffecten(relatieveMenuprijs);

        // De vragenlijst heeft geen kanaalkeuze. Gebruik daarom de neutrale bereikfactor van 1,00.
        decimal marketingfactor = 1m + Math.Min(marketingbudget / SimulatieConstanten.MarketingBudgetschaal,
            SimulatieConstanten.MaximaleMarketingtoename);

        // Rond pas af nadat de marketingfactor en de prijsfactor zijn toegepast.
        return (int)Math.Round(basisvraag * marketingfactor * prijsfactor, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Zet de gekozen personeelsbezetting om in de gastencapaciteit en loonkosten voor deze ronde.
    /// </summary>
    public static (int Capaciteit, decimal Personeelskosten) BerekenPersoneel(
        int aantalMedewerkers, int capaciteitPerMedewerker)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(aantalMedewerkers);
        ArgumentOutOfRangeException.ThrowIfNegative(capaciteitPerMedewerker);

        // De capaciteit per medewerker komt uit het restauranttype. Het loon is voor elk type gelijk.
        int capaciteit = checked(aantalMedewerkers * capaciteitPerMedewerker);
        decimal personeelskosten = aantalMedewerkers * SimulatieConstanten.LoonPerMedewerkerPerRonde;

        return (capaciteit, personeelskosten);
    }

    /// <summary>
    /// Berekent het aantal gasten dat het restaurant kan bedienen en de bezettingsgraad voor de ronde.
    /// </summary>
    public static (int Gasten, decimal Bezetting) BerekenBezetting(int vraag, int capaciteit)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(vraag);
        ArgumentOutOfRangeException.ThrowIfNegative(capaciteit);

        // Bij meer vraag dan beschikbare plaatsen bepaalt de capaciteit hoeveel gasten we bedienen.
        int gasten = Math.Min(vraag, capaciteit);

        // De bezetting is een fractie van 0 tot 1. Zonder capaciteit is ze 0.
        decimal bezetting = capaciteit == 0 ? 0m : (decimal)gasten / capaciteit;

        return (gasten, bezetting);
    }

    /// <summary>
    /// Berekent de omzet, kosten, winst en de nieuwe kasstand voor één ronde.
    /// </summary>
    public static (decimal Omzet, decimal Kosten, decimal Winst, decimal Cash) BerekenFinancien(
        int gasten, decimal menuprijs, decimal kostprijs, decimal personeelskosten, decimal budgetkosten, decimal vorigeCash)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(gasten);
        ArgumentOutOfRangeException.ThrowIfNegative(menuprijs);
        ArgumentOutOfRangeException.ThrowIfNegative(kostprijs);
        ArgumentOutOfRangeException.ThrowIfNegative(personeelskosten);
        ArgumentOutOfRangeException.ThrowIfNegative(budgetkosten);

        decimal omzet = gasten * menuprijs;
        // De kostprijs geldt per bediende gast. Budgetkosten omvatten marketing en de overige budgetuitgaven.
        decimal kosten = gasten * kostprijs + personeelskosten + budgetkosten;
        decimal winst = omzet - kosten;

        // Een verlies verlaagt de kas en kan tot een negatief kassaldo leiden.
        decimal cash = vorigeCash + winst;

        return (omzet, kosten, winst, cash);
    }

    /// <summary>
    /// Werkt de klanttevredenheid bij op basis van prijs, kwaliteit en het bediende deel van de vraag.
    /// </summary>
    public static decimal BerekenTevredenheid(
        decimal vorigeTevredenheid, int vraag, int gasten, decimal relatieveMenuprijs, decimal kwaliteitsbudget)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(vraag);
        ArgumentOutOfRangeException.ThrowIfNegative(gasten);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(gasten, vraag);
        ArgumentOutOfRangeException.ThrowIfNegative(kwaliteitsbudget);

        var (_, prijsbonus) = BepaalPrijseffecten(relatieveMenuprijs);
        decimal kwaliteitsbonus = kwaliteitsbudget / SimulatieConstanten.KwaliteitsbudgetPerPunt;

        // De service hangt af van het deel van de vraag dat we bedienen. Bij nul vraag geldt een bedieningsgraad van 100%.
        decimal bedieningsgraad = vraag == 0 ? 1m : (decimal)gasten / vraag;
        decimal servicebonus = bedieningsgraad >= SimulatieConstanten.ServiceDrempel
            ? SimulatieConstanten.GoedeServicebonus
            : -SimulatieConstanten.ServiceStraffactor * (1m - bedieningsgraad);

        // Tel de effecten op bij de vorige stand en rond pas na het begrenzen af op één decimaal.
        decimal tevredenheid = vorigeTevredenheid + prijsbonus + kwaliteitsbonus + servicebonus;
        return Math.Round(Math.Clamp(tevredenheid, 0m, SimulatieConstanten.MaximaleTevredenheid),
            1, MidpointRounding.AwayFromZero);
    }

    private static (decimal Vraagfactor, decimal Tevredenheidsbonus) BepaalPrijseffecten(decimal relatieveMenuprijs) =>
        relatieveMenuprijs switch
        {
            SimulatieConstanten.LageMenuprijs => (SimulatieConstanten.LagePrijsVraagfactor, SimulatieConstanten.LagePrijsbonus),
            SimulatieConstanten.NormaleMenuprijs => (SimulatieConstanten.NormalePrijsVraagfactor, 0m),
            SimulatieConstanten.HogeMenuprijs => (SimulatieConstanten.HogePrijsVraagfactor, SimulatieConstanten.HogePrijsbonus),
            _ => throw new ArgumentOutOfRangeException(nameof(relatieveMenuprijs), "Kies 80%, 100% of 120% van de normale menuprijs.")
        };
}
