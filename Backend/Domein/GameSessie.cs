public class GameSessie
{
     public int GameSessieId { get; set; }
    public string GameStatus { get; set; } = "";
    public DateTime? GestartOp { get; set; }
    public List<Team>? GekopeldeTeams { get; set; }
    public List<Ronde> Rondes { get; set; } = new();
    
    // wat ingevult gaat worden door de beheerder
    public int StartSituatieTijd { get; set; }
    public int AantalIngesteldeRondes { get; set; }
    public int TijdVoorRondesInMinuten {get; set;}
    public int IngesteldeAantalTeams { get; set; }
    public int IngesteldeAantalSpelersPerTeam { get; set; }

    public DateTime? StartsituatieDeadline()
{
    if (StartSituatieTijd <= 0 || GestartOp is null)
    {
        return null;
    }

    var gestartOpUtc = DateTime.SpecifyKind(GestartOp.Value, DateTimeKind.Utc);

    return gestartOpUtc.AddMinutes(StartSituatieTijd);
}
} 
    