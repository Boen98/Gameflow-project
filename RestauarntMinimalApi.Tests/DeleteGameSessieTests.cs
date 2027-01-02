using Microsoft.AspNetCore.Http;

public class DeleteGameSessieTests
{
    private class FakeGameSessieStore : IGameSessieStore
    {
        public GameSessie? GameSessieOmTerugTeGeven { get; set; }
        public int AantalKeerVerwijderen { get; set; }

        public Task<GameSessie> PostGameSessie(
            int startSituatieTijd,
            int aantalIngesteldeRondes,
            int tijdVoorRondesInMinuten,
            int ingesteldeAantalTeams,
            int ingesteldeAantalSpelersPerTeam,
            List<DateTimeOffset> startdatums)
        {
            throw new NotImplementedException();
        }

        public Task<List<GameSessieOverzicht>> GetGameSessies()
        {
            return Task.FromResult(new List<GameSessieOverzicht>());
        }

       public Task<GameSessie?> GetGameSessie(int gameSessieId)
        {
            if (GameSessieOmTerugTeGeven?.GameSessieId == gameSessieId)
            {
                return Task.FromResult<GameSessie?>(GameSessieOmTerugTeGeven);
            }

            return Task.FromResult<GameSessie?>(null);
        }

        public Task<bool> DeleteGameSessie(int gameSessieId)
        {
            AantalKeerVerwijderen++;

            if (GameSessieOmTerugTeGeven == null ||
                GameSessieOmTerugTeGeven.GameSessieId != gameSessieId ||
                GameSessieOmTerugTeGeven.GameStatus == "gestart")
            {
                return Task.FromResult(false);
            }

            GameSessieOmTerugTeGeven = null;

            return Task.FromResult(true);
        }

        public Task<GameSessie> StartGameSessie(GameSessie gamesessie)
        {
            return Task.FromResult(gamesessie);
        }

        public Task<List<Ronde>> GetRondes(int gameSessieId)
        {
            return Task.FromResult(new List<Ronde>());
        }
    }

    [Fact]
    public async Task DeleteGameSessie_Gelukt_Geeft204Terug()
    {
        var store = new FakeGameSessieStore
        {
            GameSessieOmTerugTeGeven = new GameSessie
            {
                GameSessieId = 1,
                GameStatus = "aangemaakt"
            }
        };

        var resultaat = await DeleteGameSessieHandler.Handle(1, store);

        var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(resultaat);

        Assert.Equal(StatusCodes.Status204NoContent, status.StatusCode);
        Assert.Null(store.GameSessieOmTerugTeGeven);
        Assert.Equal(1, store.AantalKeerVerwijderen);
    }

    [Fact]
    public async Task DeleteGameSessie_BestaatNiet_Geeft404Terug()
    {
        var store = new FakeGameSessieStore();

        var resultaat = await DeleteGameSessieHandler.Handle(999, store);

        var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(resultaat);

        Assert.Equal(StatusCodes.Status404NotFound, status.StatusCode);
        Assert.Equal(1, store.AantalKeerVerwijderen);
    }

    [Fact]
    public async Task DeleteGameSessie_IsAlGestart_Geeft409Terug()
    {
        var store = new FakeGameSessieStore
        {
            GameSessieOmTerugTeGeven = new GameSessie
            {
                GameSessieId = 1,
                GameStatus = "gestart"
            }
        };

        var resultaat = await DeleteGameSessieHandler.Handle(1, store);

        var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(resultaat);

        Assert.Equal(StatusCodes.Status409Conflict, status.StatusCode);
        Assert.NotNull(store.GameSessieOmTerugTeGeven);
        Assert.Equal("gestart", store.GameSessieOmTerugTeGeven.GameStatus);
        Assert.Equal(1, store.AantalKeerVerwijderen);
    }
}