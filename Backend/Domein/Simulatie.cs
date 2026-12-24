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

    /// <summary>
    /// Berekent de omzet, kosten, winst en de nieuwe kasstand voor één ronde.
    /// </summary>
    public static (decimal Omzet, decimal Kosten, decimal Winst, decimal Cash) BerekenFinancien(
        int gasten, decimal menuprijs, decimal kostprijs, decimal personeelskosten, decimal budgetkosten, decimal vorigeCash)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(gasten);
        ArgumentOutOfRangeException.ThrowIfNegative(menuprijs);
        ArgumentOutOfRangeException.ThrowIfNegative(kostprijs);
        ArgumentOutOfRangeException.ThrowIfNegative(personeelskosten);
        ArgumentOutOfRangeException.ThrowIfNegative(budgetkosten);

        decimal omzet = gasten * menuprijs;
        // De kostprijs geldt per bediende gast. Budgetkosten omvatten marketing en de overige budgetuitgaven.
        decimal kosten = gasten * kostprijs + personeelskosten + budgetkosten;
        decimal winst = omzet - kosten;

        // Een verlies verlaagt de kas en kan tot een negatief kassaldo leiden.
        decimal cash = vorigeCash + winst;

        return (omzet, kosten, winst, cash);
    }
}
