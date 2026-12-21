public static class PostGameSessieHandler
{
    public static async Task<IResult> Handle(
        PostGameSessieDTO request,
        IGameSessieStore store,
        ITeamStore teamStore)
    {
        // Kortere sessies blijven beschikbaar als oefensessie.
        if (request.AantalIngesteldeRondes < 1 ||
            request.AantalIngesteldeRondes > ScoreNormen.AantalRondes)
        {
            return Results.BadRequest(new
            {
                message = $"Het aantal rondes moet tussen 1 en {ScoreNormen.AantalRondes} liggen."
            });
        }

        // Nieuw: aantal startdatums controleren
        if (request.Startdatums == null ||
            request.Startdatums.Count != request.AantalIngesteldeRondes)
        {
            return Results.BadRequest(new
            {
                message = "Het aantal startdatums moet gelijk zijn aan het aantal rondes."
            });
        }

        // Nieuw: volgorde van startdatums controleren
        for (int i = 1; i < request.Startdatums.Count; i++)
        {
            if (request.Startdatums[i] < request.Startdatums[i - 1])
            {
                return Results.BadRequest(new
                {
                    message = "Een startdatum mag niet eerder zijn dan die van de vorige ronde."
                });
            }
        }

        if (request.Eventfactoren is { } factoren &&
            (factoren.Count != request.AantalIngesteldeRondes || factoren.Any(factor => factor is not (0.90m or 1m or 1.10m))))
        {
            return Results.BadRequest(new { message = "Kies voor iedere ronde een geldige eventfactor." });
        }

        var newGameSessie = await store.PostGameSessie(
            request.StartSituatieTijdInMinuten,
            request.AantalIngesteldeRondes,
            request.TijdVoorRondesInMinuten,
            request.IngesteldeAantalTeams,
            request.IngesteldeAantalSpelersPerTeam,
            request.Startdatums,
            request.Eventfactoren);

        var teams = await teamStore.Post(
            newGameSessie.IngesteldeAantalTeams,
            newGameSessie.IngesteldeAantalSpelersPerTeam,
            newGameSessie.GameSessieId);

        var response = new PostGameSessieResponse(
            newGameSessie.GameSessieId,
            newGameSessie.StartSituatieTijd,
            newGameSessie.AantalIngesteldeRondes,
            newGameSessie.TijdVoorRondesInMinuten,
            newGameSessie.IngesteldeAantalTeams,
            newGameSessie.IngesteldeAantalSpelersPerTeam,
            teams.Select(team => new GamesessieTeam(team.Teamnaam, team.Teamcode)).ToList());

        return Results.Ok(response);
    }
}
