public static class GetRondeResultaatEndpoint
{
    public static RouteHandlerBuilder MapGetRondeResultaatEndpoint(this RouteGroupBuilder group)
    {
        return group.MapGet("/{teamId:int}/rondes/{rondeId:int}/resultaat", GetRondeResultaatHandler.Handle)
            .RequireAuthorization("IsPlayer");
    }
}