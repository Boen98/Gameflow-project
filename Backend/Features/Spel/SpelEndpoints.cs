using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

public static class SpelEndpoints
{
    public static void MapSpelEndpoints(this IEndpointRouteBuilder app)
    {
        var spel = app.MapGroup("/spel").RequireAuthorization("IsPlayer");
        spel.MapGet("", HaalSpeloptiesOp);
        spel.MapGet("/{teamId:int}", HaalSpelOp);
        spel.MapPost("/{teamId:int}/startsituatie", KiesStartsituatie);
        spel.MapPost("/{teamId:int}/rondes/{nummer:int}/prognose", MaakPrognose);
        spel.MapPost("/{teamId:int}/rondes/{nummer:int}", DienRondeIn);
    }

    private static async Task<IResult> HaalSpeloptiesOp(ClaimsPrincipal gebruiker, GameFlowDb db, CancellationToken ct)
    {
        var gebruikerId = gebruiker.FindFirstValue(ClaimTypes.NameIdentifier);
        if (gebruikerId is null) return Results.Unauthorized();

        var teams = await db.teams.AsNoTracking().Where(team => team.Leden.Any(lid => lid.UserID == gebruikerId))
            .OrderByDescending(team => team.GameSessieId).ThenBy(team => team.Id)
            .Select(team => new { team.Id, team.Teamnaam, team.GameSessieId }).ToListAsync(ct);

        return Results.Ok(new
        {
            Teams = teams,
            RestaurantSpel.Restaurants,
            RestaurantSpel.Strategieen,
            Doelen = new[]
            {
                new DoelOptie(ScoreHoofddoel.MaximaleWinst, "Maximale winst"),
                new DoelOptie(ScoreHoofddoel.SterkeGroei, "Sterke groei"),
                new DoelOptie(ScoreHoofddoel.TevredenKlanten, "Tevreden klanten"),
                new DoelOptie(ScoreHoofddoel.GezondeFinancien, "Gezonde financiën"),
                new DoelOptie(ScoreHoofddoel.EfficientWerken, "Efficiënt werken"),
                new DoelOptie(ScoreHoofddoel.GoedWerkgeverschap, "Goed werkgeverschap")
            }
        });
    }

    private static async Task<IResult> HaalSpelOp(int teamId, ClaimsPrincipal gebruiker, GameFlowDb db, CancellationToken ct)
    {
        var context = await HaalTeamContextOp(teamId, gebruiker, db, ct);
        if (context is null) return Results.NotFound();

        var (team, sessie, spel) = context;
        var resultaten = spel?.Resultaten.OrderBy(resultaat => resultaat.Nummer).ToArray() ?? [];
        var restaurant = spel is null ? null : RestaurantSpel.Profiel(spel.Restauranttype);
        var volgende = sessie.Rondes.OrderBy(ronde => ronde.Nummer).FirstOrDefault(ronde => ronde.Nummer > resultaten.Length);
        var historie = restaurant is null ? [] : MaakHistorie(restaurant, resultaten);
        var invoer = historie.Select(ronde => ronde.Resultaat).ToArray();
        var doelvoortgang = spel is null ? null : ScoreBerekening.BerekenDoelvoortgang(restaurant!.ScoreBasis, spel.Hoofddoel, invoer);
        var eindscore = spel is not null && resultaten.Length == ScoreNormen.AantalRondes
            ? ScoreBerekening.BerekenEindscore(restaurant!.ScoreBasis, spel.Hoofddoel, invoer)
            : null;

        return Results.Ok(new
        {
            Team = new { team.Id, team.Teamnaam, team.GameSessieId },
            AantalRondes = sessie.Rondes.Count,
            Restaurant = restaurant,
            Hoofddoel = spel?.Hoofddoel,
            Doelvoortgang = doelvoortgang,
            Strategie = spel is null ? null : RestaurantSpel.Strategieen.Single(optie => optie.Strategie == spel.Strategie),
            Stand = resultaten.LastOrDefault()?.NaarStand() ?? RestaurantStand.Begin,
            VolgendeRonde = volgende is null ? null : new
            {
                volgende.Nummer,
                Startmoment = new DateTimeOffset(DateTime.SpecifyKind(volgende.GeplandeStartMoment, DateTimeKind.Utc)),
                volgende.Eventfactor,
                IsOpen = !volgende.IsAfgesloten && volgende.GeplandeStartMoment <= DateTime.UtcNow
            },
            Resultaten = historie,
            Eindscore = eindscore,
            Ranglijst = await HaalRanglijstOp(sessie.GameSessieId, eindscore is not null, db, ct)
        });
    }

    private static async Task<IResult> KiesStartsituatie(int teamId, SpelStartKeuze keuzes, ClaimsPrincipal gebruiker,
        GameFlowDb db, CancellationToken ct)
    {
        var context = await HaalTeamContextOp(teamId, gebruiker, db, ct);
        if (context is null) return Results.NotFound();
        if (context.Spel is not null) return Melding(409, "De startsituatie van dit team is al gekozen.");
        if (keuzes.Restauranttype is not { } restaurant || !Enum.IsDefined(restaurant) ||
            keuzes.Hoofddoel is not { } doel || !Enum.IsDefined(doel) ||
            keuzes.Strategie is not { } strategie || !Enum.IsDefined(strategie))
        {
            return Melding(400, "Kies een restauranttype, hoofddoel en strategie.");
        }

        var spel = new TeamSpel { TeamId = teamId, Restauranttype = restaurant, Hoofddoel = doel, Strategie = strategie };
        db.TeamSpellen.Add(spel);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            if (await db.TeamSpellen.AnyAsync(s => s.TeamId == teamId, ct))
                return Melding(409, "Een teamgenoot heeft de startsituatie al opgeslagen.");
            throw;
        }
        return Results.NoContent();
    }

    private static async Task<IResult> MaakPrognose(int teamId, int nummer, SpelKeuzes keuzes, ClaimsPrincipal gebruiker,
        GameFlowDb db, CancellationToken ct)
    {
        var (ronde, fout) = await BereidRondeVoor(teamId, nummer, keuzes, gebruiker, db, ct);
        return fout ?? Results.Ok(ronde!.Prognose);
    }

    private static async Task<IResult> DienRondeIn(int teamId, int nummer, SpelKeuzes keuzes, ClaimsPrincipal gebruiker,
        GameFlowDb db, CancellationToken ct)
    {
        var (ronde, fout) = await BereidRondeVoor(teamId, nummer, keuzes, gebruiker, db, ct);
        if (fout is not null) return fout;
        var (stand, prognose) = ronde!;
        if (!prognose.Betaalbaar && !prognose.MinimaleUitgavenToegestaan)
            return Melding(400, "Deze keuzes passen niet binnen je kas. Pas je uitgaven aan.");

        db.TeamRondeResultaten.Add(TeamRondeResultaat.Maak(teamId, nummer, RestaurantSpel.SpeelRonde(stand, keuzes, prognose), keuzes));
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            if (await db.TeamRondeResultaten.AnyAsync(r => r.TeamId == teamId && r.Nummer == nummer, ct))
                return Melding(409, "Een teamgenoot heeft deze ronde al ingediend.");
            throw;
        }
        return Results.NoContent();
    }

    private static async Task<(VoorbereideRonde? Ronde, IResult? Fout)> BereidRondeVoor(int teamId, int nummer,
        SpelKeuzes keuzes, ClaimsPrincipal gebruiker, GameFlowDb db, CancellationToken ct)
    {
        var context = await HaalTeamContextOp(teamId, gebruiker, db, ct);
        if (context is null) return (null, Results.NotFound());
        var (_, sessie, spel) = context;
        if (spel is null) return (null, Melding(409, "Kies eerst de startsituatie."));
        if (nummer != spel.Resultaten.Count + 1)
            return (null, Melding(409, "Alleen de eerstvolgende, nog niet ingediende ronde kan worden gespeeld."));
        var ronde = sessie.Rondes.SingleOrDefault(r => r.Nummer == nummer);
        if (ronde is null) return (null, Results.NotFound());
        if (ronde.IsAfgesloten || ronde.GeplandeStartMoment > DateTime.UtcNow)
            return (null, Melding(409, "Deze ronde is nog niet open of is al gesloten."));
        if (!keuzes.IsGeldig) return (null, Melding(400, "Een of meer keuzes vallen buiten de toegestane waarden."));

        // De server gebruikt de opgeslagen vorige ronde voor kas, tevredenheid en strategiecontroles.
        var vorige = spel.Resultaten.MaxBy(r => r.Nummer);
        var stand = vorige?.NaarStand() ?? RestaurantStand.Begin;
        var prognose = RestaurantSpel.MaakPrognose(RestaurantSpel.Profiel(spel.Restauranttype), stand,
            spel.Strategie, keuzes, ronde.Eventfactor, vorige?.NaarScoreInvoer().Winst);
        return (new VoorbereideRonde(stand, prognose), null);
    }

    private static async Task<TeamContext?> HaalTeamContextOp(int teamId, ClaimsPrincipal gebruiker,
        GameFlowDb db, CancellationToken ct)
    {
        var gebruikerId = gebruiker.FindFirstValue(ClaimTypes.NameIdentifier);
        if (gebruikerId is null) return null;
        var team = await db.teams.AsNoTracking().SingleOrDefaultAsync(
            team => team.Id == teamId && team.Leden.Any(lid => lid.UserID == gebruikerId), ct);
        if (team is null) return null;
        var sessie = await db.gameSessies.AsNoTracking().Include(s => s.Rondes)
            .SingleAsync(s => s.GameSessieId == team.GameSessieId, ct);
        var spel = await db.TeamSpellen.AsNoTracking().Include(s => s.Resultaten)
            .SingleOrDefaultAsync(s => s.TeamId == team.Id, ct);
        return new TeamContext(team, sessie, spel);
    }

    private static async Task<IReadOnlyList<RanglijstRegel>> HaalRanglijstOp(
        int sessieId, bool eindranglijst, GameFlowDb db, CancellationToken ct)
    {
        var teams = await db.teams.AsNoTracking().Where(team => team.GameSessieId == sessieId)
            .Select(team => new { team.Id, team.Teamnaam }).ToDictionaryAsync(team => team.Id, team => team.Teamnaam, ct);
        var spelen = await db.TeamSpellen.AsNoTracking().Include(spel => spel.Resultaten)
            .Where(spel => db.teams.Any(team => team.Id == spel.TeamId && team.GameSessieId == sessieId))
            .ToListAsync(ct);
        var regels = new List<RanglijstRegel>();
        foreach (var spel in spelen.Where(spel => spel.Resultaten.Count > 0 &&
            (!eindranglijst || spel.Resultaten.Count == ScoreNormen.AantalRondes)))
        {
            var basis = RestaurantSpel.Profiel(spel.Restauranttype).ScoreBasis;
            var resultaten = spel.Resultaten.OrderBy(resultaat => resultaat.Nummer).ToArray();
            var invoer = resultaten.Select(resultaat => resultaat.NaarScoreInvoer()).ToArray();
            decimal score = eindranglijst
                ? ScoreBerekening.BerekenEindscore(basis, spel.Hoofddoel, invoer).Totaal
                : invoer.Select((ronde, index) => ScoreBerekening.BerekenRondescore(
                    basis, ronde, index == 0 ? null : invoer[index - 1].Omzet).Totaal).Average();
            regels.Add(new RanglijstRegel(0, teams[spel.TeamId], resultaten.Length, score, invoer.Sum(ronde => ronde.Winst)));
        }

        // Alleen bij de eindranglijst beslist de totale winst over gelijke scores.
        var gesorteerd = regels.OrderByDescending(regel => regel.Score)
            .ThenByDescending(regel => eindranglijst ? regel.TotaleWinst : 0m)
            .ThenBy(regel => regel.Teamnaam, StringComparer.Ordinal).ToArray();
        for (int i = 0; i < gesorteerd.Length; i++)
        {
            var regel = gesorteerd[i];
            bool gedeeld = i > 0 && gesorteerd[i - 1].Score == regel.Score &&
                (!eindranglijst || gesorteerd[i - 1].TotaleWinst == regel.TotaleWinst);
            gesorteerd[i] = regel with { Plaats = gedeeld ? gesorteerd[i - 1].Plaats : i + 1 };
        }
        return gesorteerd;
    }

    private static RondeOverzicht[] MaakHistorie(RestaurantProfiel restaurant, IReadOnlyList<TeamRondeResultaat> resultaten)
    {
        TeamRondeResultaat? vorige = null;
        decimal? vorigeGroei = null;
        var historie = new List<RondeOverzicht>();
        foreach (var resultaat in resultaten)
        {
            var invoer = resultaat.NaarScoreInvoer();
            var score = ScoreBerekening.BerekenRondescore(restaurant.ScoreBasis, invoer, vorige?.Omzet);
            decimal? omzetgroei = vorige is { Omzet: > 0m } ? (invoer.Omzet - vorige.Omzet) / vorige.Omzet : null;
            historie.Add(new RondeOverzicht(resultaat.Nummer, invoer, score, resultaat.Kas,
                omzetgroei, resultaat.Vraag, resultaat.Capaciteit, resultaat.Verkoop,
                RondeToelichting.Maak(restaurant, resultaat, vorige, omzetgroei, vorigeGroei)));
            vorige = resultaat;
            vorigeGroei = omzetgroei;
        }
        return historie.ToArray();
    }

    private static IResult Melding(int status, string message) => Results.Json(new { message }, statusCode: status);

    private sealed record TeamContext(Team Team, GameSessie Sessie, TeamSpel? Spel);
    private sealed record VoorbereideRonde(RestaurantStand Stand, SpelPrognose Prognose);
    private sealed record DoelOptie(ScoreHoofddoel Doel, string Naam);
    private sealed record RanglijstRegel(int Plaats, string Teamnaam, int Rondes, decimal Score, decimal TotaleWinst);
    private sealed record RondeOverzicht(int Nummer, RondeScoreInvoer Resultaat, RondescoreResultaat Score,
        decimal Kas, decimal? Omzetgroei, int Vraag, int Capaciteit, int Verkoop, RondeUitleg Toelichting);
}

public sealed record SpelStartKeuze(SpelRestauranttype? Restauranttype, ScoreHoofddoel? Hoofddoel, SpelStrategie? Strategie);
