public static class WijzigLidnaamHandler
{
    public static async Task<IResult> Handle(int teamId, int lidId, WijzigNaamRequest request, ITeamStore store)
    {
        var gelukt = await store.WijzigLidnaamAsync(teamId, lidId, request.Naam.Trim());

        if (!gelukt)
            return Results.NotFound();

        return Results.NoContent();
    }
}