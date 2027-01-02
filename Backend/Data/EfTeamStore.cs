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

        if (await KiesVerlopenStartsituatie(team) is int restauranttypeId)
        {
            await ZetRestauranttype(teamId, restauranttypeId);
        }
    }

    private async Task<int?> KiesVerlopenStartsituatie(Team team)
    {
        var gameSessie = await _db.gameSessies.AsNoTracking()
            .FirstOrDefaultAsync(sessie => sessie.GameSessieId == team.GameSessieId);
        return gameSessie is not null && StartsituatieRegels.MoetAutomatischKiezen(team, gameSessie, DateTime.UtcNow)
            ? await KiesWillekeurigRestauranttypeId()
            : null;
    }

    private async Task<int?> KiesWillekeurigRestauranttypeId()
    {
        var restauranttypeIds = await _db.Restauranttypes.Select(type => type.Id).ToListAsync();
        return restauranttypeIds.Count == 0 ? null : restauranttypeIds[Random.Shared.Next(restauranttypeIds.Count)];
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


    public async Task<RondeAfsluitResultaat> SluitRondeAf(int rondeId)
    {
        bool gebruiktSqlServer = _db.Database.IsSqlServer();
        await using var transactie = gebruiktSqlServer ? await _db.Database.BeginTransactionAsync() : null;

        // Een tweede afsluitverzoek leest de ronde pas nadat het eerste verzoek klaar is.
        if (gebruiktSqlServer && !await TeamRondeLock.VergrendelAfsluitingAsync(_db, rondeId))
        {
            return RondeAfsluitResultaat.Bezig;
        }

        var ronde = await _db.rondes.SingleOrDefaultAsync(r => r.Id == rondeId);
        if (ronde is null)
        {
            return RondeAfsluitResultaat.NietGevonden;
        }
        if (ronde.IsAfgesloten)
        {
            return RondeAfsluitResultaat.AlAfgesloten;
        }

        var rondesVoorBerekening = await _db.rondes.AsNoTracking()
            .Where(r => r.GameSessieId == ronde.GameSessieId && r.Nummer < ronde.Nummer)
            .OrderBy(r => r.Nummer).ToListAsync();
        if (rondesVoorBerekening.Any(r => !r.IsAfgesloten))
        {
            return RondeAfsluitResultaat.EerdereRondeOpen;
        }

        var teamIds = await _db.teams.Where(t => t.GameSessieId == ronde.GameSessieId)
            .OrderBy(t => t.Id).Select(t => t.Id).ToListAsync();
        rondesVoorBerekening.Add(ronde);

        if (gebruiktSqlServer)
        {
            // Wacht eerst op lopende indieningen. Daarna kunnen de antwoorden tijdens de berekening niet meer wijzigen.
            foreach (var teamId in teamIds)
            {
                foreach (var teBerekenenRonde in rondesVoorBerekening)
                {
                    if (!await TeamRondeLock.VergrendelAsync(_db, teamId, teBerekenenRonde.Id))
                    {
                        return RondeAfsluitResultaat.Bezig;
                    }
                }
            }
        }

        ronde.IsAfgesloten = true;

        foreach (var teamId in teamIds)
        {
            Ronderesultaat? vorigResultaat = null;
            // Een later toegevoegd team kan nog een resultaat van een al afgesloten ronde missen.
            foreach (var teBerekenenRonde in rondesVoorBerekening)
            {
                vorigResultaat = await BerekenTeamRonde(teamId, teBerekenenRonde, vorigResultaat);
            }
        }

        // Bewaar de afsluiting, eventuele startsituaties en alle resultaten samen.
        await _db.SaveChangesAsync();
        if (transactie is not null)
        {
            await transactie.CommitAsync();
        }

        return RondeAfsluitResultaat.Afgesloten;
    }

    public async Task<Ronderesultaat> BerekenTeamRonde(int teamId, int rondeId)
    {
        // Gebruik dezelfde lock als bij opslaan en indienen, zodat de antwoorden en de voortgang bij elkaar passen.
        bool gebruiktSqlServer = _db.Database.IsSqlServer();
        await using var transactie = gebruiktSqlServer && _db.Database.CurrentTransaction is null
            ? await _db.Database.BeginTransactionAsync()
            : null;
        if (gebruiktSqlServer && !await TeamRondeLock.VergrendelAsync(_db, teamId, rondeId))
        {
            throw new InvalidOperationException("De teamronde kon niet worden vergrendeld voor de berekening.");
        }

        var ronde = await _db.rondes.AsNoTracking().SingleOrDefaultAsync(r => r.Id == rondeId)
            ?? throw new InvalidOperationException("De ronde bestaat niet.");
        var resultaat = await BerekenTeamRonde(teamId, ronde);
        if (_db.Entry(resultaat).State == EntityState.Added)
        {
            await _db.SaveChangesAsync();
        }
        if (transactie is not null)
        {
            await transactie.CommitAsync();
        }

        return resultaat;
    }

    // Bereid het resultaat voor. De aanroeper bepaalt wanneer alle wijzigingen worden opgeslagen.
    private async Task<Ronderesultaat> BerekenTeamRonde(int teamId, Ronde ronde, Ronderesultaat? vorigResultaat = null)
    {
        var resultatenVanTeam = _db.ronderesultaten.AsNoTracking()
            .Where(resultaat => resultaat.RondeVoortgang.TeamId == teamId);
        // Geef bij een herhaalde aanroep hetzelfde resultaat terug, inclusief het oorspronkelijke tijdstip.
        var bestaandResultaat = await resultatenVanTeam
            .SingleOrDefaultAsync(resultaat => resultaat.RondeVoortgang.RondeId == ronde.Id);
        if (bestaandResultaat is not null)
        {
            return bestaandResultaat;
        }

        // Houd een eventueel automatisch gekozen type vast tot opslaan, zodat een handmatige keuze niet wordt overschreven.
        var teams = _db.Database.IsSqlServer()
            ? _db.teams.FromSqlInterpolated($"SELECT * FROM [teams] WITH (UPDLOCK) WHERE [Id] = {teamId}")
            : _db.teams.Where(t => t.Id == teamId);
        var team = await teams.AsNoTracking().SingleOrDefaultAsync()
            ?? throw new InvalidOperationException("Het team bestaat niet.");
        if (ronde.GameSessieId != team.GameSessieId)
        {
            throw new InvalidOperationException("De ronde hoort niet bij de gamesessie van het team.");
        }

        var voortgang = await _db.teamRondeVoortgangen
            .SingleOrDefaultAsync(v => v.TeamId == teamId && v.RondeId == ronde.Id)
            ?? new TeamRondeVoortgang { TeamId = teamId, RondeId = ronde.Id };

        // Wacht met de nulscore zolang het team de ronde nog kan indienen.
        if (!voortgang.IsAfgerond && !ronde.IsAfgesloten)
        {
            throw new InvalidOperationException("De ronde is nog open en het team heeft nog niet ingeleverd.");
        }

        if (ronde.Nummer > 1 && vorigResultaat is null)
        {
            var vorigeRondeIds = _db.rondes.Where(r => r.GameSessieId == team.GameSessieId && r.Nummer == ronde.Nummer - 1)
                .Select(r => r.Id);
            vorigResultaat = await resultatenVanTeam.SingleOrDefaultAsync(
                resultaat => vorigeRondeIds.Contains(resultaat.RondeVoortgang.RondeId))
                ?? throw new InvalidOperationException("Bereken eerst het resultaat van de vorige ronde.");
        }

        var gekozenRestauranttypeId = team.RestauranttypeId ?? await BereidVerlopenStartsituatieVoor(team);
        var restauranttypeId = gekozenRestauranttypeId;
        if (restauranttypeId is null && ronde.IsAfgesloten)
        {
            // Zonder startsituatietimer kiest de startsituatie niets. Bij afsluiten loten we alleen voor de berekening.
            // Bewaar het type in het resultaat, zodat het team zelf kan kiezen en we de volgende ronde niet opnieuw loten.
            restauranttypeId = vorigResultaat?.RestauranttypeId ?? await KiesWillekeurigRestauranttypeId();
        }

        var restauranttype = await _db.Restauranttypes.AsNoTracking()
            .SingleOrDefaultAsync(type => type.Id == restauranttypeId)
            ?? throw new InvalidOperationException("Het team heeft nog geen restauranttype.");

        // Een team waarvoor we alleen bij de berekening een type kiezen, telt als niet-ingeleverd.
        bool isIngeleverd = voortgang.IsAfgerond && gekozenRestauranttypeId.HasValue;
        var beslissingen = await LeesRondeBeslissingen(teamId, ronde, restauranttype, isIngeleverd);
        var resultaat = Ronderesultaat.Bereken(restauranttype, vorigResultaat, beslissingen,
            ScoreNormen.WinstnormVoor(restauranttype.Naam), isIngeleverd, DateTime.UtcNow);

        // EF slaat een eventuele nieuwe voortgang en het resultaat samen op. IsAfgerond blijft de indienstatus.
        resultaat.RondeVoortgang = voortgang;
        resultaat.RestauranttypeId = restauranttype.Id;
        _db.ronderesultaten.Add(resultaat);

        return resultaat;
    }

    private async Task<int?> BereidVerlopenStartsituatieVoor(Team team)
    {
        var bijgehoudenTeam = _db.teams.Local.SingleOrDefault(t => t.Id == team.Id);
        if (bijgehoudenTeam?.RestauranttypeId is int voorbereidType)
        {
            return voorbereidType;
        }

        var type = await KiesVerlopenStartsituatie(team);
        if (type is not null)
        {
            (bijgehoudenTeam ?? _db.teams.Attach(team).Entity).RestauranttypeId = type;
        }

        return type;
    }

    private async Task<(IReadOnlyList<(Beslissing Type, decimal Waarde)> Waarden, IReadOnlySet<Beslissing> LegeBeslissingen)>
        LeesRondeBeslissingen(int teamId, Ronde ronde, Restauranttype restauranttype, bool isIngeleverd)
    {
        var rondesTotNu = _db.rondes.Where(r => r.GameSessieId == ronde.GameSessieId && r.Nummer <= ronde.Nummer);
        var rondeNummers = rondesTotNu.Select(r => r.Nummer);
        var vragen = await _db.vragen.AsNoTracking().Where(v => rondeNummers.Contains(v.RondeNummer)).ToListAsync();
        var vraagIds = vragen.Select(v => v.Id).ToArray();
        var antwoorden = await _db.teamAntwoorden.AsNoTracking()
            .Where(a => a.TeamId == teamId && vraagIds.Contains(a.VraagId))
            .ToDictionaryAsync(a => a.VraagId, a => a.Waarde);
        var ingeleverdeRondes = await rondesTotNu
            .Join(_db.teamRondeVoortgangen.Where(v => v.TeamId == teamId && v.IsAfgerond),
                r => r.Id, v => v.RondeId, (r, v) => r.Nummer)
            .ToListAsync();
        decimal lageMenuprijs = Simulatie.BerekenMenuprijzen(restauranttype.Prijs).Laag;

        // Neem per beslissing de laatste keer dat ze gevraagd werd. Zo blijft de waarde ook behouden als ze langer ontbreekt.
        var vorigeWaarden = vragen.Where(v => v.RondeNummer < ronde.Nummer)
            .GroupBy(v => v.Beslissing)
            .Select(groep => groep.MaxBy(v => v.RondeNummer)!)
            .ToDictionary(v => v.Beslissing, v => ingeleverdeRondes.Contains(v.RondeNummer)
                && antwoorden.TryGetValue(v.Id, out decimal waarde)
                ? waarde
                : RondeBeslissingen.Minimumwaarde(v, lageMenuprijs));

        return RondeBeslissingen.Bepaal(vragen.Where(v => v.RondeNummer == ronde.Nummer).ToList(),
            antwoorden, vorigeWaarden, isIngeleverd, lageMenuprijs);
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
