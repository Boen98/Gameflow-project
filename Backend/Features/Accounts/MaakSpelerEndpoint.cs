using Microsoft.AspNetCore.Identity;

public static class MaakSpelerEndpoint
{
    public static void MapMaakSpelerEndpoint(
        this IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/spelers", Handle)
            .RequireAuthorization(
                policy => policy.RequireRole("Admin"));
    }

    private static async Task<IResult> Handle(
        MaakSpelerDTO request,
        UserManager<User> userManager)
    {
        var email = request.Email.Trim();

        var gebruiker = new User
        {
            UserName = email,
            Email = email
        };

        var aanmaken = await userManager.CreateAsync(
            gebruiker,
            request.Password);

        if (!aanmaken.Succeeded)
        {
            return Results.ValidationProblem(
                aanmaken.Errors
                    .GroupBy(fout => fout.Code)
                    .ToDictionary(
                        groep => groep.Key,
                        groep => groep
                            .Select(fout => fout.Description)
                            .ToArray()));
        }

        return Results.Ok(new
        {
            bericht =
                "Spelersaccount aangemaakt. " +
                "De speler kan nu inloggen."
        });
    }
}