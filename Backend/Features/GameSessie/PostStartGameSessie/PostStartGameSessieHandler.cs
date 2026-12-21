public static class PostStartGameSessieHandler
{
    public static async Task<IResult> Handle (int id,IGameSessieStore store)
    {
        var gamesessie = await store.GetGameSessie(id);

        if (gamesessie == null)
        {
            return Results.NotFound();
        }

        if (gamesessie.GameStatus == "gestart")
        {
            return Results.Conflict("Game sessie is al gestart");
        }

        await store.StartGameSessie(gamesessie);
        return Results.Ok();
    }
}
