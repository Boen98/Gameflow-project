public static class PostTeamRondeAfrondenEndpoint
{
    public static RouteHandlerBuilder MapPostTeamRondeAfrondenEndpoint(
        this RouteGroupBuilder group)
    {
        return group.MapPost(
                "/{teamId:int}/ronde/{rondeNummer:int}/afronden",
                PostTeamRondeAfrondenHandler.Handle)
            .RequireAuthorization("IsPlayer");
    }
}