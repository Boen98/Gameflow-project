public static class ScoreBerekening
{
    public static decimal Punten(decimal waarde, decimal norm, decimal max)
    {
        if (norm <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(norm));
        }

        if (max < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(max));
        }

        decimal verhouding = waarde / norm;

        return Math.Clamp(verhouding, 0m, 1m) * max;
    }

    public static decimal BezettingPunten(decimal bezetting)
    {
        var afwijking = Math.Abs(bezetting - ScoreNormen.BezettingIdeaal);
        return ScoreNormen.BezettingMaxPunten * Math.Max(0m, 1m - afwijking / ScoreNormen.BezettingMarge);
    }
}