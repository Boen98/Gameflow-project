public static class TeamToevoegenHandler{
    public static async Task<IResult> Handle(int id, ITeamStore store){

    var team = await store.AddTeam(id);

    if (team is null)
        return Results.NotFound();

    return Results.Created($"/teams/{team.Id}", team);
    }
}