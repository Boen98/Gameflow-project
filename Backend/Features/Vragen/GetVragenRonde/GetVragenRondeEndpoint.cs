public static class GetVragenRondeEndpoint
{
    public static RouteHandlerBuilder MapGetVragenRondeEndpoint(
        this IEndpointRouteBuilder app)
    {
        return app.MapGet(
            "/vragen/ronde/{rondeNummer}",
            GetVragenRondeHandler.Handle)
            .RequireAuthorization("canManageGameSessions");
    }
}