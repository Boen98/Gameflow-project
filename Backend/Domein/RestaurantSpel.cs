public enum SpelRestauranttype { Fastfood, Cafe, Bistro, LuxeRestaurant, Foodtruck }
public enum SpelStrategie
{
    LagePrijsHoogVolume, Premiumkwaliteit, Kostenbeheersing, Marketingoffensief, KlantgerichteService,
    VoorzichtigUitbreiden, SnelleUitbreiding, PersoneelBehouden, HogeMarge, Gebalanceerd
}

public enum SpelPrijs { Laag = 80, Normaal = 100, Hoog = 120 }
public enum SpelKanaal { Lokaal, Online, Combinatie }

public sealed record RestaurantProfiel(
    SpelRestauranttype Type, string Naam, int Basisvraag, decimal Prijs, decimal Inkoopprijs,
    int CapaciteitPerMedewerker, decimal VasteKosten, RestaurantScoreBasis ScoreBasis);

public sealed record StrategieProfiel(SpelStrategie Strategie, string Naam, string ControleA, string ControleB);

public sealed record SpelKeuzes(
    SpelPrijs Prijs, int Medewerkers, int Voorraad, int Marketing, SpelKanaal Kanaal, int Training, int Kwaliteit)
{
    public bool IsGeldig =>
        Enum.IsDefined(Prijs) && Enum.IsDefined(Kanaal) && Medewerkers is >= 2 and <= 5 &&
        Voorraad is >= 40 and <= 150 && Marketing is 0 or 100 or 200 &&
        Training is 0 or 50 or 100 && Kwaliteit is 0 or 50 or 100;
}

public sealed record RestaurantStand(decimal Kas, decimal Klanttevredenheid, decimal Personeelstevredenheid, decimal Reputatie)
{
    public static RestaurantStand Begin { get; } = new(2_000m, 70m, 70m, 70m);
}

public sealed record StrategieUitkomst(bool ControleA, bool ControleB);

public sealed record SpelPrognose(
    int Vraag, int Capaciteit, int Verkoop, decimal Basisuitgaven, decimal Kosten, decimal Omzet,
    decimal Marketingbereik, bool Betaalbaar, bool MinimaleUitgavenToegestaan, StrategieUitkomst Strategie);

public sealed record RestaurantRondeUitkomst(SpelPrognose Prognose, RestaurantStand Stand, RondeScoreInvoer ScoreInvoer);

public static class RestaurantSpel
{
    public const decimal PersoneelskostenPerMedewerker = 100m;

    public static IReadOnlyList<RestaurantProfiel> Restaurants { get; } = Array.AsReadOnly<RestaurantProfiel>(
    [
        new(SpelRestauranttype.Fastfood, "Fastfood", 90, 12m, 4m, 30, 200m, ScoreNormen.Fastfood),
        new(SpelRestauranttype.Cafe, "Café", 75, 10m, 3m, 25, 150m, ScoreNormen.Cafe),
        new(SpelRestauranttype.Bistro, "Bistro", 60, 22m, 8m, 20, 300m, ScoreNormen.Bistro),
        new(SpelRestauranttype.LuxeRestaurant, "Luxe restaurant", 40, 45m, 15m, 14, 600m, ScoreNormen.LuxeRestaurant),
        new(SpelRestauranttype.Foodtruck, "Foodtruck", 65, 13m, 5m, 22, 120m, ScoreNormen.Foodtruck)
    ]);

    public static IReadOnlyList<StrategieProfiel> Strategieen { get; } = Array.AsReadOnly<StrategieProfiel>(
    [
        new(SpelStrategie.LagePrijsHoogVolume, "Lage prijs, hoog volume", "Prijs op 80% van normaal",
            "Voorraad minstens 110% en capaciteit minstens 100% van de basisvraag"),
        new(SpelStrategie.Premiumkwaliteit, "Premiumkwaliteit", "Prijs op 120% van normaal", "Kwaliteit minstens € 100"),
        new(SpelStrategie.Kostenbeheersing, "Kostenbeheersing", "Marketing maximaal € 100, training en kwaliteit samen maximaal € 50",
            "Voorraad maximaal 110% van de verwachte vraag"),
        new(SpelStrategie.Marketingoffensief, "Marketingoffensief", "Marketing minstens € 100",
            "Capaciteit dekt de verwachte vraag inclusief marketing"),
        new(SpelStrategie.KlantgerichteService, "Klantgerichte service", "Kwaliteit minstens € 50",
            "Capaciteit en voorraad dekken elk minstens 95% van de verwachte vraag"),
        new(SpelStrategie.VoorzichtigUitbreiden, "Voorzichtig uitbreiden", "Alle uitgaven passen binnen de beschikbare kas",
            "Marketing, training en kwaliteit passen binnen de vorige rondewinst, of € 100 in ronde 1"),
        new(SpelStrategie.SnelleUitbreiding, "Snelle uitbreiding", "Marketing, training en kwaliteit samen minstens € 200",
            "Capaciteit dekt de basisvraag"),
        new(SpelStrategie.PersoneelBehouden, "Personeel behouden", "Training minstens € 50",
            "Verwachte vraag is maximaal 90% van de capaciteit"),
        new(SpelStrategie.HogeMarge, "Hoge marge", "Prijs op of boven normaal",
            "Inkoop, personeel en vaste kosten samen maximaal 85% van de verwachte omzet"),
        new(SpelStrategie.Gebalanceerd, "Gebalanceerd", "Normale prijs",
            "Marketing, training en kwaliteit elk maximaal € 100 en capaciteit minstens 85% van de verwachte vraag")
    ]);

    public static RestaurantProfiel Profiel(SpelRestauranttype type) => Restaurants.Single(profiel => profiel.Type == type);

    public static SpelPrognose MaakPrognose(RestaurantProfiel restaurant, RestaurantStand stand,
        SpelStrategie strategie, SpelKeuzes keuzes, decimal eventfactor, decimal? vorigeWinst)
    {
        if (!keuzes.IsGeldig)
        {
            throw new ArgumentException("Kies waarden binnen de grenzen van het spelontwerp.", nameof(keuzes));
        }

        decimal prijsfactor = keuzes.Prijs switch
        {
            SpelPrijs.Laag => 1.30m,
            SpelPrijs.Hoog => 0.70m,
            _ => 1m
        };
        decimal kanaalfactor = keuzes.Kanaal switch
        {
            SpelKanaal.Online => 1.10m,
            SpelKanaal.Combinatie => 1.05m,
            _ => 1m
        };
        decimal bereik = keuzes.Marketing * 10m * kanaalfactor;
        decimal marketingfactor = 1m + Math.Min(bereik / 10_000m, 0.25m);
        decimal ervaringsfactor = (0.8m + 0.2m * stand.Klanttevredenheid / 70m) *
            (0.8m + 0.2m * stand.Reputatie / 70m);
        // Rond de vraag pas af nadat alle vraagfactoren zijn toegepast.
        int vraag = (int)Math.Round(restaurant.Basisvraag * prijsfactor * marketingfactor * ervaringsfactor * eventfactor,
            MidpointRounding.AwayFromZero);
        int capaciteit = keuzes.Medewerkers * restaurant.CapaciteitPerMedewerker;
        int verkoop = Math.Min(vraag, Math.Min(capaciteit, keuzes.Voorraad));
        decimal omzet = verkoop * restaurant.Prijs * (int)keuzes.Prijs / 100m;
        decimal basisuitgaven = keuzes.Voorraad * restaurant.Inkoopprijs +
            keuzes.Medewerkers * PersoneelskostenPerMedewerker + restaurant.VasteKosten;
        decimal extraUitgaven = keuzes.Marketing + keuzes.Training + keuzes.Kwaliteit;

        // Als zelfs de goedkoopste keuzes onbetaalbaar zijn, kan het team daarmee wel doorspelen.
        bool minimaleUitgaven = keuzes.Medewerkers == 2 && keuzes.Voorraad == 40 && extraUitgaven == 0m;
        var prognose = new SpelPrognose(vraag, capaciteit, verkoop, basisuitgaven, basisuitgaven + extraUitgaven, omzet,
            bereik, basisuitgaven + extraUitgaven <= stand.Kas, minimaleUitgaven && basisuitgaven > stand.Kas,
            new StrategieUitkomst(false, false));
        return prognose with { Strategie = BeoordeelStrategie(strategie, restaurant, stand, keuzes, prognose, vorigeWinst) };
    }

    public static StrategieUitkomst BeoordeelStrategie(SpelStrategie strategie, RestaurantProfiel restaurant,
        RestaurantStand stand, SpelKeuzes keuzes, SpelPrognose prognose, decimal? vorigeWinst)
    {
        int extra = keuzes.Marketing + keuzes.Training + keuzes.Kwaliteit;
        int vraag = prognose.Vraag;
        int capaciteit = prognose.Capaciteit;
        var (controleA, controleB) = strategie switch
        {
            SpelStrategie.LagePrijsHoogVolume => (keuzes.Prijs == SpelPrijs.Laag,
                keuzes.Voorraad >= 1.10m * restaurant.Basisvraag && capaciteit >= restaurant.Basisvraag),
            SpelStrategie.Premiumkwaliteit => (keuzes.Prijs == SpelPrijs.Hoog, keuzes.Kwaliteit >= 100),
            SpelStrategie.Kostenbeheersing => (keuzes.Marketing <= 100 && keuzes.Training + keuzes.Kwaliteit <= 50,
                keuzes.Voorraad <= 1.10m * vraag),
            SpelStrategie.Marketingoffensief => (keuzes.Marketing >= 100, capaciteit >= vraag),
            SpelStrategie.KlantgerichteService => (keuzes.Kwaliteit >= 50,
                capaciteit >= 0.95m * vraag && keuzes.Voorraad >= 0.95m * vraag),
            SpelStrategie.VoorzichtigUitbreiden => (prognose.Kosten <= stand.Kas, extra <= (vorigeWinst ?? 100m)),
            SpelStrategie.SnelleUitbreiding => (extra >= 200, capaciteit >= restaurant.Basisvraag),
            SpelStrategie.PersoneelBehouden => (keuzes.Training >= 50, vraag <= 0.90m * capaciteit),
            SpelStrategie.HogeMarge => (keuzes.Prijs is SpelPrijs.Normaal or SpelPrijs.Hoog,
                prognose.Basisuitgaven <= 0.85m * prognose.Omzet),
            SpelStrategie.Gebalanceerd => (keuzes.Prijs == SpelPrijs.Normaal,
                keuzes.Marketing <= 100 && keuzes.Training <= 100 && keuzes.Kwaliteit <= 100 && capaciteit >= 0.85m * vraag),
            _ => throw new ArgumentOutOfRangeException(nameof(strategie))
        };
        return new StrategieUitkomst(controleA, controleB);
    }

    public static RestaurantRondeUitkomst SpeelRonde(RestaurantStand stand, SpelKeuzes keuzes, SpelPrognose prognose)
    {
        decimal klant = Math.Round(Math.Clamp(stand.Klanttevredenheid + Prijsbonus(keuzes.Prijs) +
            keuzes.Kwaliteit / 20m + Servicebonus(prognose.Verkoop, prognose.Vraag), 0m, 100m),
            1, MidpointRounding.AwayFromZero);
        decimal personeel = Math.Clamp(stand.Personeelstevredenheid + keuzes.Training / 20m -
            Werkdrukstraf(prognose.Verkoop, prognose.Capaciteit), 0m, 100m);
        decimal reputatie = Math.Clamp(stand.Reputatie + 0.20m * (klant - stand.Klanttevredenheid), 0m, 100m);
        var nieuweStand = new RestaurantStand(stand.Kas + prognose.Omzet - prognose.Kosten, klant, personeel, reputatie);
        var punten = new RondeScoreInvoer(prognose.Omzet, prognose.Kosten, klant, personeel, prognose.Marketingbereik,
            reputatie, prognose.Strategie.ControleA, prognose.Strategie.ControleB);
        return new RestaurantRondeUitkomst(prognose, nieuweStand, punten);
    }

    // De uitslagpagina gebruikt dezelfde effecten als de simulatie.
    public static int Prijsbonus(SpelPrijs prijs) => prijs switch { SpelPrijs.Laag => 3, SpelPrijs.Hoog => -3, _ => 0 };

    public static decimal Servicebonus(int verkoop, int vraag)
    {
        decimal bedieningsgraad = vraag == 0 ? 1m : (decimal)verkoop / vraag;
        return bedieningsgraad >= 0.95m ? 5m : -15m * (1m - bedieningsgraad);
    }

    public static decimal Werkdrukstraf(int verkoop, int capaciteit) =>
        capaciteit > 0 ? 20m * Math.Max(0m, (decimal)verkoop / capaciteit - 0.85m) : 0m;
}
