public static class WijzigTeamnaamEndpoint
{
    public static RouteHandlerBuilder MapWijzigTeamnaamEndpoint (this RouteGroupBuilder group)
    {
        return group.MapPut("/{teamId:int}", WijzigTeamnaamHandler.Handle).RequireAuthorization("canManageGameSessions");
    }
}