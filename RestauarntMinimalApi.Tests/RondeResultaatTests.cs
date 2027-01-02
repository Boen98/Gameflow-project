using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class RondeResultaatTests
{
    // Team 1 heeft ronde 1 en 2 gespeeld. Ronde 3 is nog open en ronde 9 hoort bij een andere gamesessie.
    private static async Task<GameFlowDb> MaakDb()
    {
        var db = new GameFlowDb(new DbContextOptionsBuilder<GameFlowDb>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

        db.Restauranttypes.Add(new Restauranttype
        {
            Id = 1, Naam = "Cafe", Startbudget = 2000m, StartTevredenheid = 70m, StartDuurzaamheid = 60m
        });
        db.teams.Add(new Team
        {
            Id = 1, GameSessieId = 1, RestauranttypeId = 1,
            Leden = [new TeamLid { Id = 1, TeamId = 1, UserID = "speler-1" }]
        });
        db.teams.Add(new Team
        {
            Id = 2, GameSessieId = 1, RestauranttypeId = 1,
            Leden = [new TeamLid { Id = 2, TeamId = 2, UserID = "speler-2" }]
        });
        db.rondes.AddRange(
            new Ronde { Id = 11, GameSessieId = 1, Nummer = 1, IsAfgesloten = true },
            new Ronde { Id = 12, GameSessieId = 1, Nummer = 2, IsAfgesloten = true },
            new Ronde { Id = 13, GameSessieId = 1, Nummer = 3 },
            new Ronde { Id = 9, GameSessieId = 2, Nummer = 1, IsAfgesloten = true });
        db.ronderesultaten.AddRange(
            MaakResultaat(1, teamId: 1, rondeId: 11, cash: 2100m, score: 30m),
            MaakResultaat(2, teamId: 1, rondeId: 12, cash: 2350m, score: 42.5m),
            // Dit resultaat van een ander team mag niet meetellen in het totaal.
            MaakResultaat(3, teamId: 2, rondeId: 11, cash: 9999m, score: 70m));
        await db.SaveChangesAsync();
        return db;
    }

    private static Ronderesultaat MaakResultaat(int id, int teamId, int rondeId, decimal cash, decimal score) => new()
    {
        Id = id,
        RondeVoortgang = new TeamRondeVoortgang { Id = id, TeamId = teamId, RondeId = rondeId, IsAfgerond = true },
        RestauranttypeId = 1, Cash = cash, Klanttevredenheid = 75m, Duurzaamheid = 62m,
        Omzet = 500m, Kosten = 400m, Winst = 100m, AantalKlanten = 40, Score = score
    };

    private static ClaimsPrincipal MaakSpeler(string userId) =>
        new(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, userId)], "Test"));

    [Fact]
    public async Task Ronde1_GeeftStartwaardenAlsVorigeWaarden()
    {
        await using var db = await MaakDb();

        var resultaat = await GetRondeResultaatHandler.Handle(1, 11, MaakSpeler("speler-1"), new EfTeamStore(db), db);

        var antwoord = Assert.IsType<Ok<GetRondeResultaatResponse>>(resultaat).Value!;
        Assert.Equal(new RondeStats(2000m, 70m, 60m, null, null, null, null), antwoord.Vorig);
        Assert.Equal(new RondeStats(2100m, 75m, 62m, 500m, 400m, 100m, 40), antwoord.Huidig);
        Assert.Equal(30m, antwoord.Score);
        Assert.Equal(30m, antwoord.TotaalScore);
    }

    [Fact]
    public async Task Ronde2_GeeftVorigeRondeEnTotaalVanHetEigenTeam()
    {
        await using var db = await MaakDb();

        var resultaat = await GetRondeResultaatHandler.Handle(1, 12, MaakSpeler("speler-1"), new EfTeamStore(db), db);

        var antwoord = Assert.IsType<Ok<GetRondeResultaatResponse>>(resultaat).Value!;
        Assert.Equal(2, antwoord.RondeNummer);
        Assert.Equal(2100m, antwoord.Vorig!.Cash);
        Assert.Equal(500m, antwoord.Vorig.Omzet);
        Assert.Equal(2350m, antwoord.Huidig.Cash);
        Assert.Equal(42.5m, antwoord.Score);
        Assert.Equal(72.5m, antwoord.TotaalScore);
    }

    [Fact]
    public async Task OpenRonde_GeeftConflict()
    {
        await using var db = await MaakDb();

        var resultaat = await GetRondeResultaatHandler.Handle(1, 13, MaakSpeler("speler-1"), new EfTeamStore(db), db);

        Assert.IsType<Conflict<string>>(resultaat);
    }

    [Fact]
    public async Task SpelerVanAnderTeam_GeeftForbid()
    {
        await using var db = await MaakDb();

        var resultaat = await GetRondeResultaatHandler.Handle(1, 11, MaakSpeler("speler-2"), new EfTeamStore(db), db);

        Assert.IsType<ForbidHttpResult>(resultaat);
    }

    [Theory]
    [InlineData(99, 11)] // team bestaat niet
    [InlineData(1, 99)] // ronde bestaat niet
    [InlineData(1, 9)] // ronde hoort bij een andere gamesessie
    [InlineData(2, 12)] // team heeft geen resultaat in deze ronde
    public async Task OnbekendTeamRondeOfResultaat_GeeftNotFound(int teamId, int rondeId)
    {
        await using var db = await MaakDb();

        var resultaat = await GetRondeResultaatHandler.Handle(teamId, rondeId, MaakSpeler($"speler-{teamId}"), new EfTeamStore(db), db);

        Assert.IsType<NotFound<string>>(resultaat);
    }
}