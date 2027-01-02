public interface IGameSessieStore
{
    Task<GameSessie> PostGameSessie(
        int startSituatieTijd,
        int aantalIngesteldeRondes,
        int tijdVoorRondesInMinuten,
        int ingesteldeAantalTeams,
        int ingesteldeAantalSpelersPerTeam,
        List<DateTimeOffset> startdatums);

    Task<List<GameSessieOverzicht>> GetGameSessies();
    Task<GameSessie?> GetGameSessie(int gameSessieId);
    Task<bool> DeleteGameSessie(int gameSessieId);

    Task<GameSessie> StartGameSessie(GameSessie gamesessie);

    Task<List<Ronde>> GetRondes(int gameSessieId);

}