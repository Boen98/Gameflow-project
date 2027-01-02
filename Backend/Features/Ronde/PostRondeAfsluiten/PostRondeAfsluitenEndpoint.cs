public static class PostRondeAfsluitenEndpoint
{
    public static RouteHandlerBuilder MapPostRondeAfsluitenEndpoint(this IEndpointRouteBuilder app)
    {
        return app.MapPost("/rondes/{id:int}/afsluiten", PostRondeAfsluitenHandler.Handle)
            .RequireAuthorization(policy => policy.RequireRole("Admin"))
            .WithTags("Rondes")
            .WithSummary("Sluit een ronde af en berekent de resultaten van alle teams.")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden)
            .Produces<string>(StatusCodes.Status404NotFound)
            .Produces<string>(StatusCodes.Status409Conflict);
    }
}
