public static class RondeBeslissingen
{
    public static (IReadOnlyList<(Beslissing Type, decimal Waarde)> Waarden, IReadOnlySet<Beslissing> LegeBeslissingen)
        Bepaal(IReadOnlyList<Vraag> vragen, IReadOnlyDictionary<int, decimal> antwoorden,
            IReadOnlyDictionary<Beslissing, decimal> vorigeWaarden, bool isIngeleverd, decimal lageMenuprijs)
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

            // Een ontbrekend of niet-ingeleverd antwoord levert geen punten op voor dit onderdeel.
            waarden[vraag.Beslissing] = Minimumwaarde(vraag, lageMenuprijs);
            legeBeslissingen.Add(vraag.Beslissing);
        }

        return (waarden.Select(keuze => (keuze.Key, keuze.Value)).ToArray(), legeBeslissingen);
    }

    internal static decimal Minimumwaarde(Vraag vraag, decimal lageMenuprijs)
    {
        // De simulatie accepteert alleen de drie prijzen van het restaurant. Gebruik bij een leeg prijsantwoord de laagste.
        return vraag.Beslissing == Beslissing.Menuprijs ? lageMenuprijs : vraag.Min;
    }
}
