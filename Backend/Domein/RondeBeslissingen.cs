public static class RondeBeslissingen
{
    public static (IReadOnlyList<(Beslissing Type, decimal Waarde)> Waarden, IReadOnlySet<Beslissing> LegeBeslissingen)
        Bepaal(IReadOnlyList<Vraag> vragen, IReadOnlyDictionary<int, decimal> antwoorden,
            IReadOnlyDictionary<Beslissing, decimal> vorigeWaarden, bool isIngeleverd)
    {
        // Beslissingen die deze ronde niet worden gevraagd, houden hun vorige waarde.
        var waarden = new Dictionary<Beslissing, decimal>(vorigeWaarden);
        var legeBeslissingen = new HashSet<Beslissing>();

        foreach (var vraag in vragen)
        {
            if (isIngeleverd && antwoorden.TryGetValue(vraag.Id, out decimal antwoord))
            {
                waarden[vraag.Beslissing] = antwoord;
                continue;
            }

            // Een ontbrekend of niet-ingeleverd antwoord rekent met Min en levert geen onderdeelpunten op.
            waarden[vraag.Beslissing] = vraag.Min;
            legeBeslissingen.Add(vraag.Beslissing);
        }

        return (waarden.Select(keuze => (keuze.Key, keuze.Value)).ToArray(), legeBeslissingen);
    }
}
