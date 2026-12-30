using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

public static class LeaveTeamHandler
{
    public static async Task<IResult> Handle(
        int teamId,
        ClaimsPrincipal user,
        UserManager<User> userManager,
        ITeamStore teamStore)
    {
        var gebruiker = await userManager.GetUserAsync(user);

        if (gebruiker is null)
        {
            return Results.Unauthorized();
        }

        var gelukt = await teamStore.LeaveTeam(
            teamId,
            gebruiker.Id
        );

        if (!gelukt)
        {
            return Results.NotFound(
                "Je bent geen lid van dit team."
            );
        }

        return Results.Ok(
            "Je hebt de gamesessie verlaten."
        );
    }
}