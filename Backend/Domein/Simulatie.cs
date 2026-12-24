public static class Simulatie
{
    /// <summary>
    /// Berekent het aantal gasten dat het restaurant kan bedienen en de bezettingsgraad voor de ronde.
    /// </summary>
    public static (int Gasten, decimal Bezetting) BerekenBezetting(int vraag, int capaciteit)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(vraag);
        ArgumentOutOfRangeException.ThrowIfNegative(capaciteit);

        // Bij meer vraag dan beschikbare plaatsen bepaalt de capaciteit hoeveel gasten we bedienen.
        int gasten = Math.Min(vraag, capaciteit);

        // De bezetting is een fractie van 0 tot 1. Zonder capaciteit is ze 0.
        decimal bezetting = capaciteit == 0 ? 0m : (decimal)gasten / capaciteit;

        return (gasten, bezetting);
    }
}
