using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

public class EfTeamStore : ITeamStore

{
    private readonly GameFlowDb _db;

    public EfTeamStore(GameFlowDb db)
    {
        _db = db;
    }
    public async Task<List<Team>> Post(int aantalTeams, int aantalLeden, int gamesessieid)
    {
{
    var teams = new List<Team>();

    for (int i = 1; i <= aantalTeams; i++)
    {
        string randomTeamCode;
        bool randomTeamCodeBestaat;

        do
        {
            randomTeamCode = GenereerRandomCode();

            randomTeamCodeBestaat =
                teams.Any(team => team.Teamcode == randomTeamCode);
        }
       while (randomTeamCodeBestaat);

        var team = new Team
        {
            Teamnaam = $"Restaurant {i}",
            Teamcode = randomTeamCode,
            Afbeelding = "",
            Alt = "",
            Leden = new List<TeamLid>(),
            GameSessieId = gamesessieid
        };

        teams.Add(team);
    }

    foreach (var team in teams)
    {
        for (int j = 1; j <= aantalLeden; j++)
        {
            team.Leden.Add(new TeamLid
            {
                Naam = $"naam {j}",
                UserID = null
            });
        }
    }

    _db.AddRange(teams);
    await _db.SaveChangesAsync();

    return teams;
    }
}
public async Task<Team?> AddTeam(int gamesessieid)
{
    var teams = await _db.teams.Where(t => t.GameSessieId == gamesessieid).Include(t => t.Leden).ToListAsync();

    if (teams.Count == 0) return null;

    int aantalLeden = teams.First().Leden.Count;

    string code;
    do
    {
        code = GenereerRandomCode();
    }
    while (await _db.teams.AnyAsync(t => t.Teamcode == code));

    var team = new Team
    {
        Teamnaam = $"Restaurant {teams.Count + 2}",
        Teamcode = code,
        Afbeelding = "",
        Alt = "",
        GameSessieId = gamesessieid,
        Leden = Enumerable.Range(1, aantalLeden)
            .Select(j => new TeamLid { Naam = $"naam {j}", UserID = null })
            .ToList()
    };

    _db.teams.Add(team);
    await _db.SaveChangesAsync();
    return team;
}
    public async Task<Team?> GetTeam(int id)
    {

          // AsNoTracking zodat je altijd de actuele waarde uit de database krijgt, ook na ZetRestauranttype
          return await _db.teams.AsNoTracking().Include(team => team.Leden).FirstOrDefaultAsync(team => team.Id == id);
    }

    public async Task<List<Team>> GetTeams(int id)
    {
        return await _db.teams.Where(team => team.GameSessieId == id).Include(team => team.Leden).ToListAsync();
    }
    
    public async Task <bool> DeleteTeam(int teamid)
    {
        var team = await _db.teams.FirstOrDefaultAsync(team => team.Id == teamid);

        if (team is null)
        {
            return false;
        }

    var aantalInSessie = await _db.teams.CountAsync(t => t.GameSessieId == team.GameSessieId);

    if (aantalInSessie <= 1)
        {
            return false;
        }
            
        _db.Remove(team);
        await _db.SaveChangesAsync();
        return true;

    }
  
    public static string GenereerRandomCode()
    {
        const string mogelijkheden = "ABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
        var code =  new char [4];

        for (int i = 0; i<code.Length; i++)
        {
                int index = RandomNumberGenerator.GetInt32(mogelijkheden.Length);
                code[i] =  mogelijkheden[index];
        }
        return new string(code);
    }

     public async  Task<(bool Gelukt, string Bericht)> JoinTeam(string teamCode, int gameCode, string userId)
    {
        var team = await _db.teams.Include(t => t.Leden).FirstOrDefaultAsync(t => t.Teamcode == teamCode && t.GameSessieId == gameCode);

        if (team is null)
        {
         return (false, "Team is niet gevonden voor deze gamesessie");
        }
            var alLid =  team.Leden.Any(l => l.UserID == userId);

        if (alLid)
        {
            return (false, "Je bent al een Lid van deze team");
        }
        var vrijLid = team.Leden
            .OrderBy(l => l.Id)
            .FirstOrDefault(l => l.UserID == null);

        if (vrijLid is null)
        {
            return (false, "Dit team heeft geen vrije spelersplek meer.");
        }

      var zitAlInTeam = await _db.teams.AnyAsync(t => t.GameSessieId == gameCode && t.Leden.Any(l => l.UserID == userId));

        if (zitAlInTeam)
        {
        return (false, "Je zit al in een team van deze gamesessie.");
        }

        vrijLid.UserID = userId;
        await _db.SaveChangesAsync();

       return (true, "Je bent aan de team toegevoegd.");
    }
        // Slaat het type op in één SQL-update, alleen als het team nog geen type heeft
    // Geeft false terug als er al een type was, zodat een eerdere keuze nooit wordt overschreven
    public async Task<bool> ZetRestauranttype(int teamId, int restauranttypeId)
    {
        var aantalAangepast = await _db.teams
            .Where(team => team.Id == teamId && team.RestauranttypeId == null)
            .ExecuteUpdateAsync(setters => setters.SetProperty(team => team.RestauranttypeId, (int?)restauranttypeId));

        return aantalAangepast == 1;
    }

    // Kiest een willekeurig restauranttype als de tijd om is en het team nog niets koos
    public async Task VulStartsituatieAan(int teamId)
    {
        var team = await _db.teams.AsNoTracking().FirstOrDefaultAsync(team => team.Id == teamId);

        if (team is null)
        {
            return;
        }

        var gameSessie = await _db.gameSessies.AsNoTracking().FirstOrDefaultAsync(gamesessie => gamesessie.GameSessieId == team.GameSessieId);

        if (gameSessie is null)
        {
            return;
        }

        if (!StartsituatieRegels.MoetAutomatischKiezen(team, gameSessie, DateTime.UtcNow))
        {
            return;
        }

        var restauranttypeIds = await _db.Restauranttypes.Select(restauranttype => restauranttype.Id).ToListAsync();

        if (restauranttypeIds.Count == 0)
        {
            return;
        }

        var willekeurigType = restauranttypeIds[Random.Shared.Next(restauranttypeIds.Count)];

        await ZetRestauranttype(teamId, willekeurigType);
    }
    public async Task<VerwijderLidResultaat> DeleteLid(int teamid, int lidid)
    {
        var team = await _db.teams.Include(t => t.Leden).FirstOrDefaultAsync(t => t.Id == teamid);

        var lid = team?.Leden.FirstOrDefault(l => l.Id == lidid);

        if (team is null || lid is null)
        {
            return VerwijderLidResultaat.NietGevonden;
        }

        if (team.Leden.Count <= 1)
        {
            return VerwijderLidResultaat.LaatsteLid;
        }

        _db.Remove(lid);
        await _db.SaveChangesAsync();
        return VerwijderLidResultaat.Verwijderd;
    }

public async Task<TeamLid?> AddLid(int teamid)
{
    var team = await _db.teams.Include(t => t.Leden).FirstOrDefaultAsync(t => t.Id == teamid);

    if (team is null)
    {
        return null;
    }

    var lid = new TeamLid
    {
        Naam = $"Naam { team.Leden.Count + 1}",
        TeamId = team.Id
    };

    _db.Add(lid);
    await _db.SaveChangesAsync();
    return lid;
}


    public async Task<bool> LeaveTeam(int teamId, string userId)
    {
        var team = await _db.teams
            .Include(team => team.Leden)
            .FirstOrDefaultAsync(team => team.Id == teamId);

        if (team is null)
        {
            return false;
        }

        var teamLid = team.Leden
            .FirstOrDefault(lid => lid.UserID == userId);

        if (teamLid is null)
        {
            return false;
        }

        // Koppeling tussen speler en team verwijderen.
        // Het team en de andere leden blijven bestaan.
        teamLid.UserID = null;

        await _db.SaveChangesAsync();

        return true;
    }

    public async Task<bool> WijzigTeamnaamAsync(int teamId, string naam)
    {
        var team = await _db.teams.FirstOrDefaultAsync(t => t.Id == teamId);
        if (team is null) return false;

        team.Teamnaam = naam;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> WijzigLidnaamAsync(int teamId, int lidId, string naam)
    {
        var team = await _db.teams.Include(t => t.Leden).FirstOrDefaultAsync(t => t.Id == teamId);

        var lid = team?.Leden.FirstOrDefault(l => l.Id == lidId);
        if (lid is null) return false;

        lid.Naam = naam;
        await _db.SaveChangesAsync();
        return true;
    }
    public async Task<bool> SlaTeamOp(int teamId, string teamnaam, List<PutTeamRequest.Lid> leden)
    {
        
        var team = await _db.teams.Include(t => t.Leden).FirstOrDefaultAsync(t => t.Id == teamId);

        if (team is null)
        {
            return false;
        }

        team.Teamnaam = teamnaam;

        foreach (var lid in team.Leden)
        {
            var nieuw = leden.FirstOrDefault(l => l.Id == lid.Id);

            if (nieuw is not null)
            {
                lid.Naam = nieuw.Naam.Trim();
            }
        }

        team.AantalInrichtingWijzigingen++;

        await _db.SaveChangesAsync();
        return true;
    }
}
