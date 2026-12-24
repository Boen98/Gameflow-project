public static class GetTeamHandler
{
    public static async Task<IResult> Handle(int id, ITeamStore store, IGameSessieStore gameSessieStore)
    {
        await store.VulStartsituatieAan(id);

        var team = await store.GetTeam(id);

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
            deadline);

        return Results.Ok(response);
    }
}