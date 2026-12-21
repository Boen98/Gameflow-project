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
            var opgeslagen = TeamRondeResultaat.Maak(1, nummer, resultaat, Standaard);
            invoer.Add(opgeslagen.NaarScoreInvoer());
            stand = opgeslagen.NaarStand();
            vorigeWinst = resultaat.ScoreInvoer.Winst;
        }

        var score = ScoreBerekening.BerekenEindscore(Fastfood.ScoreBasis, ScoreHoofddoel.MaximaleWinst, invoer);
        Assert.Equal(3_100m, stand.Kas);
        Assert.Equal(5m / 6m, score.Doelrealisatie, 10);
        Assert.InRange(score.Totaal, 70m, 85m);
    }

    [Fact]
    public void Doelvoortgang_ToontDeActueleWinstEnNorm()
    {
        var prognose = RestaurantSpel.MaakPrognose(Fastfood, RestaurantStand.Begin,
            SpelStrategie.Gebalanceerd, Standaard, 1m, null);
        var ronde = RestaurantSpel.SpeelRonde(RestaurantStand.Begin, Standaard, prognose).ScoreInvoer;
        var voortgang = ScoreBerekening.BerekenDoelvoortgang(Fastfood.ScoreBasis, ScoreHoofddoel.MaximaleWinst, [ronde]);

        Assert.Equal(1m / 6m, voortgang.Realisatie);
        var meting = Assert.Single(voortgang.Metingen);
        Assert.Equal(220m, meting.Waarde);
        Assert.Equal(1_320m, meting.Norm);
    }

    [Theory]
    [InlineData(ScoreHoofddoel.SterkeGroei)]
    [InlineData(ScoreHoofddoel.TevredenKlanten)]
    [InlineData(ScoreHoofddoel.GoedWerkgeverschap)]
    public void Doelvoortgang_VereistVoorSommigeDoelenTweeRondes(ScoreHoofddoel doel)
    {
        var ronde = new RondeScoreInvoer(900m, 800m, 75m, 67m, 0m, 71m, true, true);
        var eerste = ScoreBerekening.BerekenDoelvoortgang(Fastfood.ScoreBasis, doel, [ronde]);
        var tweede = ScoreBerekening.BerekenDoelvoortgang(Fastfood.ScoreBasis, doel, [ronde, ronde with { Omzet = 990m }]);

        Assert.Null(eerste.Realisatie);
        Assert.Null(eerste.Metingen[0].Waarde);
        Assert.NotNull(tweede.Realisatie);
        Assert.NotNull(tweede.Metingen[0].Waarde);
    }

    [Fact]
    public void Doelvoortgang_EnEindscoreGebruikenDezelfdeNormenVoorAlleDoelen()
    {
        var ronde = new RondeScoreInvoer(900m, 800m, 82m, 76m, 1000m, 73m, true, false);
        var rondes = Enumerable.Repeat(ronde, 5).ToArray();

        foreach (var doel in Enum.GetValues<ScoreHoofddoel>())
        {
            var voortgang = ScoreBerekening.BerekenDoelvoortgang(Fastfood.ScoreBasis, doel, rondes);
            var eindscore = ScoreBerekening.BerekenEindscore(Fastfood.ScoreBasis, doel, rondes);

            Assert.Equal(voortgang.Realisatie, eindscore.Doelrealisatie);
            Assert.All(voortgang.Metingen, meting => Assert.NotNull(meting.Waarde));
        }
    }

    [Fact]
    public void RondeToelichting_GebruiktOpgeslagenKeuzesEnToontAchtKpis()
    {
        var keuzes = Standaard with { Marketing = 100, Training = 50, Kwaliteit = 100, Kanaal = SpelKanaal.Online };
        var prognose = RestaurantSpel.MaakPrognose(Fastfood, RestaurantStand.Begin, SpelStrategie.Gebalanceerd, keuzes, 1m, null);
        var uitkomst = RestaurantSpel.SpeelRonde(RestaurantStand.Begin, keuzes, prognose);
        var resultaat = TeamRondeResultaat.Maak(1, 1, uitkomst, keuzes);

        var toelichting = RondeToelichting.Maak(Fastfood, resultaat, null, null, null);

        Assert.Equal(8, toelichting.PerKpi.Count);
        Assert.Equal(3, toelichting.Belangrijkste.Count);
        Assert.All(toelichting.Belangrijkste, item => Assert.Contains(item, toelichting.PerKpi));
        Assert.Contains("online kanaal", toelichting.PerKpi.Single(item => item.Kpi == "marketing").Reden);
        Assert.Contains("kwaliteit +5", toelichting.PerKpi.Single(item => item.Kpi == "klant").Reden);
        Assert.Contains("Training +2,5", toelichting.PerKpi.Single(item => item.Kpi == "personeel").Reden);
        Assert.Contains("geen eerdere omzet", toelichting.PerKpi.Single(item => item.Kpi == "groei").Reden);
    }

    [Fact]
    public void RondeToelichting_VerzintGeenKeuzesVoorEerdereUitslagen()
    {
        var oudeRonde = new TeamRondeResultaat { Omzet = 400m, Kosten = 350m, Vraag = 50, Verkoop = 40, Capaciteit = 70 };

        var toelichting = RondeToelichting.Maak(Fastfood, oudeRonde, null, null, null);

        Assert.Equal(8, toelichting.PerKpi.Count);
        Assert.Contains("40 maaltijden verkocht", toelichting.PerKpi.Single(item => item.Kpi == "omzet").Reden);
        Assert.Contains("niet opgeslagen", toelichting.PerKpi.Single(item => item.Kpi == "kosten").Reden);
        Assert.Contains("niet opgeslagen", toelichting.PerKpi.Single(item => item.Kpi == "marketing").Reden);
    }
}
