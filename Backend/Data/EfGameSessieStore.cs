using System.Data.Common;
using Microsoft.EntityFrameworkCore;

public class EfGameSessieStore : IGameSessieStore

{
    private readonly GameFlowDb _db;

    public EfGameSessieStore(GameFlowDb db){
        _db = db;
    }
public async Task<GameSessie> PostGameSessie(int startSituatieTijd,int aantalIngesteldeRondes,int tijdVoorRondesInMinuten, int ingesteldeAantalTeams, int ingesteldeAantalSpelersPerTeam, List<DateTimeOffset> startdatums)
    {
        var newGameSessie = new GameSessie
        {
            StartSituatieTijd = startSituatieTijd,
            AantalIngesteldeRondes = aantalIngesteldeRondes,
            TijdVoorRondesInMinuten = tijdVoorRondesInMinuten,
            IngesteldeAantalTeams = ingesteldeAantalTeams,
            IngesteldeAantalSpelersPerTeam = ingesteldeAantalSpelersPerTeam
        };

        for (int i = 0; i < aantalIngesteldeRondes; i++)
{
        newGameSessie.Rondes.Add(new Ronde
    {
            Nummer = i + 1,
            GeplandeStartMoment = startdatums[i].UtcDateTime,
            IsAfgesloten = false
    });
}

        _db.gameSessies.Add(newGameSessie);
        await _db.SaveChangesAsync();
        return newGameSessie;
    }
    public async Task<GameSessie?> GetGameSessie(int gameSessieId)
    {
         return await _db.gameSessies.FirstOrDefaultAsync(gamesessie => gamesessie.GameSessieId == gameSessieId);
    }
    public async Task<GameSessie> StartGameSessie(GameSessie gameSessie)
    {
        gameSessie.GameStatus = "gestart";
        gameSessie.GestartOp = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return gameSessie;
    }
    public async Task<List<Ronde>> GetRondes(int gameSessieId)
    {
    return await _db.rondes.Where(r => r.GameSessieId == gameSessieId).ToListAsync();
    }

    public async Task<List<GameSessieOverzicht>> GetGameSessies()
    {
       return await _db.gameSessies.OrderByDescending(g => g.GameSessieId).Select(g => new GameSessieOverzicht( g.GameSessieId, g.GameStatus,g.AantalIngesteldeRondes)).ToListAsync();
    }
}