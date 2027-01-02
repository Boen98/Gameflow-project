using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

public class RondeAfsluitenTests
{
    [Fact]
    public async Task AlleenAdminSluitZonderTimerAfEnSlaatAlleResultatenEenKeerOp()
    {
        var teller = new Opslagteller();
        var opties = MaakOpties(teller);
        await using var db = new GameFlowDb(opties);
        await RestauranttypeSeeder.SeedAsync(db);
        await VraagSeeder.SeedRonde1(db);
        await VraagSeeder.SeedRonde2(db);
        var fastfood = await db.Restauranttypes.SingleAsync(t => t.Naam == "Fast food restaurant");
        var eerste = new Ronde { Nummer = 1 };
        var tweede = new Ronde { Nummer = 2 };
        var sessie = new GameSessie
        {
            GameStatus = "gestart", GestartOp = DateTime.UnixEpoch, StartSituatieTijd = 0,
            TijdVoorRondesInMinuten = 0, Rondes = [eerste, tweede]
        };
        db.gameSessies.Add(sessie);
        await db.SaveChangesAsync();
        var ingeleverd = new Team { Teamcode = "VOL1", GameSessieId = sessie.GameSessieId, RestauranttypeId = fastfood.Id };
        var nietIngeleverd = new Team { Teamcode = "OPEN", GameSessieId = sessie.GameSessieId };
        db.teams.AddRange(ingeleverd, nietIngeleverd);
        await db.SaveChangesAsync();
        db.teamRondeVoortgangen.Add(new TeamRondeVoortgang { TeamId = ingeleverd.Id, RondeId = eerste.Id, IsAfgerond = true });
        var vragen = await db.vragen.Where(v => v.RondeNummer == 1).ToListAsync();
        foreach (var vraag in vragen)
        {
            db.teamAntwoorden.Add(new TeamAntwoord
            {
                TeamId = ingeleverd.Id,
                VraagId = vraag.Id,
                Waarde = vraag.Beslissing switch
                {
                    Beslissing.Menuprijs => 12m,
                    Beslissing.Personeel => 3m,
                    Beslissing.Inkoopbudget => 360m,
                    _ => vraag.Min
                }
            });
        }
        await db.SaveChangesAsync();
        int opslagVoorAfsluiten = teller.Aantal;

        await using var app = await StartTestApp(opties);
        using var speler = app.GetTestClient();
        speler.DefaultRequestHeaders.Add("Testrol", "Speler");
        using var admin = app.GetTestClient();
        admin.DefaultRequestHeaders.Add("Testrol", "Admin");
        string eersteRoute = $"/rondes/{eerste.Id}/afsluiten";
        string tweedeRoute = $"/rondes/{tweede.Id}/afsluiten";

        string swagger = await admin.GetStringAsync("/swagger/v1/swagger.json");
        Assert.Contains("/rondes/{id}/afsluiten", swagger);
        using var verboden = await speler.PostAsync(eersteRoute, null);
        Assert.Equal(HttpStatusCode.Forbidden, verboden.StatusCode);
        using var teVroeg = await admin.PostAsync(tweedeRoute, null);
        Assert.Equal(HttpStatusCode.Conflict, teVroeg.StatusCode);
        Assert.Equal(opslagVoorAfsluiten, teller.Aantal);

        using var afgesloten = await admin.PostAsync(eersteRoute, null);
        Assert.Equal(HttpStatusCode.NoContent, afgesloten.StatusCode);
        using var herhaald = await admin.PostAsync(eersteRoute, null);
        Assert.Equal(HttpStatusCode.Conflict, herhaald.StatusCode);
        Assert.Equal(opslagVoorAfsluiten + 1, teller.Aantal);

        await using var controleDb = new GameFlowDb(opties);
        Assert.True((await controleDb.rondes.FindAsync(eerste.Id))!.IsAfgesloten);
        var resultaten = await controleDb.ronderesultaten.Include(r => r.RondeVoortgang).ToListAsync();
        Assert.Equal(2, resultaten.Count);
        Assert.All(resultaten, r => Assert.Equal(eerste.Id, r.RondeVoortgang.RondeId));
        var resultaatIngeleverd = resultaten.Single(r => r.RondeVoortgang.TeamId == ingeleverd.Id);
        var resultaatNietIngeleverd = resultaten.Single(r => r.RondeVoortgang.TeamId == nietIngeleverd.Id);
        Assert.Equal(2_220m, resultaatIngeleverd.Cash);
        Assert.True(resultaatIngeleverd.Score > 0m);
        Assert.Equal(0m, resultaatNietIngeleverd.Score);
        Assert.NotNull(resultaatNietIngeleverd.RestauranttypeId);
        Assert.False(resultaatNietIngeleverd.RondeVoortgang.IsAfgerond);
        Assert.Null((await controleDb.teams.FindAsync(nietIngeleverd.Id))!.RestauranttypeId);

        var laatTeam = new Team { Teamcode = "LAAT", GameSessieId = sessie.GameSessieId };
        db.teams.Add(laatTeam);
        await db.SaveChangesAsync();
        int opslagVoorTweedeRonde = teller.Aantal;
        using var volgende = await admin.PostAsync(tweedeRoute, null);
        Assert.Equal(HttpStatusCode.NoContent, volgende.StatusCode);
        Assert.Equal(opslagVoorTweedeRonde + 1, teller.Aantal);

        var laatResultaat = await controleDb.ronderesultaten.AsNoTracking().Include(r => r.RondeVoortgang)
            .Where(r => r.RondeVoortgang.TeamId == laatTeam.Id).ToListAsync();
        var eersteVanLaatTeam = laatResultaat.Single(r => r.RondeVoortgang.RondeId == eerste.Id);
        var tweedeVanLaatTeam = laatResultaat.Single(r => r.RondeVoortgang.RondeId == tweede.Id);
        Assert.Equal(eersteVanLaatTeam.RestauranttypeId, tweedeVanLaatTeam.RestauranttypeId);
        Assert.Equal(eersteVanLaatTeam.Cash + tweedeVanLaatTeam.Winst, tweedeVanLaatTeam.Cash);
        Assert.All(laatResultaat, r => Assert.Equal(0m, r.Score));
    }

    [Fact]
    public async Task MislukteBerekeningLaatRondeOpenEnBewaartGeenDeelresultaat()
    {
        var opties = MaakOpties(new Opslagteller());
        await using var db = new GameFlowDb(opties);
        await RestauranttypeSeeder.SeedAsync(db);
        var restauranttype = await db.Restauranttypes.SingleAsync(t => t.Naam == "Cafe");
        var ongeldigType = new Restauranttype { Naam = "Onbekend type", Prijs = 10m };
        var ronde = new Ronde { Nummer = 1 };
        var sessie = new GameSessie { Rondes = [ronde] };
        db.AddRange(ongeldigType, sessie);
        await db.SaveChangesAsync();
        db.teams.Add(new Team { Teamcode = "GOED", GameSessieId = sessie.GameSessieId, RestauranttypeId = restauranttype.Id });
        await db.SaveChangesAsync();
        db.teams.Add(new Team { Teamcode = "FOUT", GameSessieId = sessie.GameSessieId, RestauranttypeId = ongeldigType.Id });
        await db.SaveChangesAsync();

        await using var verzoekDb = new GameFlowDb(opties);
        await Assert.ThrowsAsync<InvalidOperationException>(() => new EfTeamStore(verzoekDb).SluitRondeAf(ronde.Id));

        await using var controleDb = new GameFlowDb(opties);
        Assert.False((await controleDb.rondes.FindAsync(ronde.Id))!.IsAfgesloten);
        Assert.Empty(await controleDb.ronderesultaten.ToListAsync());
        Assert.Empty(await controleDb.teamRondeVoortgangen.ToListAsync());
    }

    private static DbContextOptions<GameFlowDb> MaakOpties(Opslagteller teller) =>
        new DbContextOptionsBuilder<GameFlowDb>().UseInMemoryDatabase(Guid.NewGuid().ToString())
            .AddInterceptors(teller).Options;

    private static async Task<WebApplication> StartTestApp(DbContextOptions<GameFlowDb> opties)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        builder.Services.AddScoped(_ => new GameFlowDb(opties));
        builder.Services.AddScoped<ITeamStore, EfTeamStore>();
        builder.Services.AddAuthentication("Test")
            .AddScheme<AuthenticationSchemeOptions, Testauthenticatie>("Test", _ => { });
        builder.Services.AddAuthorization();
        var app = builder.Build();
        app.UseSwagger();
        app.MapPostRondeAfsluitenEndpoint();
        await app.StartAsync();
        return app;
    }

    private sealed class Opslagteller : SaveChangesInterceptor
    {
        public int Aantal { get; private set; }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            Aantal++;
            return ValueTask.FromResult(result);
        }
    }

    private sealed class Testauthenticatie(
        IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.TryGetValue("Testrol", out var rol))
            {
                return Task.FromResult(AuthenticateResult.NoResult());
            }

            var identiteit = new ClaimsIdentity([new Claim(ClaimTypes.Role, rol.ToString())], Scheme.Name);
            return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identiteit), Scheme.Name)));
        }
    }
}
