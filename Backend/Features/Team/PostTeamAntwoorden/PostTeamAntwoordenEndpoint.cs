public static class PostTeamAntwoordenEndpoint
{
    public static RouteHandlerBuilder MapPostTeamAntwoordenEndpoint(
        this RouteGroupBuilder group)
    {
        return group.MapPost(
                "/{teamId:int}/ronde/{rondeNummer:int}/antwoorden",
                PostTeamAntwoordenHandler.Handle)
            .RequireAuthorization("IsPlayer");
    }
}