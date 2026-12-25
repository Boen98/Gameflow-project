public static class GetTeamHandler
{
    public static async Task<IResult> Handle(
        int id,
        ITeamStore store,
        IGameSessieStore gameSessieStore)
    {
        var team = await store.GetTeam(id);

        if (team is null)
        {
            return Results.NotFound();
        }

        var gameSessie = await gameSessieStore.GetGameSessie(team.GameSessieId);

        return Results.Ok(new
        {
            team.Id,
            team.Teamcode,
            team.Teamnaam,
            team.Afbeelding,
            team.Alt,
            team.Leden,
            team.GameSessieId,
            team.RestauranttypeId,
            gameStatus = gameSessie?.GameStatus
        });
    }
}