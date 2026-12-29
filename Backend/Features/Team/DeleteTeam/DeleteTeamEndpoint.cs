public static class DeleteTeamEndpoint
{
    public static RouteHandlerBuilder MapDeleteTeamEndpoint(this RouteGroupBuilder group)
    {
        return group.MapDelete("/{teamid}", DeleteTeamHandler.Handle).RequireAuthorization("canManageGameSessions");
    }
}