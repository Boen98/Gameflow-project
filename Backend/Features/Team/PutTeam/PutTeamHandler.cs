using System.Security.Claims;

public static class PutTeamHandler
{
    private const int MaxWijzigingen = 2;

    public static async Task<IResult> Handle(int id, PutTeamRequest request, ClaimsPrincipal user, ITeamStore store, IGameSessieStore gameSessieStore)
    {
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

        var team = await store.GetTeam(id);

        if (team is null)
        {
            return Results.NotFound();
        }

        if (!team.Leden.Any(lid => lid.UserID == userId))
        {
            return Results.Forbid();
        }

        var gameSessie = await gameSessieStore.GetGameSessie(team.GameSessieId);
        var gestart = string.Equals(gameSessie?.GameStatus, "gestart", StringComparison.OrdinalIgnoreCase);

        if (gestart && request.Naam.Trim() != team.Teamnaam)
        {
            return Results.Conflict("De teamnaam kan niet meer worden aangepast nadat het spel is gestart.");
        }

        if (team.AantalInrichtingWijzigingen >= MaxWijzigingen)
        {
            return Results.Conflict("Je kunt de inrichting maximaal 2 keer opslaan.");
        }

        if (string.IsNullOrWhiteSpace(request.Naam))
        {
            return Results.BadRequest("De teamnaam mag niet leeg zijn.");
        }

        if (request.Leden.Any(lid => string.IsNullOrWhiteSpace(lid.Naam)))
        {
            return Results.BadRequest("Namen mogen niet leeg zijn.");
        }

        var teamLidIds = team.Leden.Select(lid => lid.Id).ToHashSet();

        // kijkt of elk id echt bij het team hoort, beschermt tegen handmatige requests
        if (request.Leden.Any(lid => !teamLidIds.Contains(lid.Id)))
        {
            return Results.BadRequest("Een of meer leden horen niet bij dit team.");
        }

        await store.SlaTeamOp(id, request.Naam.Trim(), request.Leden);

        return Results.NoContent();
    }
}