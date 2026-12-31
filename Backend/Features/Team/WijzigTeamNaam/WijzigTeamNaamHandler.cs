public static class WijzigTeamnaamHandler
{
    public static async Task<IResult> Handle(int teamId, WijzigNaamRequest request, ITeamStore store)
    {
        var gelukt = await store.WijzigTeamnaamAsync(teamId, request.Naam.Trim());

        if (!gelukt)
            return Results.NotFound();

        return Results.NoContent();
    }
}