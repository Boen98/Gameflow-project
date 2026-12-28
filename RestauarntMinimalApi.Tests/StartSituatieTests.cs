using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Xunit;

public class StartsituatieTests
{
    private class FakeTeamStore : ITeamStore
    {
        public Team? TeamOmTerugTeGeven { get; set; }
        public int AantalKeerAutomatischIngevuld { get; set; }

        public Task<List<Team>> Post(int aantalTeams, int aantalLeden, int gamesessieid) => Task.FromResult(new List<Team>());
        public Task<Team?> GetTeam(int id) => Task.FromResult(TeamOmTerugTeGeven);
        public Task<List<Team>> GetTeams(int id) => Task.FromResult(new List<Team>());
        public Task<bool> DeleteTeam(int id) => Task.FromResult(false);
        public Task<(bool Gelukt, string Bericht)> JoinTeam(string teamCode, int gameCode, string userId) => Task.FromResult((false, "niet in de test"));
        public Task<bool> ZetRestauranttype(int teamId, int restauranttypeId) => Task.FromResult(true);

        public Task VulStartsituatieAan(int teamId)
        {
            AantalKeerAutomatischIngevuld++;
            return Task.CompletedTask;
        }
    }

    private class FakeGameSessieStore : IGameSessieStore
    {
        public GameSessie GameSessieOmTerugTeGeven { get; set; } = new GameSessie();

        public Task<GameSessie> PostGameSessie(int startSituatieTijd, int aantalIngesteldeRondes, int tijdVoorRondesInMinuten, int ingesteldeAantalTeams, int ingesteldeAantalSpelersPerTeam, List<DateTimeOffset> startdatums) => Task.FromResult(new GameSessie());
        public Task<GameSessie> GetGameSessie(int gameSessieId) => Task.FromResult(GameSessieOmTerugTeGeven);
        public Task<GameSessie> StartGameSessie(GameSessie gamesessie) => Task.FromResult(gamesessie);
    }

    private static ClaimsPrincipal MaakSpeler(string userId)
    {
        var claims = new List<Claim> { new Claim(ClaimTypes.NameIdentifier, userId) };
        return new ClaimsPrincipal(new ClaimsIdentity(claims, "Test"));
    }

    private static Team MaakTeam(int? restauranttypeId, string userId)
    {
        return new Team
        {
            Id = 1,
            GameSessieId = 1,
            RestauranttypeId = restauranttypeId,
            Leden = new List<TeamLid> { new TeamLid { Id = 1, Naam = "naam 1", UserID = userId, TeamId = 1 } }
        };
    }

    private static GameSessie MaakGameSessie(int startSituatieTijd, DateTime gestartOp)
    {
        return new GameSessie
        {
            GameSessieId = 1,
            GameStatus = "gestart",
            StartSituatieTijd = startSituatieTijd,
            GestartOp = gestartOp
        };
    }

    [Fact]
    public void SessieZonderTimer_HeeftGeenDeadlineEnKiestNietsAutomatisch()
    {
        var gameSessie = MaakGameSessie(0, DateTime.UtcNow.AddHours(-1));
        var team = MaakTeam(null, "speler-1");

        Assert.Null(gameSessie.StartsituatieDeadline());
        Assert.False(StartsituatieRegels.MoetAutomatischKiezen(team, gameSessie, DateTime.UtcNow));
    }

    [Fact]
    public void TijdOmZonderKeuze_KiestAutomatisch()
    {
        var gameSessie = MaakGameSessie(2, DateTime.UtcNow.AddMinutes(-5));
        var team = MaakTeam(null, "speler-1");

        Assert.True(StartsituatieRegels.MoetAutomatischKiezen(team, gameSessie, DateTime.UtcNow));
    }

    [Fact]
    public void TijdOmMetEigenKeuze_KeuzeBlijftBehouden()
    {
        var gameSessie = MaakGameSessie(2, DateTime.UtcNow.AddMinutes(-5));
        var team = MaakTeam(3, "speler-1");

        Assert.False(StartsituatieRegels.MoetAutomatischKiezen(team, gameSessie, DateTime.UtcNow));
    }

    [Fact]
    public void TijdNogNietOm_KiestNietsAutomatisch()
    {
        var gameSessie = MaakGameSessie(10, DateTime.UtcNow);
        var team = MaakTeam(null, "speler-1");

        Assert.False(StartsituatieRegels.MoetAutomatischKiezen(team, gameSessie, DateTime.UtcNow));
    }

    [Fact]
    public void Deadline_IsStarttijdPlusStartsituatieTijd()
    {
        var gestartOp = new DateTime(2026, 12, 24, 14, 0, 0, DateTimeKind.Utc);
        var gameSessie = MaakGameSessie(10, gestartOp);

        Assert.Equal(new DateTime(2026, 12, 24, 14, 10, 0, DateTimeKind.Utc), gameSessie.StartsituatieDeadline());
    }

    [Fact]
    public async Task GetTeam_SpelerIsGeenLid_GeeftForbidEnVultNietsIn()
    {
        var teamStore = new FakeTeamStore { TeamOmTerugTeGeven = MaakTeam(null, "andere-speler") };
        var gameSessieStore = new FakeGameSessieStore();

        var resultaat = await GetTeamHandler.Handle(1, MaakSpeler("speler-1"), teamStore, gameSessieStore);

        Assert.IsType<ForbidHttpResult>(resultaat);
        Assert.Equal(0, teamStore.AantalKeerAutomatischIngevuld);
    }

    [Fact]
    public async Task GetTeam_TeamMetEigenKeuze_GeeftDieKeuzeEnDeadlineTerug()
    {
        var gestartOp = new DateTime(2026, 12, 24, 14, 0, 0, DateTimeKind.Utc);
        var teamStore = new FakeTeamStore { TeamOmTerugTeGeven = MaakTeam(3, "speler-1") };
        var gameSessieStore = new FakeGameSessieStore { GameSessieOmTerugTeGeven = MaakGameSessie(2, gestartOp) };

        var resultaat = await GetTeamHandler.Handle(1, MaakSpeler("speler-1"), teamStore, gameSessieStore);

        var ok = Assert.IsType<Ok<GetTeamResponse>>(resultaat);
        Assert.Equal(3, ok.Value!.RestauranttypeId);
        Assert.Equal(gestartOp.AddMinutes(2), ok.Value.StartsituatieDeadline);
        Assert.Equal(1, teamStore.AantalKeerAutomatischIngevuld);
    }

    [Fact]
    public async Task GetTeam_SessieZonderTimer_GeeftGeenDeadlineTerug()
    {
        var teamStore = new FakeTeamStore { TeamOmTerugTeGeven = MaakTeam(null, "speler-1") };
        var gameSessieStore = new FakeGameSessieStore { GameSessieOmTerugTeGeven = MaakGameSessie(0, DateTime.UtcNow) };

        var resultaat = await GetTeamHandler.Handle(1, MaakSpeler("speler-1"), teamStore, gameSessieStore);

        var ok = Assert.IsType<Ok<GetTeamResponse>>(resultaat);
        Assert.Null(ok.Value!.StartsituatieDeadline);
        Assert.Null(ok.Value.RestauranttypeId);
    }
}