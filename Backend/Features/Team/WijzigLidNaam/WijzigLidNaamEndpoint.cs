public static class WijzigLidnaamEndpoint
{
    public static RouteHandlerBuilder MapWijzigLidnaamEndpoint(this RouteGroupBuilder group)
    {
        return group.MapPut("/{teamId:int}/leden/{lidId:int}", WijzigLidnaamHandler.Handle).RequireAuthorization("canManageGameSessions");
    }
}