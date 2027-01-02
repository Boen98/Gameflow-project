using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class unitTests

{
    [Theory]
    [InlineData(true, 75, 2075, 750)]
    [InlineData(false, 25, 1875, 618)]
    public void Ronderesultaat_GebruiktStartwaardenEnHoudtRekeningMetIndienen(
        bool isIngeleverd, int verwachteGasten, int verwachteCash, int verwachteTevredenheidInTienden)
    {
        var cafe = new Restauranttype
        {
            Vraag = 75, Prijs = 10m, Inkoopprijs = 3m, Capaciteit = 25,
            VasteKosten = 150m, Startbudget = 2_000m, StartTevredenheid = 70m, StartDuurzaamheid = 70m
        };
        Vraag[] vragen =
        [
            new() { Id = 1, Beslissing = Beslissing.Menuprijs, Min = 8m },
            new() { Id = 2, Beslissing = Beslissing.Personeel, Min = 1m }
        ];
        var antwoorden = new Dictionary<int, decimal> { [1] = 10m, [2] = 3m };

        // Zonder indiening gebruiken we de lage menuprijs en één medewerker, ook als er antwoorden zijn opgeslagen.
        var beslissingen = RondeBeslissingen.Bepaal(vragen, antwoorden, new Dictionary<Beslissing, decimal>(),
            isIngeleverd, Simulatie.BerekenMenuprijzen(cafe.Prijs).Laag);
        var resultaat = Ronderesultaat.Bereken(cafe, null, beslissingen, ScoreNormen.WinstNormCafe, isIngeleverd, DateTime.UnixEpoch);

        Assert.Equal(verwachteGasten, resultaat.AantalKlanten);
        Assert.Equal((decimal)verwachteCash, resultaat.Cash);
        Assert.Equal(verwachteTevredenheidInTienden / 10m, resultaat.Klanttevredenheid);
        Assert.Equal(70m, resultaat.Duurzaamheid);
        Assert.Equal(DateTime.UnixEpoch, resultaat.BerekendOp);
        if (isIngeleverd)
        {
            Assert.True(resultaat.Score > 0m);
        }
        else
        {
            Assert.Equal(0m, resultaat.Score);
        }
    }

    [Fact]
    public void Ronderesultaat_NeemtDeStandVanDeVorigeRondeOver()
    {
        var cafe = new Restauranttype
        {
            Vraag = 75, Prijs = 10m, Inkoopprijs = 3m, Capaciteit = 25,
            VasteKosten = 150m, Startbudget = 2_000m, StartTevredenheid = 70m, StartDuurzaamheid = 70m
        };
        var vorigeRonde = new Ronderesultaat { Cash = 1_800m, Klanttevredenheid = 60m, Duurzaamheid = 78m };

        // De standaardronde levert € 75 winst en vijf tevredenheidspunten op boven op de vorige stand.
        var resultaat = Ronderesultaat.Bereken(cafe, vorigeRonde, ([], new HashSet<Beslissing>()),
            ScoreNormen.WinstNormCafe, true, DateTime.UnixEpoch);

        Assert.Equal(1_875m, resultaat.Cash);
        Assert.Equal(65m, resultaat.Klanttevredenheid);
        Assert.Equal(78m, resultaat.Duurzaamheid);
    }

    [Theory]
    [InlineData(true, 10)]
    [InlineData(false, 8)]
    public void RondeBeslissingen_GebruiktMinEnBehoudtNietGevraagdeWaarden(bool isIngeleverd, int verwachtePrijs)
    {
        Vraag[] vragen =
        [
            new() { Id = 1, Beslissing = Beslissing.Menuprijs, Min = 8m },
            new() { Id = 2, Beslissing = Beslissing.Marketingbudget, Min = 0m }
        ];
        var antwoorden = new Dictionary<int, decimal> { [1] = 10m };
        var vorigeWaarden = new Dictionary<Beslissing, decimal>
        {
            [Beslissing.Marketingbudget] = 100m,
            [Beslissing.Personeel] = 4m
        };

        // Een opgeslagen antwoord telt pas na indienen. Personeel wordt deze ronde niet gevraagd.
        var (waarden, leeg) = RondeBeslissingen.Bepaal(vragen, antwoorden, vorigeWaarden, isIngeleverd, lageMenuprijs: 8m);

        Assert.Contains((Beslissing.Menuprijs, (decimal)verwachtePrijs), waarden);
        Assert.Contains((Beslissing.Marketingbudget, 0m), waarden);
        Assert.Contains((Beslissing.Personeel, 4m), waarden);
        Assert.Equal(!isIngeleverd, leeg.Contains(Beslissing.Menuprijs));
        Assert.Contains(Beslissing.Marketingbudget, leeg);
        Assert.DoesNotContain(Beslissing.Personeel, leeg);
    }

    [Theory]
    [InlineData(true, null, 73)]
    [InlineData(false, null, 0)]
    [InlineData(true, Beslissing.Marketingbudget, 63)]
    [InlineData(true, Beslissing.Inkoopbudget, 58)]
    public void RondeScore_BerekentPuntenAlleenVoorIngeleverdeAntwoorden(
        bool isIngeleverd, Beslissing? legeBeslissing, int verwachteScore)
    {
        var resultaat = new Ronderesultaat
        {
            Cash = 10_000m, Winst = 264m, AantalKlanten = 100,
            Klanttevredenheid = 100m, Bezetting = 0.90m, Duurzaamheid = 80m
        };
        var legeBeslissingen = new HashSet<Beslissing>();
        if (legeBeslissing is { } beslissing)
        {
            legeBeslissingen.Add(beslissing);
        }

        // Zonder lege antwoorden halen de zes onderdelen samen 73 punten.
        var score = RondeScoreBerekening.Bereken(resultaat, ScoreNormen.WinstNormFastfood, isIngeleverd, legeBeslissingen);

        Assert.Equal((decimal)verwachteScore, score);
    }

    [Theory]
    [InlineData(true, true, 90, 1080, 860, 750)]
    [InlineData(false, true, 30, 288, 520, 668)]
    [InlineData(true, false, 90, 864, 860, 695)]
    public async Task BerekenTeamRonde_BewaartEenResultaatMetDeJuistePunten(bool ingeleverd, bool prijsBeantwoord,
        int gasten, int omzet, int kosten, int tevredenheidInTienden)
    {
        var opties = new DbContextOptionsBuilder<GameFlowDb>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var db = new GameFlowDb(opties);
        var (team, ronde) = await MaakTeamEnEersteRonde(db, ingeleverd, prijsBeantwoord);

        ITeamStore store = new EfTeamStore(db);
        if (!ingeleverd)
        {
            // Een open ronde krijgt pas een definitief resultaat zodra het team indient of de ronde sluit.
            ronde.IsAfgesloten = false;
            await db.SaveChangesAsync();
            await Assert.ThrowsAsync<InvalidOperationException>(() => store.BerekenTeamRonde(team.Id, ronde.Id));
            Assert.Empty(await db.ronderesultaten.ToListAsync());
            ronde.IsAfgesloten = true;
            await db.SaveChangesAsync();
        }

        var resultaat = await store.BerekenTeamRonde(team.Id, ronde.Id);

        Assert.Equal(gasten, resultaat.AantalKlanten);
        Assert.Equal((decimal)omzet, resultaat.Omzet);
        Assert.Equal((decimal)kosten, resultaat.Kosten);
        Assert.Equal(omzet - kosten, resultaat.Winst);
        Assert.Equal(2_000m + resultaat.Winst, resultaat.Cash);
        Assert.Equal(tevredenheidInTienden / 10m, resultaat.Klanttevredenheid);
        Assert.Equal(70m, resultaat.Duurzaamheid);

        // Een leeg prijsantwoord kost alleen de winstpunten. Een niet-ingeleverde ronde geeft nul punten.
        var volledigeScore = RondeScoreBerekening.Bereken(resultaat, ScoreNormen.WinstNormFastfood, true,
            new HashSet<Beslissing>());
        var winstpunten = ScoreBerekening.Punten(resultaat.Winst, ScoreNormen.WinstNormFastfood, ScoreNormen.WinstMaxPunten);
        decimal verwachteScore = ingeleverd ? volledigeScore - (prijsBeantwoord ? 0m : winstpunten) : 0m;
        Assert.Equal(Math.Round(verwachteScore, 10), Math.Round(resultaat.Score, 10));

        // Een nieuwe aanvraag leest dezelfde rij en maakt geen tweede voortgang of berekening aan.
        await using var controleDb = new GameFlowDb(opties);
        var opnieuw = await new EfTeamStore(controleDb).BerekenTeamRonde(team.Id, ronde.Id);
        var voortgang = Assert.Single(await controleDb.teamRondeVoortgangen.ToListAsync());
        Assert.Equal(ingeleverd, voortgang.IsAfgerond);
        Assert.Equal(voortgang.Id, resultaat.RondeVoortgangId);
        Assert.Equal(resultaat.Id, opnieuw.Id);
        Assert.Equal(resultaat.BerekendOp, opnieuw.BerekendOp);
        Assert.Single(await controleDb.ronderesultaten.ToListAsync());
    }

    [Fact]
    public async Task BerekenTeamRonde_NeemtDeVorigeStandEnNietOpnieuwGevraagdeWaardenOver()
    {
        var opties = new DbContextOptionsBuilder<GameFlowDb>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var db = new GameFlowDb(opties);
        var (team, ronde1) = await MaakTeamEnEersteRonde(db, ingeleverd: true, prijsBeantwoord: true);
        var ronde2 = new Ronde { GameSessieId = team.GameSessieId, Nummer = 2, IsAfgesloten = true };
        var ronde3 = new Ronde { GameSessieId = team.GameSessieId, Nummer = 3, IsAfgesloten = true };
        db.rondes.AddRange(ronde2, ronde3);
        var vraag = new Vraag { RondeNummer = 2, Beslissing = Beslissing.Duurzaamheidsbudget, Min = 0m, Max = 2_000m };
        db.vragen.Add(vraag);
        await db.SaveChangesAsync();
        db.teamRondeVoortgangen.Add(new TeamRondeVoortgang { TeamId = team.Id, RondeId = ronde2.Id, IsAfgerond = true });
        db.teamAntwoorden.Add(new TeamAntwoord { TeamId = team.Id, VraagId = vraag.Id, Waarde = 100m });
        await db.SaveChangesAsync();

        var store = new EfTeamStore(db);
        await Assert.ThrowsAsync<InvalidOperationException>(() => store.BerekenTeamRonde(team.Id, ronde2.Id));
        var eerste = await store.BerekenTeamRonde(team.Id, ronde1.Id);
        var tweede = await store.BerekenTeamRonde(team.Id, ronde2.Id);
        var derde = await store.BerekenTeamRonde(team.Id, ronde3.Id);

        // Prijs, personeel en inkoop van ronde 1 blijven gelden, ook als twee rondes er niet naar vragen.
        Assert.Equal(eerste.Omzet, tweede.Omzet);
        Assert.Equal(eerste.AantalKlanten, derde.AantalKlanten);
        Assert.Equal(eerste.Omzet, derde.Omzet);
        Assert.Equal(eerste.Cash + tweede.Winst, tweede.Cash);
        Assert.Equal(eerste.Klanttevredenheid + 5m, tweede.Klanttevredenheid);
        Assert.Equal(eerste.Duurzaamheid + 1m, tweede.Duurzaamheid);
        Assert.Equal(tweede.Cash + derde.Winst, derde.Cash);
        Assert.Equal(tweede.Duurzaamheid + 1m, derde.Duurzaamheid);
        Assert.Equal(0m, derde.Score);
        Assert.Equal(3, await db.ronderesultaten.CountAsync());
    }

    [Fact]
    public async Task BerekenTeamRonde_ZonderTimerBewaartEnHergebruiktHetGeloteRestauranttype()
    {
        var opties = new DbContextOptionsBuilder<GameFlowDb>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var db = new GameFlowDb(opties);
        await RestauranttypeSeeder.SeedAsync(db);
        await VraagSeeder.seedAsync(db);
        var ronde1 = new Ronde { Nummer = 1 };
        var ronde2 = new Ronde { Nummer = 2, IsAfgesloten = true };
        var ronde3 = new Ronde { Nummer = 3, IsAfgesloten = true };
        var sessie = new GameSessie
        {
            StartSituatieTijd = 0,
            GestartOp = DateTime.UnixEpoch,
            Rondes = [ronde1, ronde2, ronde3]
        };
        db.gameSessies.Add(sessie);
        await db.SaveChangesAsync();
        var team = new Team { Teamcode = "TEST", GameSessieId = sessie.GameSessieId };
        db.teams.Add(team);
        await db.SaveChangesAsync();

        var store = new EfTeamStore(db);
        // Zonder timer wordt er tijdens de open ronde nog geen type gekozen of resultaat opgeslagen.
        await store.VulStartsituatieAan(team.Id);
        await Assert.ThrowsAsync<InvalidOperationException>(() => store.BerekenTeamRonde(team.Id, ronde1.Id));
        Assert.Null((await db.teams.AsNoTracking().SingleAsync()).RestauranttypeId);
        Assert.Empty(await db.ronderesultaten.ToListAsync());
        ronde1.IsAfgesloten = true;
        await db.SaveChangesAsync();

        var eerste = await store.BerekenTeamRonde(team.Id, ronde1.Id);
        var gelootType = await db.Restauranttypes.SingleAsync(type => type.Id == eerste.RestauranttypeId);
        Assert.Equal(0m, eerste.Score);
        Assert.Equal(gelootType.Startbudget + eerste.Winst, eerste.Cash);
        Assert.Equal(eerste.AantalKlanten * Simulatie.BerekenMenuprijzen(gelootType.Prijs).Laag, eerste.Omzet);

        // Een nieuwe aanvraag leest het bewaarde type terug en neemt het ook mee naar ronde 2.
        await using var controleDb = new GameFlowDb(opties);
        var nieuweStore = new EfTeamStore(controleDb);
        var herhaald = await nieuweStore.BerekenTeamRonde(team.Id, ronde1.Id);
        var tweede = await nieuweStore.BerekenTeamRonde(team.Id, ronde2.Id);
        Assert.Equal(eerste.Id, herhaald.Id);
        Assert.Equal(gelootType.Id, herhaald.RestauranttypeId);
        Assert.Equal(gelootType.Id, tweede.RestauranttypeId);
        Assert.Equal(eerste.Cash + tweede.Winst, tweede.Cash);
        Assert.Equal(0m, tweede.Score);
        Assert.Equal(2, await controleDb.ronderesultaten.CountAsync());
        Assert.Null((await controleDb.teams.AsNoTracking().SingleAsync()).RestauranttypeId);

        // Een latere handmatige keuze geldt voor volgende rondes. De eerdere uitslagen blijven bewaard.
        team.RestauranttypeId = await db.Restauranttypes.Where(type => type.Id != gelootType.Id)
            .Select(type => type.Id).FirstAsync();
        await db.SaveChangesAsync();
        var derde = await nieuweStore.BerekenTeamRonde(team.Id, ronde3.Id);
        Assert.Equal(team.RestauranttypeId, derde.RestauranttypeId);
        Assert.Equal(tweede.Cash + derde.Winst, derde.Cash);
        Assert.Equal(gelootType.Id, (await nieuweStore.BerekenTeamRonde(team.Id, ronde1.Id)).RestauranttypeId);
    }

    private static async Task<(Team Team, Ronde Ronde)> MaakTeamEnEersteRonde(
        GameFlowDb db, bool ingeleverd, bool prijsBeantwoord)
    {
        await RestauranttypeSeeder.SeedAsync(db);
        await VraagSeeder.SeedRonde1(db);
        var restauranttype = await db.Restauranttypes.SingleAsync(r => r.Naam == "Fast food restaurant");
        var ronde = new Ronde { Nummer = 1, IsAfgesloten = true };
        var sessie = new GameSessie { Rondes = [ronde] };
        db.gameSessies.Add(sessie);
        await db.SaveChangesAsync();
        var team = new Team { Teamcode = "TEST", GameSessieId = sessie.GameSessieId, RestauranttypeId = restauranttype.Id };
        db.teams.Add(team);
        await db.SaveChangesAsync();

        if (ingeleverd)
        {
            db.teamRondeVoortgangen.Add(new TeamRondeVoortgang
            {
                TeamId = team.Id, RondeId = ronde.Id, IsAfgerond = true, AfgerondOp = DateTime.UnixEpoch
            });
        }

        // Sla ook bij een niet-ingeleverd team conceptantwoorden op om te testen dat ze niet meetellen.
        var vragen = await db.vragen.Where(v => v.RondeNummer == 1).ToListAsync();
        foreach (var vraag in vragen.Where(v => prijsBeantwoord || v.Beslissing != Beslissing.Menuprijs))
        {
            decimal waarde = vraag.Beslissing switch
            {
                Beslissing.Menuprijs => 12m,
                Beslissing.Personeel => 3m,
                Beslissing.Inkoopbudget => 360m,
                _ => vraag.Min
            };
            db.teamAntwoorden.Add(new TeamAntwoord { TeamId = team.Id, VraagId = vraag.Id, Waarde = waarde });
        }
        await db.SaveChangesAsync();
        return (team, ronde);
    }

    [Fact]
    public void BerekenRonde_GeeftZonderKeuzesDeUitkomstenVanDeVoorbeeldronde()
    {
        var fastfood = new Restauranttype { Vraag = 90, Capaciteit = 30, Prijs = 12m, Inkoopprijs = 4m, VasteKosten = 200m };
        var vorigeStand = new SimulatieStand(fastfood, Cash: 2_000m, Tevredenheid: 70m, Duurzaamheid: 70m, Capaciteit: 90);

        // Zonder keuzes gebruiken we de standaardinstellingen van de voorbeeldronde uit het spelontwerp.
        var uitkomst = Simulatie.BerekenRonde(vorigeStand, []);

        Assert.Equal(90, uitkomst.Vraag);
        Assert.Equal(90, uitkomst.NieuweStand.Capaciteit);
        Assert.Equal(90, uitkomst.Gasten);
        Assert.Equal(1m, uitkomst.Bezetting);
        Assert.Equal(75m, uitkomst.NieuweStand.Tevredenheid);
        Assert.Equal(70m, uitkomst.NieuweStand.Duurzaamheid);
        Assert.Equal((1_080m, 860m, 220m, 2_220m),
            (uitkomst.Omzet, uitkomst.Kosten, uitkomst.Winst, uitkomst.NieuweStand.Cash));
    }

    [Fact]
    public void BerekenRonde_BegrenstGastenEnBerekentWinstEnDeNieuweStand()
    {
        var fastfood = new Restauranttype { Vraag = 90, Capaciteit = 30, Prijs = 12m, Inkoopprijs = 4m, VasteKosten = 200m };
        var vorigeStand = new SimulatieStand(fastfood, Cash: 2_000m, Tevredenheid: 70m, Duurzaamheid: 70m, Capaciteit: 90);

        // Twee medewerkers bedienen maximaal 60 gasten. Na de ingrediënten van € 240 blijft een kwaliteitsstap van € 50 over.
        var uitkomst = Simulatie.BerekenRonde(vorigeStand,
            [(Beslissing.Menuprijs, 14.40m), (Beslissing.Personeel, 2m), (Beslissing.Inkoopbudget, 300m),
             (Beslissing.Duurzaamheidsbudget, 500m), (Beslissing.Investering, 200m)]);

        Assert.Equal(63, uitkomst.Vraag);
        Assert.Equal(60, uitkomst.Gasten);
        Assert.Equal(60, uitkomst.NieuweStand.Capaciteit);
        Assert.Equal(1m, uitkomst.Bezetting);
        Assert.Equal(864m, uitkomst.Omzet);
        Assert.Equal(1_390m, uitkomst.Kosten);
        Assert.Equal(uitkomst.Omzet - uitkomst.Kosten, uitkomst.Winst);
        Assert.Equal(1_474m, uitkomst.NieuweStand.Cash);
        Assert.Equal(74.5m, uitkomst.NieuweStand.Tevredenheid);
        Assert.Equal(75m, uitkomst.NieuweStand.Duurzaamheid);
    }

    [Fact]
    public void BerekenRonde_HogereMenuprijsGeeftMinderVraag()
    {
        var luxe = new Restauranttype { Vraag = 40, Capaciteit = 14, Prijs = 45m, Inkoopprijs = 15m, VasteKosten = 600m };
        var vorigeStand = new SimulatieStand(luxe, Cash: 2_000m, Tevredenheid: 70m, Duurzaamheid: 70m, Capaciteit: 42);
        var prijzen = Simulatie.BerekenMenuprijzen(luxe.Prijs);

        // Een hogere menuprijs verlaagt de vraag bij hetzelfde restaurant en hetzelfde marketingbudget.
        int VraagBij(decimal menuprijs) => Simulatie.BerekenRonde(vorigeStand,
            [(Beslissing.Marketingbudget, 100m), (Beslissing.Menuprijs, menuprijs)]).Vraag;

        Assert.Equal((36m, 45m, 54m), prijzen);
        Assert.Equal(57, VraagBij(prijzen.Laag));
        Assert.Equal(44, VraagBij(prijzen.Normaal));
        Assert.Equal(31, VraagBij(prijzen.Hoog));
    }

    [Theory]
    [InlineData(0, 0, 500, 550)]
    [InlineData(250, 62, 748, 653)]
    [InlineData(360, 90, 860, 750)]
    public void BerekenRonde_BegrenstGastenTotBetaalbarePorties(
        int inkoopbudget, int verwachteGasten, int verwachteKosten, int verwachteTevredenheidInTienden)
    {
        var fastfood = new Restauranttype { Vraag = 90, Capaciteit = 30, Prijs = 12m, Inkoopprijs = 4m, VasteKosten = 200m };
        var vorigeStand = new SimulatieStand(fastfood, Cash: 2_000m, Tevredenheid: 70m, Duurzaamheid: 70m, Capaciteit: 90);

        // Met € 250 en € 4 per portie bedienen we 62 gasten. De resterende € 2 is te weinig voor een kwaliteitsstap.
        var uitkomst = Simulatie.BerekenRonde(vorigeStand, [(Beslissing.Inkoopbudget, inkoopbudget)]);

        Assert.Equal(90, uitkomst.Vraag);
        Assert.Equal(verwachteGasten, uitkomst.Gasten);
        Assert.Equal(verwachteGasten / 90m, uitkomst.Bezetting);
        Assert.Equal((decimal)verwachteKosten, uitkomst.Kosten);
        Assert.True(uitkomst.Kosten - 500m <= inkoopbudget);
        Assert.Equal(uitkomst.Omzet - uitkomst.Kosten, uitkomst.Winst);
        Assert.Equal(verwachteTevredenheidInTienden / 10m, uitkomst.NieuweStand.Tevredenheid);
    }

    [Theory]
    [InlineData(409, 0)]
    [InlineData(410, 50)]
    [InlineData(459, 50)]
    [InlineData(460, 100)]
    [InlineData(900, 100)]
    public void BerekenRonde_KiestDeHoogstBetaalbareKwaliteitsstap(int inkoopbudget, int verwachteKwaliteitskosten)
    {
        var fastfood = new Restauranttype { Vraag = 90, Capaciteit = 30, Prijs = 12m, Inkoopprijs = 4m, VasteKosten = 200m };
        var vorigeStand = new SimulatieStand(fastfood, Cash: 2_000m, Tevredenheid: 70m, Duurzaamheid: 70m, Capaciteit: 90);

        // Na € 360 aan ingrediënten bepaalt het resterende budget de kwaliteitsstap.
        var uitkomst = Simulatie.BerekenRonde(vorigeStand, [(Beslissing.Inkoopbudget, inkoopbudget)]);

        Assert.Equal(860m + verwachteKwaliteitskosten, uitkomst.Kosten);
        Assert.Equal(75m + verwachteKwaliteitskosten / 20m, uitkomst.NieuweStand.Tevredenheid);
    }

    [Fact]
    public void BerekenRonde_BegrenstDuurzaamheidOpHonderd()
    {
        var stand = new SimulatieStand(new Restauranttype { Prijs = 12m }, Cash: 2_000m,
            Tevredenheid: 70m, Duurzaamheid: 98m, Capaciteit: 0);

        // Volgens de voorlopige regel levert € 500 vijf punten op, maar de stand blijft maximaal 100.
        var uitkomst = Simulatie.BerekenRonde(stand, [(Beslissing.Duurzaamheidsbudget, 500m)]);

        Assert.Equal(100m, uitkomst.NieuweStand.Duurzaamheid);
    }

    [Fact]
    public void BerekenRonde_WeigertEenPrijsBuitenDeDrieNiveaus()
    {
        var stand = new SimulatieStand(new Restauranttype { Prijs = 45m }, Cash: 2_000m,
            Tevredenheid: 70m, Duurzaamheid: 70m, Capaciteit: 0);

        // Bij een basisprijs van € 45 zijn € 36, € 45 en € 54 de toegestane keuzes.
        Assert.Throws<ArgumentOutOfRangeException>("menuprijs", () =>
            Simulatie.BerekenRonde(stand, [(Beslissing.Menuprijs, 35m)]));
    }

    [Theory]
    [InlineData(50, 95)]
    [InlineData(500, 113)]
    public void BerekenVraag_RondtDeVraagAfEnBegrenstMarketing(int marketingbudget, int verwachteVraag)
    {
        // Bij € 50 groeit de vraag met 5%. Bij € 500 beperkt het spelontwerp de groei tot 25%.
        Assert.Equal(verwachteVraag, Simulatie.BerekenVraag(90, marketingbudget, 1.00m));
    }

    [Theory]
    [InlineData(2, 60, 200, 540)]
    [InlineData(3, 90, 300, 760)]
    public void BerekenPersoneel_LevertCapaciteitEnLoonkostenVoorDeRonde(
        int medewerkers, int verwachteGasten, int verwachtLoon, int verwachteKosten)
    {
        // Bij fastfood kan één medewerker 30 gasten bedienen. Bij 90 vraag bepaalt de bezetting van het personeel de verkoop.
        var (capaciteit, personeelskosten) = Simulatie.BerekenPersoneel(medewerkers, capaciteitPerMedewerker: 30);
        var (gasten, _) = Simulatie.BerekenBezetting(vraag: 90, capaciteit: capaciteit);
        var (_, kosten, _, _) = Simulatie.BerekenFinancien(
            gasten, menuprijs: 12m, kostprijs: 4m, personeelskosten: personeelskosten, budgetkosten: 100m, vorigeCash: 2_000m);

        Assert.Equal(verwachteGasten, capaciteit);
        Assert.Equal(verwachteGasten, gasten);
        Assert.Equal((decimal)verwachtLoon, personeelskosten);
        Assert.Equal((decimal)verwachteKosten, kosten);
    }

    [Theory]
    // Meer vraag dan beschikbare plaatsen: het restaurant zit vol.
    [InlineData(120, 90, 90, 100)]
    // Minder vraag dan beschikbare plaatsen: alleen de helft is bezet.
    [InlineData(45, 90, 45, 50)]
    // Zonder capaciteit kunnen we geen gasten bedienen en blijft de bezetting nul.
    [InlineData(120, 0, 0, 0)]
    public void BerekenBezetting_BegrenstGastenTotCapaciteit(
        int vraag, int capaciteit, int verwachteGasten, int verwachtPercentage)
    {
        var (gasten, bezetting) = Simulatie.BerekenBezetting(vraag, capaciteit);

        Assert.Equal(verwachteGasten, gasten);
        Assert.Equal(verwachtPercentage / 100m, bezetting);
    }

    [Fact]
    public void BerekenFinancien_TrektKostenVanOmzetAfEnWerktKasBij()
    {
        // Zestig gasten betalen € 12 en kosten elk € 4. Personeel en budgetten kosten samen € 400.
        var (omzet, kosten, winst, cash) = Simulatie.BerekenFinancien(
            gasten: 60, menuprijs: 12m, kostprijs: 4m, personeelskosten: 300m, budgetkosten: 100m, vorigeCash: 2_000m);

        Assert.Equal(720m, omzet);
        Assert.Equal(640m, kosten);
        Assert.Equal(omzet - kosten, winst);
        Assert.Equal(2_080m, cash);
    }

    [Fact]
    public void BerekenFinancien_TeltPersoneelEnBudgetkostenOokZonderGasten()
    {
        // Bij nul gasten zijn er geen omzet en geen kosten per gast, maar de andere uitgaven blijven staan.
        var (omzet, kosten, winst, cash) = Simulatie.BerekenFinancien(
            gasten: 0, menuprijs: 12m, kostprijs: 4m, personeelskosten: 300m, budgetkosten: 100m, vorigeCash: 50m);

        Assert.Equal(0m, omzet);
        Assert.Equal(400m, kosten);
        Assert.Equal(-400m, winst);
        Assert.Equal(-350m, cash);
    }

    [Theory]
    // De voorbeeldronde uit het spelontwerp bedient alle 90 gasten en verhoogt de tevredenheid van 70 naar 75.
    [InlineData(90, 90, 75)]
    // Bij 60 van de 90 gasten is een derde van de vraag niet bediend. De servicestraf is dan vijf punten.
    [InlineData(90, 60, 65)]
    // Bij nul vraag rekent het spelontwerp met een bedieningsgraad van 100%.
    [InlineData(0, 0, 75)]
    public void BerekenTevredenheid_GebruiktHetBediendeDeelVanDeVraag(int vraag, int gasten, int verwacht)
    {
        Assert.Equal((decimal)verwacht, Simulatie.BerekenTevredenheid(70m, vraag, gasten, 1.00m, 0m));
    }

    [Fact]
    public void BerekenTevredenheid_VerwerktPrijsEnKwaliteitEnBegrenstDeUitkomst()
    {
        // Bij de hoge prijs geldt -3, bij € 50 kwaliteit +2,5 en bij 95% bediende vraag +5.
        Assert.Equal(74.5m, Simulatie.BerekenTevredenheid(70m, 100, 95, 1.20m, 50m));
        Assert.Equal(100m, Simulatie.BerekenTevredenheid(99m, 100, 95, 1.20m, 50m));
        Assert.Equal(0m, Simulatie.BerekenTevredenheid(10m, 100, 0, 1.20m, 0m));
    }

    [Fact]
    public void Punten_OpOfBovenDeNorm_GeeftMaximum()
    {
        // De basiswinst van fastfood is € 220, dus 120% is € 264.
        Assert.Equal(20m, ScoreBerekening.Punten(264m, ScoreNormen.WinstNormFastfood, ScoreNormen.WinstMaxPunten));
        Assert.Equal(20m, ScoreBerekening.Punten(300m, ScoreNormen.WinstNormFastfood, ScoreNormen.WinstMaxPunten));
    }

    [Fact]
    public void Punten_OnderDeNorm_GeeftEvenredigMinderPunten()
    {
        // De voorbeeldronde uit het spelontwerp heeft een klanttevredenheid van 75.
        var punten = ScoreBerekening.Punten(75m, ScoreNormen.TevredenheidNorm, ScoreNormen.TevredenheidMaxPunten);
        Assert.Equal(11.25m, punten);
    }

    [Fact]
    public void BezettingPunten_BijNegentigProcent_GeeftAchtPunten()
    {
        var punten = ScoreBerekening.BezettingPunten(0.90m);
        Assert.Equal(8m, punten);
    }

    [Fact]
    public void BezettingPunten_BijHonderdProcent_GeeftVierPunten()
    {
        var punten = ScoreBerekening.BezettingPunten(1.00m);
        Assert.Equal(4m, punten);
    }

            private class FakeTeamStore : ITeamStore
    {
      public List<Team> TeamsOmTerugTegeven { get; set; } = new List<Team>();
      public VerwijderLidResultaat ResultaatOmTerugTeGeven { get; set; } = VerwijderLidResultaat.NietGevonden;

        public Task<List<Team>> Post(int aantalTeams, int aantalLeden, int gamesessieid) => Task.FromResult(new List<Team>());

        public Task<Team?> GetTeam(int id) => Task.FromResult<Team?>(null); 
        public Task<List<Team>> GetTeams(int id) => Task.FromResult(TeamsOmTerugTegeven);  

        public Task<bool> DeleteTeam(int id) => Task.FromResult(false);
        public Task<bool> LeaveTeam(int teamId, string userId)
             => Task.FromResult(false);
        public Task<(bool Gelukt, string Bericht)> JoinTeam(string teamCode, int gameCode, string userId) => Task.FromResult((false, "niet in de test"));
        public Task<bool> ZetRestauranttype(int teamId, int restauranttypeId) => Task.FromResult(true);
        public Task VulStartsituatieAan(int teamId) => Task.CompletedTask;
        public Task<Ronderesultaat> BerekenTeamRonde(int teamId, int rondeId) => throw new NotSupportedException();
        public Task<RondeAfsluitResultaat> SluitRondeAf(int rondeId) => throw new NotSupportedException();
        public Task<Team?> AddTeam(int id) => Task.FromResult<Team?>(null);
        public Task<TeamLid?> AddLid(int teamid) => Task.FromResult<TeamLid?>(null);
        public Task<bool> WijzigTeamnaamAsync(int teamId, string naam) => Task.FromResult(true);
        public Task<bool> WijzigLidnaamAsync(int teamId, int lidId, string naam) => Task.FromResult(true);
         public Task<VerwijderLidResultaat> DeleteLid(int teamid, int lidid) => Task.FromResult(ResultaatOmTerugTeGeven);
         public Task<bool> SlaTeamOp(int id, string naam, List<PutTeamRequest.Lid> leden) => Task.FromResult(true);
    }
    
        [Fact]
    public void GenereerRandomCode_Geeft4tekensTerug()
    {
        //arrange niks want de metode is static

        //act 
        var code = EfTeamStore.GenereerRandomCode();

        //assert 
        Assert.Equal(4,code.Length);
    }

    [Fact]
public void Ronde2_HeeftZesVragen_TweePerCategorie_ElkeBeslissingEenKeer()
{
    var vragen = VraagSeeder.MaakRonde2();

    Assert.Equal(6, vragen.Count);
    Assert.All(vragen.GroupBy(v => v.Categorie), groep => Assert.Equal(2, groep.Count()));
    Assert.Equal(6, vragen.Select(v => v.Beslissing).Distinct().Count());
    Assert.All(vragen, v => Assert.True(v.Min < v.Max));
}

    [Fact]
    public void Ronde3_HeeftZesVragen_TweePerCategorie_ElkeBeslissingEenKeer()
    {
        var vragen = VraagSeeder.MaakRonde3();

        Assert.Equal(6, vragen.Count);
        Assert.All(vragen, v => Assert.Equal(3, v.RondeNummer));
        Assert.Equal(3, vragen.Select(v => v.Categorie).Distinct().Count());
        Assert.All(vragen.GroupBy(v => v.Categorie), groep => Assert.Equal(2, groep.Count()));
        Assert.Equal(6, vragen.Select(v => v.Beslissing).Distinct().Count());
        Assert.All(vragen, v => Assert.True(v.Min < v.Max));
    }

    [Fact]
    public void Ronde4_HeeftZesVragen_TweePerCategorie_ElkeBeslissingEenKeer()
    {
        var vragen = VraagSeeder.MaakRonde4();

        Assert.Equal(6, vragen.Count);
        Assert.All(vragen, v => Assert.Equal(4, v.RondeNummer));
        Assert.Equal(3, vragen.Select(v => v.Categorie).Distinct().Count());
        Assert.All(vragen.GroupBy(v => v.Categorie), groep => Assert.Equal(2, groep.Count()));
        Assert.Equal(6, vragen.Select(v => v.Beslissing).Distinct().Count());
        Assert.All(vragen, v => Assert.True(v.Min < v.Max));
    }

    [Fact]
    public void Ronde3_HeeftAndereTekstenEnHogereMaximaDanRonde2()
    {
        var ronde2 = VraagSeeder.MaakRonde2();

        Assert.All(VraagSeeder.MaakRonde3(), vraag =>
        {
            var vorige = ronde2.Single(v => v.Beslissing == vraag.Beslissing);
            Assert.NotEqual(vorige.Tekst, vraag.Tekst);
            Assert.True(vraag.Max > vorige.Max);
        });
    }


    [Fact]
     public async Task GeefEenLegeLijstTerugAlsErGeenTeamsZijn()
    {
        var fakeStore = new FakeTeamStore{
        TeamsOmTerugTegeven = new List<Team>()};

        //act 
        var teams = await  MapGetTeamsHandler.Handle(5,fakeStore);
        Console.WriteLine(teams);

        //assert
         Assert.IsType<Ok<List<Team>>>(teams);

    }
    [Fact]
public async Task VerwijderLid_LaatsteLid_GeeftConflict()
{
    var store = new FakeTeamStore { ResultaatOmTerugTeGeven = VerwijderLidResultaat.LaatsteLid };

    var result = await DeleteLidHandler.Handle(1, 2, store);

    Assert.IsType<Conflict<string>>(result); 
}

[Fact]
public async Task VerwijderLid_NietGevonden_GeeftNotFound()
{
    var store = new FakeTeamStore { ResultaatOmTerugTeGeven = VerwijderLidResultaat.NietGevonden };

    var result = await DeleteLidHandler.Handle(1, 2, store);

    Assert.IsType<NotFound>(result);
}

[Fact]
public async Task VerwijderLid_Verwijderd_GeeftNoContent()
{
    var store = new FakeTeamStore { ResultaatOmTerugTeGeven = VerwijderLidResultaat.Verwijderd };

    var result = await DeleteLidHandler.Handle(1, 2, store);

    Assert.IsType<NoContent>(result);
}
}

