public static class UserEndpoints
{
    public static RouteGroupBuilder MapUserEndpoints (this IEndpointRouteBuilder app)
    {
        var User = app.MapGroup("/auth");

        User.MapPostUitloggenEndpoint();
        return User;
    }
}