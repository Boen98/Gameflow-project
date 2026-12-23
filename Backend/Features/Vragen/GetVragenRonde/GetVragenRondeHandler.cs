public static class GetVragenRondeHandler
{
    public static async Task<IResult> Handle(
        int rondeNummer,
        IVraagStore store)
    {
        if (rondeNummer < 1 || rondeNummer > 4)
        {
            return Results.BadRequest(
                "Het rondenummer moet tussen 1 en 4 liggen.");
        }

        var vragen = await store.GetVragenVanRondeAsync(rondeNummer);

        return Results.Ok(vragen);
    }
}