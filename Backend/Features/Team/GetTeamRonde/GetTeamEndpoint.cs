public static class GetTeamRondeEndpoint
{
    public static RouteHandlerBuilder MapGetTeamRondeEndpoint(this RouteGroupBuilder group)
    {
        return group.MapGet("/{teamId:int}/ronde", GetTeamRondeHandler.Handle)
            .RequireAuthorization("IsPlayer");
    }
}