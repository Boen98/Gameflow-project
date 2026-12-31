public static class LidToevoegenHandler
{
    public static async Task<IResult> Handle(int teamid, ITeamStore store)
    {
        var lid = await store.AddLid(teamid);

        if (lid is null)
        {
            return Results.NotFound();
        }

        return Results.Ok(new { id = lid.Id, naam = lid.Naam });
    }
}