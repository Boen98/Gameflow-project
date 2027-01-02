using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

public static class GetTeamRondeHandler
{
    public static async Task<IResult> Handle(
        int teamId,
        ClaimsPrincipal user,
        UserManager<User> userManager,
        ITeamStore teamStore,
        IGameSessieStore gameSessieStore,
        IVraagStore vraagStore,
        GameFlowDb db)
    {
        var gebruiker = await userManager.GetUserAsync(user);

        if (gebruiker is null)
        {
            return Results.Unauthorized();
        }

        // Controleer of de speler bij het team hoort.
        var team = await teamStore.GetTeam(teamId);

        if (team is null || !team.Leden.Any(l => l.UserID == gebruiker.Id))
        {
            return Results.Forbid();
        }

        // Vul de startsituatie aan als dat nodig is.
        await teamStore.VulStartsituatieAan(teamId);

        // Haal het team opnieuw op.
        team = await teamStore.GetTeam(teamId);

        if (team is null)
        {
            return Results.NotFound("Team niet gevonden.");
        }

        var gamesessie = await gameSessieStore.GetGameSessie(team.GameSessieId);

        if (gamesessie is null)
        {
            return Results.NotFound("Gamesessie niet gevonden.");
        }

        if (gamesessie.GameStatus != "gestart")
        {
            return Results.BadRequest("De gamesessie is nog niet gestart.");
        }

        if (team.RestauranttypeId is null)
        {
            return Results.BadRequest("Vul eerst je startsituatie in.");
        }

        // Haal de basisprijs van het gekozen restauranttype op.
        var restauranttype = await db.Restauranttypes
            .FirstOrDefaultAsync(r => r.Id == team.RestauranttypeId);

        if (restauranttype is null)
        {
            return Results.BadRequest("Restauranttype niet gevonden.");
        }

        // Bereken de drie toegestane menuprijzen.
        var menuprijzen = Simulatie.BerekenMenuprijzen(restauranttype.Prijs);

        // Haal alle rondes van de gamesessie op.
        var rondes = await gameSessieStore.GetRondes(team.GameSessieId);

        // Hiermee kan de pagina linken naar het resultaat van de laatst afgesloten ronde.
        var laatstAfgeslotenRondeId = rondes
        .Where(r => r.IsAfgesloten)
        .MaxBy(r => r.Nummer)?.Id;
    
        // Haal op welke rondes dit team heeft afgerond.
        var afgerondeRondeIds = await db.teamRondeVoortgangen
            .Where(v => v.TeamId == teamId && v.IsAfgerond)
            .Select(v => v.RondeId)
            .ToListAsync();

        // Zoek de eerste ronde die niet afgerond en niet afgesloten is.
        var ronde = rondes
            .OrderBy(r => r.Nummer)
            .FirstOrDefault(r =>
                !afgerondeRondeIds.Contains(r.Id) &&
                !r.IsAfgesloten
            );

        // Als er geen beschikbare rondes meer zijn, is het team klaar.
        if (ronde is null)
        {
            return Results.Ok(new { status = "Klaar", laatstAfgeslotenRondeId });
        }

        // Controleer of de geplande startdatum bereikt is.
        var startdatum = DateTime.SpecifyKind(
            ronde.GeplandeStartMoment,
            DateTimeKind.Utc
        );

        if (DateTime.UtcNow < startdatum)
        {
            return Results.Ok(new
            {
                status = "NogNietGestart",
                rondeNummer = ronde.Nummer,
                startdatum,
                laatstAfgeslotenRondeId
            });
        }

        // Haal de vragen van de huidige ronde op.
        var vragen = await vraagStore.GetVragenVanRondeAsync(ronde.Nummer);

        return Results.Ok(new
        {
            status = "Open",
            rondeNummer = ronde.Nummer,
            startdatum,
            laatstAfgeslotenRondeId,
            vragen = vragen.OrderBy(v => v.Id).Select(v => new
            {
                v.Id,
                v.Tekst,
                categorie = v.Categorie.ToString(),
                beslissing = v.Beslissing.ToString(),
                v.Min,
                v.Max,
                menuprijsOpties = v.Beslissing == Beslissing.Menuprijs
                    ? new[] { menuprijzen.Laag, menuprijzen.Normaal, menuprijzen.Hoog }
                    : Array.Empty<decimal>()
            })
        });
    }
}