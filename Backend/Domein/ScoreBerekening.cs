public static class ScoreBerekening
{
    public static decimal Punten(decimal waarde, decimal norm, decimal max)
    {
        if (norm <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(norm));
        }

        if (max < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(max));
        }

        return Math.Clamp(waarde, 0m, norm) / norm * max;
    }

    public static RondescoreResultaat BerekenRondescore(
        RestaurantScoreBasis basis, RondeScoreInvoer ronde, decimal? vorigeOmzet = null)
    {
        if (basis.Omzet <= 0m || basis.Winst <= 0m || basis.Winst > basis.Omzet)
        {
            throw new ArgumentOutOfRangeException(nameof(basis));
        }

        decimal kostenfractie = ronde.Omzet > 0m
            ? 1m - (ronde.Kosten / ronde.Omzet - basis.Kostenratio) / ScoreNormen.KostenratioMarge
            : 0m;
        decimal groeipunten = vorigeOmzet is > 0m
            ? Punten((ronde.Omzet - vorigeOmzet.Value) / vorigeOmzet.Value,
                ScoreNormen.OmzetgroeiNorm, ScoreNormen.OmzetgroeiMaxPunten)
            : ScoreNormen.OmzetgroeiFractieZonderVergelijking * ScoreNormen.OmzetgroeiMaxPunten;
        int behaaldeControles = (ronde.StrategieControleA ? 1 : 0) + (ronde.StrategieControleB ? 1 : 0);

        return new RondescoreResultaat(
            Omzet: Punten(ronde.Omzet, ScoreNormen.FinancieleNormFactor * basis.Omzet, ScoreNormen.OmzetMaxPunten),
            Kostenbeheersing: Punten(kostenfractie, 1m, ScoreNormen.KostenbeheersingMaxPunten),
            Winst: Punten(ronde.Winst, ScoreNormen.FinancieleNormFactor * basis.Winst, ScoreNormen.WinstMaxPunten),
            Klanttevredenheid: Punten(ronde.Klanttevredenheid, ScoreNormen.TevredenheidNorm,
                ScoreNormen.KlanttevredenheidMaxPunten),
            Personeelstevredenheid: Punten(ronde.Personeelstevredenheid, ScoreNormen.TevredenheidNorm,
                ScoreNormen.PersoneelstevredenheidMaxPunten),
            Omzetgroei: groeipunten,
            Marketingbereik: Punten(ronde.Marketingbereik, ScoreNormen.MarketingbereikNorm,
                ScoreNormen.MarketingbereikMaxPunten),
            Reputatie: Punten(ronde.Reputatie, ScoreNormen.ReputatieNorm, ScoreNormen.ReputatieMaxPunten),
            Strategie: behaaldeControles * ScoreNormen.PuntenPerStrategiecontrole);
    }

    public static EindscoreResultaat BerekenEindscore(
        RestaurantScoreBasis basis, ScoreHoofddoel hoofddoel, IReadOnlyList<RondeScoreInvoer> rondes)
    {
        if (rondes.Count != ScoreNormen.AantalRondes)
        {
            throw new ArgumentException($"De eindscore vereist {ScoreNormen.AantalRondes} rondes.", nameof(rondes));
        }

        decimal? vorigeOmzet = null;
        decimal totaalRondescores = 0m;
        foreach (var ronde in rondes)
        {
            totaalRondescores += BerekenRondescore(basis, ronde, vorigeOmzet).Totaal;
            vorigeOmzet = ronde.Omzet;
        }

        decimal gemiddeldeRondescore = totaalRondescores / rondes.Count;
        decimal doelrealisatie = BerekenDoelrealisatie(basis, hoofddoel, rondes);
        return new EindscoreResultaat(gemiddeldeRondescore, doelrealisatie);
    }

    private static decimal BerekenDoelrealisatie(
        RestaurantScoreBasis basis, ScoreHoofddoel hoofddoel, IReadOnlyList<RondeScoreInvoer> rondes)
    {
        decimal totaleWinst = rondes.Sum(ronde => ronde.Winst);
        int winstgevendeRondes = rondes.Count(ronde => ronde.Winst > 0m);
        decimal eersteOmzet = rondes[0].Omzet;
        decimal totaleOmzet = rondes.Sum(ronde => ronde.Omzet);

        return hoofddoel switch
        {
            ScoreHoofddoel.MaximaleWinst =>
                Punten(totaleWinst, ScoreNormen.MaximaleWinstFactor * basis.Winst, 1m),
            ScoreHoofddoel.SterkeGroei => eersteOmzet > 0m
                ? Punten((rondes[^1].Omzet - eersteOmzet) / eersteOmzet, ScoreNormen.SterkeGroeiNorm, 1m)
                : 0m,
            ScoreHoofddoel.TevredenKlanten =>
                Punten(rondes.Skip(1).Average(ronde => ronde.Klanttevredenheid), ScoreNormen.DoelTevredenheidNorm, 1m),
            ScoreHoofddoel.GezondeFinancien =>
                Punten(winstgevendeRondes, ScoreNormen.GezondeFinancienWinstgevendeRondes,
                    1m - ScoreNormen.GezondeFinancienGewichtWinst) +
                Punten(totaleWinst, ScoreNormen.GezondeFinancienWinstFactor * basis.Winst,
                    ScoreNormen.GezondeFinancienGewichtWinst),
            ScoreHoofddoel.EfficientWerken => totaleOmzet > 0m
                ? Punten(basis.Kostenratio - rondes.Sum(ronde => ronde.Kosten) / totaleOmzet +
                    ScoreNormen.EfficientWerkenCorrectie, ScoreNormen.EfficientWerkenNorm, 1m)
                : 0m,
            ScoreHoofddoel.GoedWerkgeverschap =>
                Punten(rondes.Skip(1).Average(ronde => ronde.Personeelstevredenheid), ScoreNormen.DoelTevredenheidNorm,
                    ScoreNormen.GoedWerkgeverschapGewichtTevredenheid) +
                Punten(winstgevendeRondes, ScoreNormen.GoedWerkgeverschapWinstgevendeRondes,
                    1m - ScoreNormen.GoedWerkgeverschapGewichtTevredenheid),
            _ => throw new ArgumentOutOfRangeException(nameof(hoofddoel))
        };
    }
}