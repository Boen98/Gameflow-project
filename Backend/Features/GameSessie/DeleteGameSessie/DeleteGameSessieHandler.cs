public static class DeleteGameSessieHandler
{
    public static async Task<IResult> Handle(
        int id,
        IGameSessieStore store)
    {
        var verwijderd = await store.DeleteGameSessie(id);

        if (verwijderd)
        {
            return Results.NoContent();
        }

        // De gamesessie is mogelijk al verwijderd of inmiddels gestart.
        var gameSessie = await store.GetGameSessie(id);

        if (gameSessie is null)
        {
            return Results.NotFound(new
            {
                message = "Gamesessie niet gevonden."
            });
        }

        return Results.Conflict(new
        {
            message = "Een gestarte gamesessie kan niet worden geannuleerd."
        });
    }
}