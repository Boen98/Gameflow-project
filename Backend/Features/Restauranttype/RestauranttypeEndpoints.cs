public static class RestauranttypeEndpoints
{
    public static RouteGroupBuilder MapRestauranttypeEndpoints(this IEndpointRouteBuilder app)
    {
        var restauranttypes = app.MapGroup("/restauranttypes");

        restauranttypes.MapGetRestauranttypesEndpoint();

        return restauranttypes;
    }
}
