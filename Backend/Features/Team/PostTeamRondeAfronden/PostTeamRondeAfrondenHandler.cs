using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

public static class PostTeamRondeAfrondenHandler
{
    public static async Task<IResult> Handle(
        int teamId,
        int rondeNummer,
        ClaimsPrincipal user,
        UserManager<User> userManager,
        ITeamStore teamStore,
        GameFlowDb db)
    {
        var gebruiker = await userManager.GetUserAsync(user);

        if (gebruiker is null)
        {
            return Results.Unauthorized();
        }

        var team = await teamStore.GetTeam(teamId);

        if (team is null)
        {
            return Results.NotFound("Team niet gevonden.");
        }

        if (!team.Leden.Any(lid => lid.UserID == gebruiker.Id))
        {
            return Results.Forbid();
        }

        var gameSessie = await db.gameSessies
            .FirstOrDefaultAsync(g => g.GameSessieId == team.GameSessieId);

        if (gameSessie is null)
        {
            return Results.NotFound("Gamesessie niet gevonden.");
        }

        if (gameSessie.GameStatus != "gestart")
        {
            return Results.BadRequest("De gamesessie is nog niet gestart.");
        }

        // Haal alle rondes van deze gamesessie op.
        var rondes = await db.rondes
            .Where(r => r.GameSessieId == team.GameSessieId)
            .OrderBy(r => r.Nummer)
            .ToListAsync();

        // Zoek de eerste ronde die dit team nog niet heeft afgerond.
        var afgerondeRondeIds = await db.teamRondeVoortgangen
            .Where(v => v.TeamId == teamId && v.IsAfgerond)
            .Select(v => v.RondeId)
            .ToListAsync();

        var huidigeRonde = rondes.FirstOrDefault(
            r => !afgerondeRondeIds.Contains(r.Id)
        );

        if (huidigeRonde is null)
        {
            return Results.BadRequest("Alle rondes zijn al afgerond.");
        }

        if (huidigeRonde.Nummer != rondeNummer)
        {
            return Results.BadRequest(
                "Je kunt deze ronde nog niet afronden."
            );
        }

        // Controleer of de geplande startdatum bereikt is.
        var startdatum = DateTime.SpecifyKind(
            huidigeRonde.GeplandeStartMoment,
            DateTimeKind.Utc
        );

        if (DateTime.UtcNow < startdatum)
        {
            return Results.BadRequest("Deze ronde is nog niet gestart.");
        }

        // Controleer of alle vragen een opgeslagen antwoord hebben.
        var vraagIds = await db.vragen
            .Where(v => v.RondeNummer == rondeNummer)
            .Select(v => v.Id)
            .ToListAsync();

        if (vraagIds.Count == 0)
        {
            return Results.BadRequest("Deze ronde heeft geen vragen.");
        }

        var opgeslagenVraagIds = await db.teamAntwoorden
            .Where(a => a.TeamId == teamId &&
                        vraagIds.Contains(a.VraagId))
            .Select(a => a.VraagId)
            .Distinct()
            .ToListAsync();

        if (opgeslagenVraagIds.Count != vraagIds.Count)
        {
            return Results.BadRequest(
                "Sla eerst alle antwoorden van deze ronde op."
            );
        }

        // Maak de voortgang aan of werk deze bij.
        var voortgang = await db.teamRondeVoortgangen
            .FirstOrDefaultAsync(v =>
                v.TeamId == teamId &&
                v.RondeId == huidigeRonde.Id
            );

        if (voortgang is null)
        {
            voortgang = new TeamRondeVoortgang
            {
                TeamId = teamId,
                RondeId = huidigeRonde.Id
            };

            db.teamRondeVoortgangen.Add(voortgang);
        }

        voortgang.IsAfgerond = true;
        voortgang.AfgerondOp = DateTime.UtcNow;

        await db.SaveChangesAsync();

        return Results.Ok(new
        {
            bericht = "Ronde succesvol afgerond.",
            rondeNummer = rondeNummer,
            isAfgerond = true
        });
    }
}