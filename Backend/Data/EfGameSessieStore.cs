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

    public async Task<bool> DeleteGameSessie(int gameSessieId)
    {
        await using var transactie = await _db.Database.BeginTransactionAsync();

        // Zet de status tijdelijk op verwijderen.
        // Dit gebeurt alleen als de gamesessie nog niet gestart is.
        // De database vergrendelt hierdoor deze gamesessie tijdens de transactie.
        var aantalGewijzigdeRijen = await _db.gameSessies
            .Where(g => g.GameSessieId == gameSessieId && g.GameStatus != "gestart")
            .ExecuteUpdateAsync(wijzigingen => wijzigingen
                .SetProperty(g => g.GameStatus, "verwijderen"));

        if (aantalGewijzigdeRijen == 0)
        {
            await transactie.RollbackAsync();
            return false;
        }

        // Haal de teams en rondes van deze gamesessie op.
        var teamIds = await _db.teams
            .Where(t => t.GameSessieId == gameSessieId)
            .Select(t => t.Id)
            .ToListAsync();

        var rondeIds = await _db.rondes
            .Where(r => r.GameSessieId == gameSessieId)
            .Select(r => r.Id)
            .ToListAsync();

        // Verwijder eerst de voortgang.
        // Bijbehorende ronde-resultaten worden automatisch mee verwijderd.
        await _db.teamRondeVoortgangen
            .Where(v => teamIds.Contains(v.TeamId) || rondeIds.Contains(v.RondeId))
            .ExecuteDeleteAsync();

        // Verwijder daarna de gamesessie.
        // Teams, teamleden, antwoorden en rondes worden via cascade verwijderd.
        var aantalVerwijderd = await _db.gameSessies
            .Where(g => g.GameSessieId == gameSessieId)
            .ExecuteDeleteAsync();

        await transactie.CommitAsync();

        return aantalVerwijderd == 1;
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