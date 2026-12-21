using System.Globalization;

public sealed record KpiUitleg(string Kpi, string Naam, string Reden);
public sealed record RondeUitleg(IReadOnlyList<KpiUitleg> PerKpi, IReadOnlyList<KpiUitleg> Belangrijkste);

public static class RondeToelichting
{
    private static readonly CultureInfo Nederlands = CultureInfo.GetCultureInfo("nl-NL");

    public static RondeUitleg Maak(RestaurantProfiel restaurant, TeamRondeResultaat ronde, TeamRondeResultaat? vorige,
        decimal? omzetgroei, decimal? vorigeGroei)
    {
        var basis = restaurant.ScoreBasis;
        var keuzes = ronde.Keuzes;
        decimal winst = ronde.Omzet - ronde.Kosten;
        decimal klantVorig = vorige?.Klanttevredenheid ?? RestaurantStand.Begin.Klanttevredenheid;
        decimal personeelVorig = vorige?.Personeelstevredenheid ?? RestaurantStand.Begin.Personeelstevredenheid;
        decimal reputatieVorig = vorige?.Reputatie ?? RestaurantStand.Begin.Reputatie;
        decimal werkdrukstraf = RestaurantSpel.Werkdrukstraf(ronde.Verkoop, ronde.Capaciteit);
        decimal servicebonus = RestaurantSpel.Servicebonus(ronde.Verkoop, ronde.Vraag);

        string omzet = ronde.Verkoop > 0
            ? $"{ronde.Verkoop} maaltijden verkocht tegen {Euro(ronde.Omzet / ronde.Verkoop)} per maaltijd."
            : "Er zijn geen maaltijden verkocht, dus was er geen verkoopopbrengst.";
        string kosten = keuzes is null
            ? "Inkoop, personeel, vaste lasten en extra budgetten bepalen de kosten. De keuzes van deze ronde zijn niet opgeslagen."
            : $"{keuzes.Voorraad} maaltijden ingekocht voor {Euro(keuzes.Voorraad * restaurant.Inkoopprijs)}, " +
              $"{Euro(keuzes.Medewerkers * RestaurantSpel.PersoneelskostenPerMedewerker)} voor personeel, " +
              $"{Euro(restaurant.VasteKosten)} aan vaste lasten en " +
              $"{Euro(keuzes.Marketing + keuzes.Training + keuzes.Kwaliteit)} aan extra budgetten.";
        string winstReden = vorige is null
            ? $"{Euro(ronde.Omzet)} omzet min {Euro(ronde.Kosten)} kosten."
            : $"De omzet veranderde met {GetekendEuro(ronde.Omzet - vorige.Omzet)} en de kosten met " +
              $"{GetekendEuro(ronde.Kosten - vorige.Kosten)}. Het verschil bepaalt de verandering in winst.";
        string klant = keuzes is null
            ? $"{ronde.Verkoop} van {ronde.Vraag} gevraagde maaltijden verkocht. Service-effect: {Getekend(servicebonus)} punten. " +
              "Prijs en kwaliteitsbudget zijn voor deze ronde niet opgeslagen."
            : $"{ronde.Verkoop} van {ronde.Vraag} gevraagde maaltijden verkocht. " +
              $"Prijs {Getekend(RestaurantSpel.Prijsbonus(keuzes.Prijs))}, kwaliteit {Getekend(keuzes.Kwaliteit / 20m)} " +
              $"en service {Getekend(servicebonus)} punten vóór begrenzing.";
        string personeel = keuzes is null
            ? $"De keuken verkocht {ronde.Verkoop} maaltijden bij een capaciteit van {ronde.Capaciteit}. " +
              $"Werkdruk: {Getekend(-werkdrukstraf)} punten. Het trainingsbudget is niet opgeslagen."
            : $"Training {Getekend(keuzes.Training / 20m)} en werkdruk {Getekend(-werkdrukstraf)} punten vóór begrenzing. " +
              $"Verkoop was {ronde.Verkoop} bij een capaciteit van {ronde.Capaciteit}.";
        string groei = omzetgroei is null || vorige is null
            ? "Er is geen eerdere omzet boven nul om mee te vergelijken."
            : $"De omzet ging van {Euro(vorige.Omzet)} naar {Euro(ronde.Omzet)}.";
        string marketing = keuzes switch
        {
            { Marketing: 0 } => "Zonder marketingbudget is het bereik nul.",
            null => "Het bereik hangt af van budget en kanaal. Die keuzes zijn voor deze ronde niet opgeslagen.",
            _ => $"{Euro(keuzes.Marketing)} via {Kanaalnaam(keuzes.Kanaal)} leverde een geschat bereik van " +
                $"{ronde.Marketingbereik.ToString("0.#", Nederlands)} personen op."
        };
        string reputatie = $"Klanttevredenheid veranderde met {Getekend(ronde.Klanttevredenheid - klantVorig)} punten. " +
            "Daarvan werkt 20% door in de reputatie.";

        // Vergelijk veranderingen op hun eigen schaal, zodat bedragen in euro's niet automatisch bovenaan staan.
        (KpiUitleg Uitleg, decimal Invloed)[] uitleg =
        [
            (new("omzet", "Omzet", omzet), Invloed(ronde.Omzet, vorige?.Omzet ?? basis.Omzet, basis.Omzet)),
            (new("kosten", "Totale kosten", kosten), Invloed(ronde.Kosten, vorige?.Kosten ?? basis.Omzet - basis.Winst, basis.Omzet - basis.Winst)),
            (new("winst", "Winst", winstReden), Invloed(winst, vorige is null ? basis.Winst : vorige.Omzet - vorige.Kosten, basis.Winst)),
            (new("klant", "Klanttevredenheid", klant), Invloed(ronde.Klanttevredenheid, klantVorig, ScoreNormen.TevredenheidNorm)),
            (new("personeel", "Personeelstevredenheid", personeel), Invloed(ronde.Personeelstevredenheid, personeelVorig, ScoreNormen.TevredenheidNorm)),
            (new("groei", "Omzetgroei", groei), omzetgroei is { } waarde ? Invloed(waarde, vorigeGroei ?? 0m, ScoreNormen.OmzetgroeiNorm) : -1m),
            (new("marketing", "Marketingbereik", marketing), Invloed(ronde.Marketingbereik, vorige?.Marketingbereik ?? 0m, ScoreNormen.MarketingbereikNorm)),
            (new("reputatie", "Reputatie", reputatie), Invloed(ronde.Reputatie, reputatieVorig, ScoreNormen.ReputatieNorm))
        ];
        return new(uitleg.Select(kpi => kpi.Uitleg).ToArray(),
            uitleg.OrderByDescending(kpi => kpi.Invloed).Take(3).Select(kpi => kpi.Uitleg).ToArray());
    }

    private static decimal Invloed(decimal waarde, decimal vorig, decimal norm) => Math.Abs(waarde - vorig) / norm;
    private static string Euro(decimal waarde) => waarde.ToString("C", Nederlands);
    private static string GetekendEuro(decimal waarde) => (waarde < 0m ? "−" : waarde > 0m ? "+" : "") + Euro(Math.Abs(waarde));
    private static string Getekend(decimal waarde) => waarde.ToString("+0.#;-0.#;0", Nederlands);
    private static string Kanaalnaam(SpelKanaal kanaal) => kanaal switch
    {
        SpelKanaal.Lokaal => "het lokale kanaal",
        SpelKanaal.Online => "het online kanaal",
        _ => "de combinatie van kanalen"
    };
}
