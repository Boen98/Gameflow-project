public static class GetRestauranttypesEndpoint
{
    public static RouteHandlerBuilder MapGetRestauranttypesEndpoint(this RouteGroupBuilder group)
    {
        return group.MapGet("", GetRestauranttypesHandler.Handle).RequireAuthorization();
    }
}
