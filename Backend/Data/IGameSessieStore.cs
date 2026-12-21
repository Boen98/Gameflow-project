public interface IGameSessieStore
{
    Task<GameSessie> PostGameSessie(
        int startSituatieTijd,
        int aantalIngesteldeRondes,
        int tijdVoorRondesInMinuten,
        int ingesteldeAantalTeams,
        int ingesteldeAantalSpelersPerTeam,
        List<DateTimeOffset> startdatums,
        IReadOnlyList<decimal>? eventfactoren = null);

    Task<GameSessie?> GetGameSessie(int gameSessieId);

    Task<GameSessie> StartGameSessie(GameSessie gamesessie);
}
