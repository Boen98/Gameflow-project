public static class PutTeamEndpoint
{
    public static RouteHandlerBuilder MapPutTeamEndpoint(this RouteGroupBuilder group)
    {
        return group.MapPut("/{id:int}/inrichten", PutTeamHandler.Handle).RequireAuthorization("IsPlayer");
    }
}