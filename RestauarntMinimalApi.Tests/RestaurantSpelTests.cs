using Xunit;

public sealed class RestaurantSpelTests
{
    private static readonly RestaurantProfiel Fastfood = RestaurantSpel.Profiel(SpelRestauranttype.Fastfood);
    private static readonly SpelKeuzes Standaard = new(SpelPrijs.Normaal, 3, 90, 0, SpelKanaal.Lokaal, 0, 0);

    [Theory]
    [InlineData(SpelStrategie.LagePrijsHoogVolume)]
    [InlineData(SpelStrategie.Premiumkwaliteit)]
    [InlineData(SpelStrategie.Kostenbeheersing)]
    [InlineData(SpelStrategie.Marketingoffensief)]
    [InlineData(SpelStrategie.KlantgerichteService)]
    [InlineData(SpelStrategie.VoorzichtigUitbreiden)]
    [InlineData(SpelStrategie.SnelleUitbreiding)]
    [InlineData(SpelStrategie.PersoneelBehouden)]
    [InlineData(SpelStrategie.HogeMarge)]
    [InlineData(SpelStrategie.Gebalanceerd)]
    public void Strategie_BeoordeeltBeideControles(SpelStrategie strategie)
    {
        var juisteKeuzes = strategie switch
        {
            SpelStrategie.LagePrijsHoogVolume => Standaard with { Prijs = SpelPrijs.Laag, Voorraad = 99 },
            SpelStrategie.Premiumkwaliteit => Standaard with { Prijs = SpelPrijs.Hoog, Kwaliteit = 100 },
            SpelStrategie.Marketingoffensief => Standaard with { Marketing = 100 },
            SpelStrategie.KlantgerichteService => Standaard with { Kwaliteit = 50 },
            SpelStrategie.SnelleUitbreiding => Standaard with { Marketing = 200 },
            SpelStrategie.PersoneelBehouden => Standaard with { Training = 50 },
            _ => Standaard
        };
        var juistePrognose = new SpelPrognose(90, 120, 90, 700m, 800m, 1_000m, 0m, true, false,
            new StrategieUitkomst(false, false));

        var uitslag = RestaurantSpel.BeoordeelStrategie(strategie, Fastfood, RestaurantStand.Begin,
            juisteKeuzes, juistePrognose, vorigeWinst: null);
        Assert.True(uitslag.ControleA);
        Assert.True(uitslag.ControleB);

        // De lage capaciteit maakt meerdere strategieën onhaalbaar, ook met lage verkoop.
        var fouteKeuzes = new SpelKeuzes(SpelPrijs.Laag, 2, 40, 0, SpelKanaal.Lokaal, 0, 0);
        if (strategie is SpelStrategie.LagePrijsHoogVolume)
            fouteKeuzes = fouteKeuzes with { Prijs = SpelPrijs.Normaal };
        if (strategie is SpelStrategie.Kostenbeheersing or SpelStrategie.VoorzichtigUitbreiden)
            fouteKeuzes = fouteKeuzes with { Voorraad = 110, Marketing = 200 };
        var foutePrognose = juistePrognose with { Capaciteit = 60, Verkoop = 40, Kosten = 2_100m, Omzet = 500m };
        uitslag = RestaurantSpel.BeoordeelStrategie(strategie, Fastfood, RestaurantStand.Begin,
            fouteKeuzes, foutePrognose, vorigeWinst: 20m);
        Assert.False(uitslag.ControleA);
        Assert.False(uitslag.ControleB);
    }

    [Fact]
    public void Standaardronde_GebruiktAlleWaardenUitHetSpelontwerp()
    {
        var stand = RestaurantStand.Begin;
        var prognose = RestaurantSpel.MaakPrognose(Fastfood, stand, SpelStrategie.Gebalanceerd, Standaard, 1m, null);
        var ronde = RestaurantSpel.SpeelRonde(stand, Standaard, prognose);

        Assert.Equal(90, ronde.Prognose.Verkoop);
        Assert.Equal(1_080m, ronde.ScoreInvoer.Omzet);
        Assert.Equal(860m, ronde.ScoreInvoer.Kosten);
        Assert.Equal(220m, ronde.ScoreInvoer.Winst);
        Assert.Equal(2_220m, ronde.Stand.Kas);
        Assert.Equal(75m, ronde.Stand.Klanttevredenheid);
        Assert.Equal(67m, ronde.Stand.Personeelstevredenheid);
        Assert.Equal(71m, ronde.Stand.Reputatie);
        Assert.Equal(76.5m, ScoreBerekening.BerekenRondescore(Fastfood.ScoreBasis, ronde.ScoreInvoer).Totaal, 10);
    }

    [Fact]
    public void Prognose_RondtDeVraagEenKeerAfEnBegrenstVerkoop()
    {
        var keuzes = Standaard with { Prijs = SpelPrijs.Laag, Marketing = 100, Kanaal = SpelKanaal.Online };
        var prognose = RestaurantSpel.MaakPrognose(Fastfood, RestaurantStand.Begin,
            SpelStrategie.Marketingoffensief, keuzes, 1.10m, null);

        Assert.Equal(143, prognose.Vraag);
        Assert.Equal(90, prognose.Verkoop);
        Assert.Equal(1_100m, prognose.Marketingbereik);
        Assert.True(prognose.Strategie.ControleA);
        Assert.False(prognose.Strategie.ControleB);
    }

    [Fact]
    public void Prognose_BijKastekortZijnAlleenMinimaleUitgavenToegestaan()
    {
        var stand = RestaurantStand.Begin with { Kas = 0m };
        var keuzes = Standaard with { Medewerkers = 2, Voorraad = 40 };
        var minimaal = RestaurantSpel.MaakPrognose(Fastfood, stand, SpelStrategie.VoorzichtigUitbreiden, keuzes, 1m, null);
        var duurder = RestaurantSpel.MaakPrognose(Fastfood, stand, SpelStrategie.VoorzichtigUitbreiden,
            keuzes with { Voorraad = 41 }, 1m, null);

        Assert.False(minimaal.Betaalbaar);
        Assert.True(minimaal.MinimaleUitgavenToegestaan);
        Assert.False(minimaal.Strategie.ControleA);
        Assert.False(duurder.Betaalbaar);
        Assert.False(duurder.MinimaleUitgavenToegestaan);
    }

    [Fact]
    public void VijfRondes_GevenEenEindscoreMetDeOpgeslagenStand()
    {
        var stand = RestaurantStand.Begin;
        decimal? vorigeWinst = null;
        var invoer = new List<RondeScoreInvoer>();
        for (int nummer = 1; nummer <= ScoreNormen.AantalRondes; nummer++)
        {
            var prognose = RestaurantSpel.MaakPrognose(Fastfood, stand, SpelStrategie.Gebalanceerd,
                Standaard, 1m, vorigeWinst);
            var resultaat = RestaurantSpel.SpeelRonde(stand, Standaard, prognose);
            var opgeslagen = TeamRondeResultaat.Maak(1, nummer, resultaat);
            invoer.Add(opgeslagen.NaarScoreInvoer());
            stand = opgeslagen.NaarStand();
            vorigeWinst = resultaat.ScoreInvoer.Winst;
        }

        var score = ScoreBerekening.BerekenEindscore(Fastfood.ScoreBasis, ScoreHoofddoel.MaximaleWinst, invoer);
        Assert.Equal(3_100m, stand.Kas);
        Assert.Equal(5m / 6m, score.Doelrealisatie, 10);
        Assert.InRange(score.Totaal, 70m, 85m);
    }
}
