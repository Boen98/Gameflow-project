public static class PostUitloggenEndpoint
{
    public static RouteHandlerBuilder MapPostUitloggenEndpoint(this RouteGroupBuilder group)
    {
        return group.MapPost("/logout", PostUitloggenHandler.Handle).RequireAuthorization();
    }
}