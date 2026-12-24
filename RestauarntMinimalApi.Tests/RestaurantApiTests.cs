using Microsoft.AspNetCore.Http.HttpResults;
using Xunit;

public class unitTests

{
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

        public Task<List<Team>> Post(int aantalTeams, int aantalLeden, int gamesessieid) => Task.FromResult(new List<Team>());

        public Task<Team?> GetTeam(int id) => Task.FromResult<Team?>(null); 
        public Task<List<Team>> GetTeams(int id) => Task.FromResult(TeamsOmTerugTegeven);  

        public Task<bool> DeleteTeam(int id) => Task.FromResult(false);

        public Task<(bool Gelukt, string Bericht)> JoinTeam(string teamCode, int gameCode, string userId) => Task.FromResult((false, "niet in de test"));

        public Task ZetRestauranttype(Team team, int restauranttypeId)
        {
            team.RestauranttypeId = restauranttypeId;
            return Task.CompletedTask;
        }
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
}
