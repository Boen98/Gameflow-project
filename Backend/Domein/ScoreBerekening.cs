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
    return 8m * Math.Max(0m, 1m - Math.Abs(bezetting - 0.90m) / 0.20m);
}

}