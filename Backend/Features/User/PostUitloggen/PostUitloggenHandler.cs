public static class PostUitloggenHandler
{
    public static async Task<IResult> Handle(IUserStore store)
    {
        await store.LoguitAsync();
        return Results.Ok("Je bent uitgelogd");
    }
}