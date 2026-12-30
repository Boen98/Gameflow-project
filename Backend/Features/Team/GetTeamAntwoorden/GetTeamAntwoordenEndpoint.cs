public static class GetTeamAntwoordenEndpoint
{
    public static RouteHandlerBuilder MapGetTeamAntwoordenEndpoint(
        this RouteGroupBuilder group)
    {
        return group.MapGet(
                "/{teamId:int}/ronde/{rondeNummer:int}/antwoorden",
                GetTeamAntwoordenHandler.Handle)
            .RequireAuthorization("IsPlayer");
    }
}