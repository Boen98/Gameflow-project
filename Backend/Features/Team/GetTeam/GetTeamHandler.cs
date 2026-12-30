using System.Security.Claims;

public static class GetTeamHandler
{
    public static async Task<IResult> Handle(int id, ClaimsPrincipal user, ITeamStore store, IGameSessieStore gameSessieStore)
    {
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

        var team = await store.GetTeam(id);

        if (team is null)
        {
            return Results.NotFound();
        }

        // Alleen leden van het team mogen het team zien
        if (!team.Leden.Any(lid => lid.UserID == userId))
        {
            return Results.Forbid();
        }

        // Pas na de lidmaatschapscheck automatisch invullen als de tijd om is
        await store.VulStartsituatieAan(id);

        // Opnieuw ophalen, zodat een automatisch gekozen type meteen in het antwoord zit
        team = await store.GetTeam(id);

        if (team is null)
        {
            return Results.NotFound();
        }

        var gameSessie = await gameSessieStore.GetGameSessie(team.GameSessieId);

        DateTime? deadline = null;

        if (gameSessie is not null)
        {
            deadline = gameSessie.StartsituatieDeadline();
        }

        var response = new GetTeamResponse(
            team.Id,
            team.Teamcode,
            team.Teamnaam,
            team.Afbeelding,
            team.Alt,
            team.Leden,
            team.GameSessieId,
            team.RestauranttypeId,
            deadline,
            gameSessie?.GameStatus ?? "",
            gameSessie?.AantalIngesteldeRondes ?? 0
        );
        return Results.Ok(response);
    }
}