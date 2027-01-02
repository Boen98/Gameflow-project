public interface ITeamStore
{
    Task<List<Team>> Post(int aantalTeams, int aantalLeden, int gamesessieid);

    Task<Team?> GetTeam(int id);

    Task<List<Team>> GetTeams(int gameSessie);

    Task <bool> DeleteTeam(int teamid);

   Task<(bool Gelukt, string Bericht)> JoinTeam(string teamCode, int gameCode, string userId);
   
   Task<bool> ZetRestauranttype(int teamId, int restauranttypeId);

   Task<bool> LeaveTeam(int teamId, string userId);

   Task VulStartsituatieAan(int teamId);

   Task<Ronderesultaat> BerekenTeamRonde(int teamId, int rondeId);
   Task<RondeAfsluitResultaat> SluitRondeAf(int rondeId);

   Task<Team?> AddTeam(int gamesessieid);

   Task<VerwijderLidResultaat> DeleteLid(int teamid, int lidid);

   Task<TeamLid?> AddLid(int teamid);

   Task<bool> WijzigTeamnaamAsync(int teamId, string naam);

   Task<bool> WijzigLidnaamAsync(int teamId, int lidId, string naam);
   Task<bool> SlaTeamOp(int teamId, string teamnaam, List<PutTeamRequest.Lid> leden);
} 
