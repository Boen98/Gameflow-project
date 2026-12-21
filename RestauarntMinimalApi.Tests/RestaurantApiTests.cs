using Microsoft.AspNetCore.Http.HttpResults;
using Xunit;

public class unitTests

{
    private static RondeScoreInvoer FastfoodVoorbeeld => new(
        Omzet: 1_080m,
        Kosten: 860m,
        Klanttevredenheid: 75m,
        Personeelstevredenheid: 67m,
        Marketingbereik: 0m,
        Reputatie: 71m,
        StrategieControleA: true,
        StrategieControleB: true);

    [Fact]
    public void Punten_OpDeNorm_GeeftMaximum()
    {
        var punten = ScoreBerekening.Punten(100m, 100m, 12m);
        Assert.Equal(12m, punten);
    }

    [Fact]
    public void Punten_OnderDeNorm_GeeftEvenredigMinderPunten()
    {
        var punten = ScoreBerekening.Punten(25m, 100m, 12m);
        Assert.Equal(3m, punten);
    }

    [Fact]
    public void Punten_BovenDeNorm_GeeftNooitMeerDanHetMaximum()
    {
        var punten = ScoreBerekening.Punten(125m, 100m, 12m);
        Assert.Equal(12m, punten);
    }

    [Fact]
    public void BerekenRondescore_VoorbeeldUitHetSpelontwerp_Geeft76Komma5Punten()
    {
        var score = ScoreBerekening.BerekenRondescore(ScoreNormen.Fastfood, FastfoodVoorbeeld);

        Assert.Equal(61.5m, score.Resultaatpunten, 10);
        Assert.Equal(15m, score.Strategie);
        Assert.Equal(76.5m, score.Totaal, 10);
    }

    [Fact]
    public void BerekenRondescore_GebruiktDeBasisVanHetRestauranttype()
    {
        var basiswaarden = new[]
        {
            ScoreNormen.Fastfood, ScoreNormen.Cafe, ScoreNormen.Bistro,
            ScoreNormen.LuxeRestaurant, ScoreNormen.Foodtruck
        };
        foreach (var basis in basiswaarden)
        {
            var ronde = FastfoodVoorbeeld with { Omzet = basis.Omzet, Kosten = basis.Omzet - basis.Winst };
            var score = ScoreBerekening.BerekenRondescore(basis, ronde);

            Assert.Equal(8.3333333333m, score.Omzet, 10);
            Assert.Equal(16.6666666667m, score.Winst, 10);
            Assert.Equal(10m, score.Kostenbeheersing);
        }
    }

    [Fact]
    public void BerekenRondescore_BijNulOmzetEnVerlies_GeeftGeenFinancielePunten()
    {
        var ronde = FastfoodVoorbeeld with { Omzet = 0m, StrategieControleB = false };
        var score = ScoreBerekening.BerekenRondescore(ScoreNormen.Fastfood, ronde, vorigeOmzet: 0m);

        Assert.Equal(0m, score.Omzet);
        Assert.Equal(0m, score.Kostenbeheersing);
        Assert.Equal(0m, score.Winst);
        Assert.Equal(5m, score.Omzetgroei);
        Assert.Equal(7.5m, score.Strategie);
    }

    [Fact]
    public void BerekenRondescore_BerekentKostenbeheersingEnGroei()
    {
        var ronde = FastfoodVoorbeeld with { Omzet = 110m, Kosten = 110m };
        var score = ScoreBerekening.BerekenRondescore(ScoreNormen.Cafe, ronde, vorigeOmzet: 100m);

        Assert.Equal(5m, score.Kostenbeheersing);
        Assert.Equal(6.6666666667m, score.Omzetgroei, 10);
    }

    [Fact]
    public void BerekenRondescore_MaximaleResultatenEnStrategie_Geven100Punten()
    {
        var ronde = new RondeScoreInvoer(2_000m, 400m, 100m, 100m, 2_500m, 100m, true, true);
        var score = ScoreBerekening.BerekenRondescore(ScoreNormen.Fastfood, ronde, vorigeOmzet: 1_000m);

        Assert.Equal(85m, score.Resultaatpunten);
        Assert.Equal(100m, score.Totaal);
    }

    [Theory]
    [InlineData(ScoreHoofddoel.MaximaleWinst, 5, 6)]
    [InlineData(ScoreHoofddoel.SterkeGroei, 0, 1)]
    [InlineData(ScoreHoofddoel.TevredenKlanten, 15, 17)]
    [InlineData(ScoreHoofddoel.GezondeFinancien, 1, 1)]
    [InlineData(ScoreHoofddoel.EfficientWerken, 1, 2)]
    [InlineData(ScoreHoofddoel.GoedWerkgeverschap, 353, 425)]
    public void BerekenEindscore_BerekentRealisatiePerHoofddoel(ScoreHoofddoel doel, int teller, int noemer)
    {
        var rondes = Enumerable.Repeat(FastfoodVoorbeeld, 5).ToArray();
        var score = ScoreBerekening.BerekenEindscore(ScoreNormen.Fastfood, doel, rondes);

        Assert.Equal((decimal)teller / noemer, score.Doelrealisatie, 10);
    }

    [Fact]
    public void BerekenEindscore_WegtDeVijfRondescoresEnDoelrealisatie()
    {
        var rondes = Enumerable.Repeat(FastfoodVoorbeeld, 5).ToArray();
        var score = ScoreBerekening.BerekenEindscore(ScoreNormen.Fastfood, ScoreHoofddoel.MaximaleWinst, rondes);

        Assert.Equal(72.5m, score.GemiddeldeRondescore, 10);
        Assert.Equal(75.75m, score.Totaal, 10);
    }

    [Fact]
    public void BerekenEindscore_KlantdoelSlaatRondeEenOver()
    {
        var rondes = Enumerable.Repeat(FastfoodVoorbeeld with { Klanttevredenheid = 85m }, 5).ToArray();
        rondes[0] = rondes[0] with { Klanttevredenheid = 0m };

        var score = ScoreBerekening.BerekenEindscore(ScoreNormen.Fastfood, ScoreHoofddoel.TevredenKlanten, rondes);

        Assert.Equal(1m, score.Doelrealisatie);
    }

    [Fact]
    public void BerekenEindscore_VereistVijfRondes()
    {
        var rondes = Enumerable.Repeat(FastfoodVoorbeeld, 4).ToArray();

        Assert.Throws<ArgumentException>(() =>
            ScoreBerekening.BerekenEindscore(ScoreNormen.Fastfood, ScoreHoofddoel.MaximaleWinst, rondes));
    }

            private class FakeTeamStore : ITeamStore
    {
        public List<Team> TeamsOmTerugTegeven { get; set; } = new List<Team>();

        public Task<List<Team>> Post(int aantalTeams, int aantalLeden, int gamesessieid) => Task.FromResult(new List<Team>());

        public Task<Team?> GetTeam(int id) => Task.FromResult<Team?>(null); 
        public Task<List<Team>> GetTeams(int id) => Task.FromResult(TeamsOmTerugTegeven);  

        public Task<bool> DeleteTeam(int id) => Task.FromResult(false);

        public Task<(bool Gelukt, string Bericht)> JoinTeam(string teamCode, int gameCode, string userId) => Task.FromResult((false, "niet in de test"));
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