public sealed class TeamSpel
{
    public int TeamId { get; set; }
    public SpelRestauranttype Restauranttype { get; set; }
    public ScoreHoofddoel Hoofddoel { get; set; }
    public SpelStrategie Strategie { get; set; }
    public List<TeamRondeResultaat> Resultaten { get; set; } = new();
}

public sealed class TeamRondeResultaat
{
    public int TeamId { get; set; }
    public int Nummer { get; set; }
    public decimal Omzet { get; set; }
    public decimal Kosten { get; set; }
    public decimal Kas { get; set; }
    public decimal Klanttevredenheid { get; set; }
    public decimal Personeelstevredenheid { get; set; }
    public decimal Marketingbereik { get; set; }
    public decimal Reputatie { get; set; }
    public bool StrategieControleA { get; set; }
    public bool StrategieControleB { get; set; }
    public int Vraag { get; set; }
    public int Capaciteit { get; set; }
    public int Verkoop { get; set; }
    public SpelKeuzes? Keuzes { get; set; }

    public RondeScoreInvoer NaarScoreInvoer() => new(Omzet, Kosten, Klanttevredenheid, Personeelstevredenheid,
        Marketingbereik, Reputatie, StrategieControleA, StrategieControleB);

    public RestaurantStand NaarStand() => new(Kas, Klanttevredenheid, Personeelstevredenheid, Reputatie);

    public static TeamRondeResultaat Maak(int teamId, int nummer, RestaurantRondeUitkomst uitkomst, SpelKeuzes keuzes) => new()
    {
        TeamId = teamId,
        Nummer = nummer,
        Omzet = uitkomst.ScoreInvoer.Omzet,
        Kosten = uitkomst.ScoreInvoer.Kosten,
        Kas = uitkomst.Stand.Kas,
        Klanttevredenheid = uitkomst.Stand.Klanttevredenheid,
        Personeelstevredenheid = uitkomst.Stand.Personeelstevredenheid,
        Marketingbereik = uitkomst.ScoreInvoer.Marketingbereik,
        Reputatie = uitkomst.Stand.Reputatie,
        StrategieControleA = uitkomst.ScoreInvoer.StrategieControleA,
        StrategieControleB = uitkomst.ScoreInvoer.StrategieControleB,
        Vraag = uitkomst.Prognose.Vraag,
        Capaciteit = uitkomst.Prognose.Capaciteit,
        Verkoop = uitkomst.Prognose.Verkoop,
        Keuzes = keuzes
    };
}
