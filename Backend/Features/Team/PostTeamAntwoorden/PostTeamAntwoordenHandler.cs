using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

public static class PostTeamAntwoordenHandler
{
    public static async Task<IResult> Handle(
        int teamId,
        int rondeNummer,
        TeamAntwoordenDTO request,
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
            .FirstOrDefaultAsync(g =>
                g.GameSessieId == team.GameSessieId);

        if (gameSessie is null)
        {
            return Results.NotFound("Gamesessie niet gevonden.");
        }

        if (gameSessie.GameStatus != "gestart")
        {
            return Results.BadRequest("De gamesessie is nog niet gestart.");
        }

        if (rondeNummer < 1 ||
            request.Antwoorden is null ||
            request.Antwoorden.Count == 0)
        {
            return Results.BadRequest("Geen geldige antwoorden ontvangen.");
        }

        // Haal de rondes van deze gamesessie op.
        var rondes = await db.rondes
            .Where(r => r.GameSessieId == team.GameSessieId)
            .OrderBy(r => r.Nummer)
            .ToListAsync();

        // Controleer welke rondes dit team heeft afgerond.
        var afgerondeRondeIds = await db.teamRondeVoortgangen
            .Where(v => v.TeamId == teamId && v.IsAfgerond)
            .Select(v => v.RondeId)
            .ToListAsync();

        // Bepaal de huidige ronde van dit team.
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
                "Je kunt deze ronde niet meer aanpassen of deze ronde is nog niet beschikbaar."
            );
        }

        var startdatum = DateTime.SpecifyKind(
            huidigeRonde.GeplandeStartMoment,
            DateTimeKind.Utc
        );

        if (DateTime.UtcNow < startdatum)
        {
            return Results.BadRequest("Deze ronde is nog niet gestart.");
        }

        // Controleer of er geen dubbele vragen in het verzoek staan.
        var vraagIds = request.Antwoorden
            .Select(a => a.VraagId)
            .ToList();

        if (vraagIds.Distinct().Count() != vraagIds.Count)
        {
            return Results.BadRequest(
                "Een vraag staat meerdere keren in de antwoorden."
            );
        }

        // Controleer of alle opgegeven vragen bij deze ronde horen.
        var vragen = await db.vragen
            .Where(v => vraagIds.Contains(v.Id) &&
                        v.RondeNummer == rondeNummer)
            .ToListAsync();

        if (vragen.Count != vraagIds.Count)
        {
            return Results.BadRequest(
                "Een of meer vragen horen niet bij deze ronde."
            );
        }

        // Controleer of de antwoorden binnen de toegestane waarden vallen.
        foreach (var antwoord in request.Antwoorden)
        {
            var vraag = vragen.First(v => v.Id == antwoord.VraagId);

            if (antwoord.Waarde < vraag.Min ||
                antwoord.Waarde > vraag.Max)
            {
                return Results.BadRequest(
                    $"Het antwoord op vraag {vraag.Id} valt buiten de toegestane waarden."
                );
            }
        }

        // Haal bestaande antwoorden van dit team op.
        var bestaandeAntwoorden = await db.teamAntwoorden
            .Where(a => a.TeamId == teamId &&
                        vraagIds.Contains(a.VraagId))
            .ToListAsync();

        // Werk bestaande antwoorden bij of maak nieuwe aan.
        foreach (var antwoord in request.Antwoorden)
        {
            var bestaandAntwoord = bestaandeAntwoorden
                .FirstOrDefault(a => a.VraagId == antwoord.VraagId);

            if (bestaandAntwoord is not null)
            {
                bestaandAntwoord.Waarde = antwoord.Waarde;
            }
            else
            {
                db.teamAntwoorden.Add(new TeamAntwoord
                {
                    TeamId = teamId,
                    VraagId = antwoord.VraagId,
                    Waarde = antwoord.Waarde
                });
            }
        }

        await db.SaveChangesAsync();

        return Results.Ok(new
        {
            bericht = "Antwoorden succesvol opgeslagen."
        });
    }
}