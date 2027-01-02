public static class PostRondeAfsluitenHandler
{
    public static async Task<IResult> Handle(int id, ITeamStore store)
    {
        return await store.SluitRondeAf(id) switch
        {
            RondeAfsluitResultaat.Afgesloten => Results.NoContent(),
            RondeAfsluitResultaat.NietGevonden => Results.NotFound("Ronde niet gevonden."),
            RondeAfsluitResultaat.AlAfgesloten => Results.Conflict("Deze ronde is al afgesloten."),
            RondeAfsluitResultaat.EerdereRondeOpen => Results.Conflict("Sluit eerst de eerdere rondes af."),
            RondeAfsluitResultaat.Bezig => Results.Conflict("Een andere actie voor deze ronde is bezig. Probeer het opnieuw."),
            _ => throw new InvalidOperationException("Onbekend resultaat bij het afsluiten van een ronde.")
        };
    }
}
