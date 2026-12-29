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

        // Haal het gekozen restauranttype op.
        var restauranttype = await db.Restauranttypes
            .FirstOrDefaultAsync(r => r.Id == team.RestauranttypeId);

        if (restauranttype is null)
        {
            return Results.BadRequest("Restauranttype niet gevonden.");
        }

        // Bereken de toegestane menuprijzen.
        var menuprijzen = Simulatie.BerekenMenuprijzen(restauranttype.Prijs);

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

        // Bepaal de eerste ronde die niet afgerond en niet afgesloten is.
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
                "Je kunt deze ronde niet meer aanpassen of deze ronde is nog niet beschikbaar."
            );
        }

        // Start een database-transactie.
        await using var transactie =
            await db.Database.BeginTransactionAsync();

        // Verkrijg de lock voor dit team en deze ronde.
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

        // Controleer of een teamgenoot de ronde ondertussen heeft ingediend.
        var isAlAfgerond = await db.teamRondeVoortgangen
            .AnyAsync(v =>
                v.TeamId == teamId &&
                v.RondeId == huidigeRonde.Id &&
                v.IsAfgerond
            );

        if (isAlAfgerond)
        {
            return Results.Conflict(
                "Deze ronde is al ingediend en kan niet meer worden gewijzigd."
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

        // Controleer alleen antwoorden die daadwerkelijk zijn ingevuld.
        foreach (var antwoord in request.Antwoorden)
        {
            if (!antwoord.Waarde.HasValue)
            {
                continue;
            }

            var vraag = vragen.First(v => v.Id == antwoord.VraagId);

            // Controleer of de gekozen menuprijs een toegestane prijs is.
            if (vraag.Beslissing == Beslissing.Menuprijs)
            {
                if (antwoord.Waarde.Value != menuprijzen.Laag &&
                    antwoord.Waarde.Value != menuprijzen.Normaal &&
                    antwoord.Waarde.Value != menuprijzen.Hoog)
                {
                    return Results.BadRequest(
                        "Kies een van de drie toegestane menuprijzen voor jouw restauranttype."
                    );
                }

                continue;
            }

            // Personeelsaantallen moeten hele getallen zijn.
            if (vraag.Beslissing == Beslissing.Personeel &&
                decimal.Truncate(antwoord.Waarde.Value) != antwoord.Waarde.Value)
            {
                return Results.BadRequest(
                    "Het aantal medewerkers moet een heel getal zijn."
                );
            }

            // Controleer de normale minimum- en maximumwaarden.
            if (antwoord.Waarde.Value < vraag.Min ||
                antwoord.Waarde.Value > vraag.Max)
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

        // Werk antwoorden bij, voeg ze toe of verwijder ze wanneer ze leeg zijn.
        foreach (var antwoord in request.Antwoorden)
        {
            var bestaandAntwoord = bestaandeAntwoorden
                .FirstOrDefault(a => a.VraagId == antwoord.VraagId);

            // Een lege waarde betekent dat de vraag onbeantwoord is.
            if (!antwoord.Waarde.HasValue)
            {
                if (bestaandAntwoord is not null)
                {
                    db.teamAntwoorden.Remove(bestaandAntwoord);
                }

                continue;
            }

            if (bestaandAntwoord is not null)
            {
                bestaandAntwoord.Waarde = antwoord.Waarde.Value;
            }
            else
            {
                db.teamAntwoorden.Add(new TeamAntwoord
                {
                    TeamId = teamId,
                    VraagId = antwoord.VraagId,
                    Waarde = antwoord.Waarde.Value
                });
            }
        }

        await db.SaveChangesAsync();

        // Sla de wijzigingen definitief op en geef de lock vrij.
        await transactie.CommitAsync();

        return Results.Ok(new
        {
            bericht = "Antwoorden succesvol opgeslagen."
        });
    }
}