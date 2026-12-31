public static class GetVragenRondeEndpoint
{
    public static RouteHandlerBuilder MapGetVragenRondeEndpoint(
        this IEndpointRouteBuilder app)
    {
        return app.MapGet(
            "/vragen",
            GetVragenRondeHandler.Handle)
            .RequireAuthorization("canManageGameSessions");
    }
}