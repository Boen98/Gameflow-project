using System.Security.Claims;
using Microsoft.AspNetCore.Identity;

public static class GetTeamRondeHandler
{
    public static async Task<IResult> Handle(int teamId, ClaimsPrincipal user, UserManager<User> userManager, ITeamStore teamStore, IGameSessieStore gameSessieStore, IVraagStore vraagStore)
    {
        var gebruiker = await userManager.GetUserAsync(user);

        if (gebruiker is null)
        {
            return Results.Unauthorized();
        }

        // Bestaat het team en is deze speler er lid van?
        var team = await teamStore.GetTeam(teamId);

        if (team is null || !team.Leden.Any(l => l.UserID == gebruiker.Id))
        {
            return Results.Forbid();
        }
        
        // Te laat en nog geen type? Dan nu automatisch een restauranttype kiezen
        await teamStore.VulStartsituatieAan(teamId);

        // Opnieuw ophalen, zodat een automatisch gekozen type meteen meetelt
        team = await teamStore.GetTeam(teamId);

        if (team is null)
        {
            return Results.NotFound();
        }

        var gamesessie = await gameSessieStore.GetGameSessie(team.GameSessieId);

        if (gamesessie.GameStatus != "gestart")
        {
            return Results.BadRequest("De gamesessie is nog niet gestart.");
        }

        if (team.RestauranttypeId is null)
        {
            return Results.BadRequest("Vul eerst je startsituatie in.");
        }

        // De huidige ronde is de laagste ronde die nog niet is afgesloten
        var rondes = await gameSessieStore.GetRondes(team.GameSessieId);
        var ronde = rondes.OrderBy(r => r.Nummer).FirstOrDefault(r => !r.IsAfgesloten);

        if (ronde is null)
        {
            return Results.Ok(new { status = "Klaar" });
        }

        // Datum als UTC
        var startdatum = DateTime.SpecifyKind(ronde.GeplandeStartMoment, DateTimeKind.Utc);

        if (DateTime.UtcNow < startdatum)
        {
            return Results.Ok(new { status = "NogNietGestart", rondeNummer = ronde.Nummer, startdatum });
        }

        var vragen = await vraagStore.GetVragenVanRondeAsync(ronde.Nummer);

        return Results.Ok(new
        {
            status = "Open",
            rondeNummer = ronde.Nummer,
            startdatum,
            vragen = vragen.OrderBy(v => v.Id).Select(v => new
            {
                v.Id,
                v.Tekst,
                categorie = v.Categorie.ToString(),
                v.Min,
                v.Max
            })
        });
    }
}