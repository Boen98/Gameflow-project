public static class VragenEndpoints
{
    public static void MapVragenEndpoints(
        this IEndpointRouteBuilder app)
    {
        app.MapGetVragenRondeEndpoint();
    }
}