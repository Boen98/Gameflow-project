public static class Simulatie
{
    public static (int Gasten, decimal Bezetting) BerekenBezetting(int vraag, int capaciteit)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(vraag);
        ArgumentOutOfRangeException.ThrowIfNegative(capaciteit);

        int gasten = Math.Min(vraag, capaciteit);
        decimal bezetting = capaciteit == 0 ? 0m : (decimal)gasten / capaciteit;

        return (gasten, bezetting);
    }
}
