public static class DeleteLidEndpoint
{
    public static RouteHandlerBuilder MapDeleteLidEndpoint(this RouteGroupBuilder group)
    {
        return group.MapDelete("/{teamid}/leden/{lidid}", DeleteLidHandler.Handle).RequireAuthorization("canManageGameSessions");
    }
}