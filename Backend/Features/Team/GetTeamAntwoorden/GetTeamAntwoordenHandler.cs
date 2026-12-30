using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

public static class GetTeamAntwoordenHandler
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

        if (rondeNummer < 1)
        {
            return Results.BadRequest("Ongeldig rondenummer.");
        }

        var antwoorden =
            await (from antwoord in db.teamAntwoorden
                   join vraag in db.vragen
                       on antwoord.VraagId equals vraag.Id
                   where antwoord.TeamId == teamId &&
                         vraag.RondeNummer == rondeNummer
                   select new
                   {
                       vraagId = antwoord.VraagId,
                       waarde = antwoord.Waarde
                   })
                .ToListAsync();

        return Results.Ok(antwoorden);
    }
}