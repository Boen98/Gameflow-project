public static class PostStartsituatieEndpoint
{
    public static RouteHandlerBuilder MapPostStartsituatieEndpoint(this RouteGroupBuilder group)
    {
        return group.MapPost("/{teamId:int}/startsituatie", PostStartsituatieHandler.Handle)
            .RequireAuthorization("IsPlayer");
    }
}