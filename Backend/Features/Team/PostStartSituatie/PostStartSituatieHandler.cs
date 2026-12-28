using System.Security.Claims;
using Microsoft.AspNetCore.Identity;

public static class PostStartsituatieHandler
{
    public static async Task<IResult> Handle(int teamId, PostStartsituatieDTO request, ClaimsPrincipal user, UserManager<User> userManager, ITeamStore teamStore, IGameSessieStore gameSessieStore, IRestauranttypeStore restauranttypeStore)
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

        await teamStore.VulStartsituatieAan(teamId);

        // Is de sessie gestart?
        var gamesessie = await gameSessieStore.GetGameSessie(team.GameSessieId);

        if (gamesessie.GameStatus != "gestart")
        {
            return Results.BadRequest("De gamesessie is nog niet gestart.");
        }

        // Al ingevuld? Dan niets veranderen
        if (team.RestauranttypeId is not null)
        {
            return Results.Conflict("De startsituatie is al ingevuld.");
        }

        // Bestaat het gekozen restauranttype?
        var types = await restauranttypeStore.GetRestauranttypes();

        if (!types.Any(t => t.Id == request.RestauranttypeId))
        {
            return Results.BadRequest("Dit restauranttype bestaat niet.");
        }

        // Opslaan lukt alleen als er nog geen type is, ook als twee verzoeken tegelijk binnenkomen
        var opgeslagen = await teamStore.ZetRestauranttype(teamId, request.RestauranttypeId);

        if (!opgeslagen)
        {
            return Results.Conflict("De startsituatie is al ingevuld.");
        }

        return Results.Ok();
    }
}