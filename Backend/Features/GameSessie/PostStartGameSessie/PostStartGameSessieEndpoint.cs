public static class PostStartGameSessieEndpoint
{
    public static RouteHandlerBuilder MapPostStartGameSessieEndpoint (this RouteGroupBuilder group)
    {
        return group.MapPost("/{id:int}/start",PostStartGameSessieHandler.Handle).RequireAuthorization("canManageGameSessions");
    }
}