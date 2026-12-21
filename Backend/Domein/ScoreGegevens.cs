public readonly record struct RestaurantScoreBasis(decimal Omzet, decimal Winst)
{
    public decimal Kostenratio => (Omzet - Winst) / Omzet;
}

public sealed record RondeScoreInvoer(
    decimal Omzet,
    decimal Kosten,
    decimal Klanttevredenheid,
    decimal Personeelstevredenheid,
    decimal Marketingbereik,
    decimal Reputatie,
    bool StrategieControleA,
    bool StrategieControleB)
{
    public decimal Winst => Omzet - Kosten;
}

public enum ScoreHoofddoel
{
    MaximaleWinst,
    SterkeGroei,
    TevredenKlanten,
    GezondeFinancien,
    EfficientWerken,
    GoedWerkgeverschap
}

public sealed record Doelmeting(string Naam, decimal? Waarde, decimal Norm, string Eenheid, bool LagerIsBeter = false);

public sealed record Doelvoortgang(decimal? Realisatie, IReadOnlyList<Doelmeting> Metingen);

public sealed record RondescoreResultaat(
    decimal Omzet,
    decimal Kostenbeheersing,
    decimal Winst,
    decimal Klanttevredenheid,
    decimal Personeelstevredenheid,
    decimal Omzetgroei,
    decimal Marketingbereik,
    decimal Reputatie,
    decimal Strategie)
{
    public decimal Resultaatpunten => Omzet + Kostenbeheersing + Winst + Klanttevredenheid +
        Personeelstevredenheid + Omzetgroei + Marketingbereik + Reputatie;

    public decimal Totaal => Resultaatpunten + Strategie;
}

public sealed record EindscoreResultaat(decimal GemiddeldeRondescore, decimal Doelrealisatie)
{
    public decimal Totaal => GemiddeldeRondescore * ScoreNormen.GewichtRondescores +
        Doelrealisatie * ScoreNormen.EindscoreMaxPunten * ScoreNormen.GewichtDoelrealisatie;
}
