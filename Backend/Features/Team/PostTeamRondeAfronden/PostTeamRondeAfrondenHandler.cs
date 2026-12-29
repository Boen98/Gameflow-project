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

        if (team.RestauranttypeId is null)
        {
            return Results.BadRequest("Vul eerst je startsituatie in.");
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

        // Zoek welke rondes dit team heeft afgerond.
        var afgerondeRondeIds = await db.teamRondeVoortgangen
            .Where(v => v.TeamId == teamId && v.IsAfgerond)
            .Select(v => v.RondeId)
            .ToListAsync();

        // Zoek de eerste ronde die niet afgerond en niet afgesloten is.
        var huidigeRonde = rondes.FirstOrDefault(
            r => !afgerondeRondeIds.Contains(r.Id) &&
                 !r.IsAfgesloten
        );

        if (huidigeRonde is null)
        {
            return Results.BadRequest("Er zijn geen openstaande rondes meer.");
        }

        if (huidigeRonde.Nummer != rondeNummer)
        {
            return Results.BadRequest(
                "Je kunt deze ronde nog niet afronden."
            );
        }

        // Start een database-transactie.
        await using var transactie =
            await db.Database.BeginTransactionAsync();

        // Verkrijg dezelfde lock als bij het opslaan van antwoorden.
        var lockVerkregen = await TeamRondeLock.VergrendelAsync(
            db,
            teamId,
            huidigeRonde.Id
        );

        if (!lockVerkregen)
        {
            return Results.Conflict(
                "Een andere actie voor deze ronde is bezig. Probeer het opnieuw."
            );
        }

        // Haal de actuele ronde opnieuw op na het verkrijgen van de lock.
        var rondeNaLock = await db.rondes
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == huidigeRonde.Id);

        if (rondeNaLock is null)
        {
            return Results.NotFound("Ronde niet gevonden.");
        }

        // Controleer of de Game Master de ronde heeft afgesloten.
        if (rondeNaLock.IsAfgesloten)
        {
            return Results.Conflict(
                "Deze ronde is afgesloten door de Game Master. Ga verder met de volgende ronde."
            );
        }

        // Controleer of een teamgenoot de ronde ondertussen al heeft ingediend.
        var isAlAfgerond = await db.teamRondeVoortgangen
            .AnyAsync(v =>
                v.TeamId == teamId &&
                v.RondeId == huidigeRonde.Id &&
                v.IsAfgerond
            );

        if (isAlAfgerond)
        {
            return Results.Conflict(
                "Deze ronde is al ingediend."
            );
        }

        // Controleer of de geplande startdatum bereikt is.
        var startdatum = DateTime.SpecifyKind(
            rondeNaLock.GeplandeStartMoment,
            DateTimeKind.Utc
        );

        if (DateTime.UtcNow < startdatum)
        {
            return Results.BadRequest("Deze ronde is nog niet gestart.");
        }

        // Een ronde mag ook met onbeantwoorde vragen worden afgerond.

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

        // Sla de voortgang definitief op en geef de lock vrij.
        await transactie.CommitAsync();

        return Results.Ok(new
        {
            bericht = "Ronde succesvol afgerond.",
            rondeNummer = rondeNummer,
            isAfgerond = true
        });
    }
}