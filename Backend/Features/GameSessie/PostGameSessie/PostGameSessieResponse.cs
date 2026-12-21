public record PostGameSessieResponse(
    int Id, int startSituatieTijd, int aantalIngesteldeRondes, int tijdVoorRondesInMinuten,
    int ingesteldeAantalTeams, int ingesteldeAantalSpelersPerTeam, IReadOnlyList<GamesessieTeam> Teams);

public record GamesessieTeam(string Naam, string Teamcode);
