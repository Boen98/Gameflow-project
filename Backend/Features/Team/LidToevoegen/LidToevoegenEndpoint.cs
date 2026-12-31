public static class PostLidEndpoint
{
    public static RouteHandlerBuilder MapLidToevoegenEndpoint(this RouteGroupBuilder group)
    {
        return group.MapPost("/{teamid}/leden", LidToevoegenHandler.Handle).RequireAuthorization("canManageGameSessions");
    }
}