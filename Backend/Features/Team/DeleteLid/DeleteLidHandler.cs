public static class DeleteLidHandler
{
    public static async Task<IResult> Handle(int teamid, int lidid, ITeamStore store)
    {
        var gelukt = await store.DeleteLid(teamid, lidid);

        if (!gelukt)
        {
            return Results.NotFound();
        }

        return Results.NoContent();
    }
}