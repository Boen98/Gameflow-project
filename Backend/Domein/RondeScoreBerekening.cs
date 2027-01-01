public static class RondeScoreBerekening
{
    public static decimal Bereken(Ronderesultaat resultaat, decimal winstnorm,
        bool isIngeleverd, IReadOnlySet<Beslissing> legeBeslissingen)
    {
        if (!isIngeleverd)
        {
            return 0m;
        }

        // Per beslissing valt bij een leeg antwoord alleen het gekoppelde scoreonderdeel weg.
        // De simulatie bewaart duurzaamheid op 0–100; de scorenorm gebruikt een fractie van 0 tot 1.
        (Beslissing Beslissing, decimal Punten)[] onderdelen =
        [
            (Beslissing.Menuprijs, ScoreBerekening.Punten(resultaat.Winst, winstnorm, ScoreNormen.WinstMaxPunten)),
            (Beslissing.Marketingbudget, ScoreBerekening.Punten(resultaat.AantalKlanten, ScoreNormen.GastenNorm, ScoreNormen.GastenMaxPunten)),
            (Beslissing.Personeel, ScoreBerekening.BezettingPunten(resultaat.Bezetting)),
            (Beslissing.Inkoopbudget, ScoreBerekening.Punten(resultaat.Klanttevredenheid, ScoreNormen.TevredenheidNorm, ScoreNormen.TevredenheidMaxPunten)),
            (Beslissing.Duurzaamheidsbudget, ScoreBerekening.Punten(resultaat.Duurzaamheid / 100m, ScoreNormen.DuurzaamheidNorm, ScoreNormen.DuurzaamheidMaxPunten)),
            (Beslissing.Investering, ScoreBerekening.Punten(resultaat.Cash, ScoreNormen.CashNorm, ScoreNormen.CashMaxPunten))
        ];

        return onderdelen.Where(onderdeel => !legeBeslissingen.Contains(onderdeel.Beslissing))
            .Sum(onderdeel => onderdeel.Punten);
    }
}
