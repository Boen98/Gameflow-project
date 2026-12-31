public static class PostTeamToevoegenEndpoint
{
    public static RouteHandlerBuilder MapPostTeamToevoegenEndpoint(this RouteGroupBuilder group)
    {
        return group.MapPost("/", TeamToevoegenHandler.Handle).RequireAuthorization("canManageGameSessions");
    }
}