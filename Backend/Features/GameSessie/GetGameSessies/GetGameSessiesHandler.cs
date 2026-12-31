public static class GetGameSessiesHandler
{
    public static async Task<IResult> Handle(IGameSessieStore store)
    {
        var gamesessies = await store.GetGameSessies();
        return Results.Ok(gamesessies);
    }
}