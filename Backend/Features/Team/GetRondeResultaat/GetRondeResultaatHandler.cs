using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

public static class GetRondeResultaatHandler
{
    public static async Task<IResult> Handle(
        int teamId,
        int rondeId,
        ClaimsPrincipal user,
        ITeamStore teamStore,
        GameFlowDb db)
    {
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

        var team = await teamStore.GetTeam(teamId);

        if (team is null)
        {
            return Results.NotFound("Team niet gevonden.");
        }

        // Alleen leden van het team mogen het resultaat zien.
        if (userId is null || !team.Leden.Any(lid => lid.UserID == userId))
        {
            return Results.Forbid();
        }

        // De ronde moet bij de gamesessie van dit team horen.
        var ronde = await db.rondes.AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == rondeId && r.GameSessieId == team.GameSessieId);

        if (ronde is null)
        {
            return Results.NotFound("Ronde niet gevonden.");
        }

        if (!ronde.IsAfgesloten)
        {
            return Results.Conflict("Deze ronde is nog niet afgesloten. Het resultaat is pas daarna zichtbaar.");
        }

        // Haal alle resultaten van dit team op, van ronde 1 tot en met deze ronde.
        var resultaten = await db.ronderesultaten.AsNoTracking()
            .Where(resultaat => resultaat.RondeVoortgang.TeamId == teamId)
            .Join(db.rondes.Where(r => r.GameSessieId == team.GameSessieId && r.Nummer <= ronde.Nummer),
                resultaat => resultaat.RondeVoortgang.RondeId,
                r => r.Id,
                (resultaat, r) => new { r.Nummer, Resultaat = resultaat })
            .ToListAsync();

        var huidig = resultaten.FirstOrDefault(r => r.Nummer == ronde.Nummer)?.Resultaat;

        if (huidig is null)
        {
            return Results.NotFound("Er is geen resultaat voor dit team in deze ronde.");
        }

        RondeStats? vorig = null;

        if (ronde.Nummer == 1)
        {
            // Gebruik het type waarmee is gerekend. Dat kan geloot zijn als het team zelf niets koos.
            var restauranttypeId = huidig.RestauranttypeId ?? team.RestauranttypeId;
            var restauranttype = await db.Restauranttypes.AsNoTracking()
                .FirstOrDefaultAsync(type => type.Id == restauranttypeId);

            if (restauranttype is not null)
            {
                vorig = new RondeStats(
                    restauranttype.Startbudget,
                    restauranttype.StartTevredenheid,
                    restauranttype.StartDuurzaamheid,
                    null,
                    null,
                    null,
                    null
                );
            }
        }
        else
        {
            var vorigResultaat = resultaten.FirstOrDefault(r => r.Nummer == ronde.Nummer - 1)?.Resultaat;

            if (vorigResultaat is not null)
            {
                vorig = MaakStats(vorigResultaat);
            }
        }

        var response = new GetRondeResultaatResponse(
            ronde.Nummer,
            MaakStats(huidig),
            vorig,
            huidig.Score,
            resultaten.Sum(r => r.Resultaat.Score)
        );

        return Results.Ok(response);
    }

    private static RondeStats MaakStats(Ronderesultaat resultaat)
    {
        return new RondeStats(
            resultaat.Cash,
            resultaat.Klanttevredenheid,
            resultaat.Duurzaamheid,
            resultaat.Omzet,
            resultaat.Kosten,
            resultaat.Winst,
            resultaat.AantalKlanten
        );
    }
}