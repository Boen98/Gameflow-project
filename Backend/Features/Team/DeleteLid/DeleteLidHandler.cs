using System.Security.Cryptography.X509Certificates;

public static class DeleteLidHandler
{
    public static async Task<IResult> Handle(int teamid, int lidid, ITeamStore store)
    {
        var resultaat = await store.DeleteLid(teamid, lidid);

        return resultaat switch
        {
            VerwijderLidResultaat.NietGevonden => Results.NotFound(),
            VerwijderLidResultaat.LaatsteLid => Results.Conflict("Het laatste lid van een team kan niet worden verwijderd."),
             _ => Results.NoContent()
        };
    }
}