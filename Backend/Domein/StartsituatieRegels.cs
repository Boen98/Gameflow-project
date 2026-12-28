public static class StartsituatieRegels
{
    // Alleen automatisch kiezen als het team nog niets koos en de deadline voorbij is
    public static bool MoetAutomatischKiezen(Team team, GameSessie gameSessie, DateTime nu)
    {
        if (team.RestauranttypeId is not null)
        {
            return false;
        }

        var deadline = gameSessie.StartsituatieDeadline();

        // Geen timer? Dan wordt er nooit automatisch gekozen
        if (deadline is null)
        {
            return false;
        }

        return nu >= deadline;
    }
}