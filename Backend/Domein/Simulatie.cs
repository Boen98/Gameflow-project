public static class Simulatie
{
    /// <summary>
    /// Berekent één ronde en geeft de resultaten en de bijgewerkte restaurantstand terug.
    /// </summary>
    public static (
        int Vraag, int Gasten, decimal Bezetting, decimal Omzet, decimal Kosten, decimal Winst, SimulatieStand NieuweStand)
        BerekenRonde(SimulatieStand vorigeStand, IReadOnlyList<(Beslissing Type, decimal Waarde)> beslissingen)
    {
        var restauranttype = vorigeStand.Restauranttype;
        var bedragen = beslissingen.ToDictionary(keuze => keuze.Type, keuze => keuze.Waarde);

        // De standaardronde gebruikt de normale menuprijs, drie medewerkers en geen extra budgetuitgaven.
        decimal menuprijs = bedragen.GetValueOrDefault(Beslissing.Menuprijs, restauranttype.Prijs);
        decimal marketingbudget = bedragen.GetValueOrDefault(Beslissing.Marketingbudget);
        decimal medewerkers = bedragen.GetValueOrDefault(Beslissing.Personeel, SimulatieConstanten.StandaardAantalMedewerkers);
        if (medewerkers != decimal.Truncate(medewerkers))
        {
            throw new ArgumentException("Personeel moet een heel aantal medewerkers zijn.", nameof(beslissingen));
        }

        decimal duurzaamheidsbudget = bedragen.GetValueOrDefault(Beslissing.Duurzaamheidsbudget);
        decimal investering = bedragen.GetValueOrDefault(Beslissing.Investering);
        ArgumentOutOfRangeException.ThrowIfNegative(duurzaamheidsbudget);
        ArgumentOutOfRangeException.ThrowIfNegative(investering);

        decimal relatieveMenuprijs = BepaalMenuprijsverhouding(menuprijs, restauranttype.Prijs);
        int vraag = BerekenVraag(restauranttype.Vraag, marketingbudget, relatieveMenuprijs);
        var (capaciteit, personeelskosten) = BerekenPersoneel((int)medewerkers, restauranttype.Capaciteit);
        decimal kostprijs = restauranttype.Inkoopprijs;
        ArgumentOutOfRangeException.ThrowIfNegative(kostprijs);
        int maximaalAantalGasten = Math.Min(vraag, capaciteit);
        decimal benodigdeInkoopkosten = maximaalAantalGasten * kostprijs;

        // Zonder inkoopkeuze heeft de standaardronde genoeg ingrediënten voor de gasten die we kunnen bedienen.
        decimal inkoopbudget = bedragen.GetValueOrDefault(Beslissing.Inkoopbudget, benodigdeInkoopkosten);
        ArgumentOutOfRangeException.ThrowIfNegative(inkoopbudget);

        // Bij een tekort kunnen we alleen hele porties inkopen. De bezetting blijft gebaseerd op de totale capaciteit.
        int betaalbareGasten = inkoopbudget < benodigdeInkoopkosten
            ? (int)Math.Floor(inkoopbudget / kostprijs)
            : maximaalAantalGasten;
        var (gasten, bezetting) = BerekenBezetting(betaalbareGasten, capaciteit);

        // Voorlopige kwaliteitsregel: gebruik het bedrag dat overblijft na de ingrediënten voor de hoogst betaalbare kwaliteitsstap.
        decimal budgetVoorKwaliteit = Math.Clamp(inkoopbudget - gasten * kostprijs,
            0m, SimulatieConstanten.MaximaalKwaliteitsbudget);
        decimal kwaliteitsbudget = Math.Floor(budgetVoorKwaliteit / SimulatieConstanten.KwaliteitsbudgetStap)
            * SimulatieConstanten.KwaliteitsbudgetStap;
        decimal tevredenheid = BerekenTevredenheid(vorigeStand.Tevredenheid, vraag, gasten, relatieveMenuprijs, kwaliteitsbudget);

        // BerekenFinancien telt de ingrediënten per gast. Voeg alleen de werkelijk gekozen kwaliteitsstap toe.
        decimal budgetkosten = restauranttype.VasteKosten + marketingbudget + kwaliteitsbudget + duurzaamheidsbudget + investering;
        var (omzet, kosten, winst, cash) = BerekenFinancien(
            gasten, menuprijs, kostprijs, personeelskosten, budgetkosten, vorigeStand.Cash);

        // Voorlopige duurzaamheidsregel: € 100 duurzaamheidsbudget levert één punt op, tot maximaal 100 punten.
        decimal duurzaamheid = Math.Clamp(vorigeStand.Duurzaamheid + duurzaamheidsbudget / SimulatieConstanten.DuurzaamheidsbudgetPerPunt,
            0m, SimulatieConstanten.MaximaleDuurzaamheid);
        var nieuweStand = vorigeStand with
        {
            Cash = cash,
            Tevredenheid = tevredenheid,
            Duurzaamheid = duurzaamheid,
            Capaciteit = capaciteit
        };
        return (vraag, gasten, bezetting, omzet, kosten, winst, nieuweStand);
    }

    /// <summary>
    /// Geeft de drie menuprijzen in euro's op basis van §6 van het spelontwerp.
    /// </summary>
    public static (decimal Laag, decimal Normaal, decimal Hoog) BerekenMenuprijzen(decimal basisprijs)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(basisprijs);

        return (
            Math.Round(basisprijs * SimulatieConstanten.LageMenuprijs, 2, MidpointRounding.AwayFromZero),
            basisprijs,
            Math.Round(basisprijs * SimulatieConstanten.HogeMenuprijs, 2, MidpointRounding.AwayFromZero));
    }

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

    private static decimal BepaalMenuprijsverhouding(decimal menuprijs, decimal basisprijs)
    {
        var prijzen = BerekenMenuprijzen(basisprijs);

        // Vergelijk de bedragen in euro's, zodat afronding op centen het prijsniveau niet verandert.
        return menuprijs switch
        {
            _ when menuprijs == prijzen.Normaal => SimulatieConstanten.NormaleMenuprijs,
            _ when menuprijs == prijzen.Laag => SimulatieConstanten.LageMenuprijs,
            _ when menuprijs == prijzen.Hoog => SimulatieConstanten.HogeMenuprijs,
            _ => throw new ArgumentOutOfRangeException(nameof(menuprijs), "Kies de lage, normale of hoge menuprijs van het restauranttype.")
        };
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

public sealed record SimulatieStand(
    Restauranttype Restauranttype, decimal Cash, decimal Tevredenheid, decimal Duurzaamheid, int Capaciteit);
