public static class ScoreNormen
{
    public const decimal BezettingIdeaal = 0.90m;
    public const decimal BezettingMarge = 0.20m;
    public const decimal BezettingMaxPunten = 8m;

    // Voorlopige spelbalans voor issue #46. Het team bevestigt deze waarden bij de review.
    public const decimal CashNorm = 10_000m;
    public const decimal CashMaxPunten = 10m;

    public const decimal WinstNorm = 1_000m;
    public const decimal WinstMaxPunten = 10m;

    public const decimal GastenNorm = 100m;
    public const decimal GastenMaxPunten = 10m;

    // Tevredenheid en duurzaamheid gebruiken een schaal van 0 tot 1.
    public const decimal TevredenheidNorm = 0.80m;
    public const decimal TevredenheidMaxPunten = 10m;

    public const decimal DuurzaamheidNorm = 0.80m;
    public const decimal DuurzaamheidMaxPunten = 10m;
}
