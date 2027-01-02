using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class StartsituatieTests
{
    private class FakeTeamStore : ITeamStore
    {
        public Team? TeamOmTerugTeGeven { get; set; }
        public int AantalKeerAutomatischIngevuld { get; set; }

        // Welk type de fake kiest als de tijd om is, null betekent dat de tijd nog niet om is
        public int? TypeBijAutomatischInvullen { get; set; }

        public Team? AddTeamResultaat { get; set; }
        public TeamLid? AddLidResultaat { get; set; }
        public bool DeleteTeamResultaat { get; set; }
        public bool DeleteLidResultaat { get; set; }
        public bool LeaveTeamResultaat { get; set; }

        public Task<List<Team>> Post(int aantalTeams, int aantalLeden, int gamesessieid) => Task.FromResult(new List<Team>());
        public Task<Team?> GetTeam(int id) => Task.FromResult(TeamOmTerugTeGeven);
        public Task<List<Team>> GetTeams(int id) => Task.FromResult(new List<Team>());
        public Task<(bool Gelukt, string Bericht)> JoinTeam(string teamCode, int gameCode, string userId) => Task.FromResult((false, "niet in de test"));
        public Task<bool> ZetRestauranttype(int teamId, int restauranttypeId) => Task.FromResult(true);
        public Task<Ronderesultaat> BerekenTeamRonde(int teamId, int rondeId) => throw new NotSupportedException();
        public Task<RondeAfsluitResultaat> SluitRondeAf(int rondeId) => throw new NotSupportedException();
        public Task<Team?> AddTeam(int id) => Task.FromResult(AddTeamResultaat);
        public Task<TeamLid?> AddLid(int teamid) => Task.FromResult(AddLidResultaat);
        public Task<bool> DeleteTeam(int id) => Task.FromResult(DeleteTeamResultaat);
        public Task<VerwijderLidResultaat> DeleteLid(int teamid, int lidid) => Task.FromResult(VerwijderLidResultaat.NietGevonden);
        public Task<bool> LeaveTeam(int teamId, string userId) => Task.FromResult(LeaveTeamResultaat);
        public Task<bool> WijzigTeamnaamAsync(int teamId, string naam) => Task.FromResult(true);
        public Task<bool> WijzigLidnaamAsync(int teamId, int lidId, string naam) => Task.FromResult(true);
        public Task<bool> SlaTeamOp(int id, string naam, List<PutTeamRequest.Lid> leden) => Task.FromResult(true);
        public Task VulStartsituatieAan(int teamId)
        {
            AantalKeerAutomatischIngevuld++;

            if (TeamOmTerugTeGeven is not null && TeamOmTerugTeGeven.RestauranttypeId is null && TypeBijAutomatischInvullen is not null)
            {
                TeamOmTerugTeGeven.RestauranttypeId = TypeBijAutomatischInvullen;
            }

            return Task.CompletedTask;
        }
    }

    private static GameFlowDb MaakDb()
    {
        var options = new DbContextOptionsBuilder<GameFlowDb>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new GameFlowDb(options);
    }

    private class FakeGameSessieStore : IGameSessieStore
    {
        public GameSessie GameSessieOmTerugTeGeven { get; set; } = new GameSessie();
        public List<Ronde> RondesOmTerugTeGeven { get; set; } = new List<Ronde>();
        public List<GameSessieOverzicht> OverzichtOmTerugTeGeven { get; set; } = new List<GameSessieOverzicht>();

        public Task<GameSessie> PostGameSessie(int startSituatieTijd, int aantalIngesteldeRondes, int tijdVoorRondesInMinuten, int ingesteldeAantalTeams, int ingesteldeAantalSpelersPerTeam, List<DateTimeOffset> startdatums) => Task.FromResult(new GameSessie());
        public Task<GameSessie> GetGameSessie(int gameSessieId) => Task.FromResult(GameSessieOmTerugTeGeven);
        public Task<GameSessie> StartGameSessie(GameSessie gamesessie) => Task.FromResult(gamesessie);
        public Task<List<Ronde>> GetRondes(int gameSessieId) => Task.FromResult(RondesOmTerugTeGeven);
        public Task<List<GameSessieOverzicht>> GetGameSessies() => Task.FromResult(OverzichtOmTerugTeGeven);
    }

    private class FakeVraagStore : IVraagStore
    {
        public Task<List<Vraag>> GetVragenVanRondeAsync(int rondeNummer) => Task.FromResult(new List<Vraag>());
    }

    // Minimale gebruikersopslag, zodat UserManager de ingelogde speler kan vinden
    private class FakeUserStore : IUserStore<User>
    {
        private readonly User _gebruiker;

        public FakeUserStore(string userId)
        {
            _gebruiker = new User { Id = userId };
        }

        public Task<User?> FindByIdAsync(string userId, CancellationToken cancellationToken)
        {
            if (userId == _gebruiker.Id)
            {
                return Task.FromResult<User?>(_gebruiker);
            }

            return Task.FromResult<User?>(null);
        }

        public Task<IdentityResult> CreateAsync(User user, CancellationToken cancellationToken) => Task.FromResult(IdentityResult.Success);
        public Task<IdentityResult> DeleteAsync(User user, CancellationToken cancellationToken) => Task.FromResult(IdentityResult.Success);
        public Task<IdentityResult> UpdateAsync(User user, CancellationToken cancellationToken) => Task.FromResult(IdentityResult.Success);
        public Task<User?> FindByNameAsync(string normalizedUserName, CancellationToken cancellationToken) => Task.FromResult<User?>(null);
        public Task<string?> GetNormalizedUserNameAsync(User user, CancellationToken cancellationToken) => Task.FromResult<string?>(null);
        public Task<string> GetUserIdAsync(User user, CancellationToken cancellationToken) => Task.FromResult(user.Id);
        public Task<string?> GetUserNameAsync(User user, CancellationToken cancellationToken) => Task.FromResult<string?>(null);
        public Task SetNormalizedUserNameAsync(User user, string? normalizedName, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task SetUserNameAsync(User user, string? userName, CancellationToken cancellationToken) => Task.CompletedTask;
        public void Dispose() { }
    }

    private static UserManager<User> MaakUserManager(string userId)
    {
        return new UserManager<User>(
            new FakeUserStore(userId),
            Options.Create(new IdentityOptions()),
            new PasswordHasher<User>(),
            new List<IUserValidator<User>>(),
            new List<IPasswordValidator<User>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            null!,
            NullLogger<UserManager<User>>.Instance);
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

    private static List<Ronde> MaakRondeInDeToekomst()
    {
        return new List<Ronde>
        {
            new Ronde { Id = 1, GameSessieId = 1, Nummer = 1, GeplandeStartMoment = DateTime.UtcNow.AddDays(1) }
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
        var teamStore = new FakeTeamStore { TeamOmTerugTeGeven = MaakTeam(3, "speler-1"), TypeBijAutomatischInvullen = 5 };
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

    [Fact]
    public async Task Ronde_RechtstreeksNaDeadline_KrijgtAutomatischTypeEnGeenFoutmelding()
    {
        var team = MaakTeam(null, "speler-1");
        var teamStore = new FakeTeamStore { TeamOmTerugTeGeven = team, TypeBijAutomatischInvullen = 2 };
        var gameSessieStore = new FakeGameSessieStore
        {
            GameSessieOmTerugTeGeven = MaakGameSessie(2, DateTime.UtcNow.AddMinutes(-5)),
            RondesOmTerugTeGeven = MaakRondeInDeToekomst()
        };

        using var db = MaakDb();

        db.Restauranttypes.Add(new Restauranttype
        {
            Id = 2,
            Naam = "Cafe",
            Prijs = 10m
        });

        await db.SaveChangesAsync();

        var resultaat = await GetTeamRondeHandler.Handle(1, MaakSpeler("speler-1"), MaakUserManager("speler-1"), teamStore, gameSessieStore, new FakeVraagStore(), db);

        var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(resultaat);
        Assert.Equal(200, status.StatusCode);
        Assert.Equal(2, team.RestauranttypeId);
        Assert.Equal(1, teamStore.AantalKeerAutomatischIngevuld);
    }

    [Fact]
    public async Task Ronde_ZonderTypeVoorDeadline_GeeftVulEerstJeStartsituatieIn()
    {
        var teamStore = new FakeTeamStore { TeamOmTerugTeGeven = MaakTeam(null, "speler-1") };
        var gameSessieStore = new FakeGameSessieStore
        {
            GameSessieOmTerugTeGeven = MaakGameSessie(10, DateTime.UtcNow),
            RondesOmTerugTeGeven = MaakRondeInDeToekomst()
        };

        using var db = MaakDb();

        var resultaat = await GetTeamRondeHandler.Handle(1, MaakSpeler("speler-1"), MaakUserManager("speler-1"), teamStore, gameSessieStore, new FakeVraagStore(), db);

        var badRequest = Assert.IsType<BadRequest<string>>(resultaat);
        Assert.Equal("Vul eerst je startsituatie in.", badRequest.Value);
    }

    [Fact]
    public async Task Ronde_SpelerIsGeenLid_GeeftForbidEnVultNietsIn()
    {
        var teamStore = new FakeTeamStore { TeamOmTerugTeGeven = MaakTeam(null, "andere-speler"), TypeBijAutomatischInvullen = 2 };
        var gameSessieStore = new FakeGameSessieStore { GameSessieOmTerugTeGeven = MaakGameSessie(2, DateTime.UtcNow.AddMinutes(-5)) };

        using var db = MaakDb();

        var resultaat = await GetTeamRondeHandler.Handle(1, MaakSpeler("speler-1"), MaakUserManager("speler-1"), teamStore, gameSessieStore, new FakeVraagStore(), db);

        Assert.IsType<ForbidHttpResult>(resultaat);
        Assert.Equal(0, teamStore.AantalKeerAutomatischIngevuld);
    }

    [Fact]
    public async Task Ronde_GeeftIdVanLaatstAfgeslotenRonde()
    {
        var teamStore = new FakeTeamStore { TeamOmTerugTeGeven = MaakTeam(2, "speler-1") };
        var gameSessieStore = new FakeGameSessieStore
        {
            GameSessieOmTerugTeGeven = MaakGameSessie(2, DateTime.UtcNow.AddMinutes(-5)),
            RondesOmTerugTeGeven =
            [
                new Ronde { Id = 22, GameSessieId = 1, Nummer = 2, IsAfgesloten = true },
                new Ronde { Id = 31, GameSessieId = 1, Nummer = 1, IsAfgesloten = true },
                new Ronde { Id = 23, GameSessieId = 1, Nummer = 3, GeplandeStartMoment = DateTime.UtcNow.AddDays(1) }
            ]
        };

        using var db = MaakDb();
        db.Restauranttypes.Add(new Restauranttype { Id = 2, Naam = "Cafe", Prijs = 10m });
        await db.SaveChangesAsync();

        var resultaat = await GetTeamRondeHandler.Handle(1, MaakSpeler("speler-1"), MaakUserManager("speler-1"), teamStore, gameSessieStore, new FakeVraagStore(), db);

        var antwoord = Assert.IsAssignableFrom<IValueHttpResult>(resultaat).Value!;
        Assert.Equal(22, antwoord.GetType().GetProperty("laatstAfgeslotenRondeId")!.GetValue(antwoord));
    }
}
