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
        decimal doelrealisatie = BerekenDoelvoortgang(basis, hoofddoel, rondes).Realisatie ?? 0m;
        return new EindscoreResultaat(gemiddeldeRondescore, doelrealisatie);
    }

    public static Doelvoortgang BerekenDoelvoortgang(
        RestaurantScoreBasis basis, ScoreHoofddoel hoofddoel, IReadOnlyList<RondeScoreInvoer> rondes)
    {
        decimal totaleWinst = rondes.Sum(ronde => ronde.Winst);
        int winstgevendeRondes = rondes.Count(ronde => ronde.Winst > 0m);
        decimal totaleOmzet = rondes.Sum(ronde => ronde.Omzet);

        // De voorlopige en definitieve doelrealisatie gebruiken dezelfde normen.
        switch (hoofddoel)
        {
            case ScoreHoofddoel.MaximaleWinst:
            {
                decimal norm = ScoreNormen.MaximaleWinstFactor * basis.Winst;
                return new(Punten(totaleWinst, norm, 1m), [new("Totale winst", totaleWinst, norm, "euro")]);
            }
            case ScoreHoofddoel.SterkeGroei:
            {
                decimal? groei = rondes.Count >= 2 && rondes[0].Omzet > 0m
                    ? (rondes[^1].Omzet - rondes[0].Omzet) / rondes[0].Omzet : null;
                return new(groei is { } waarde ? Punten(waarde, ScoreNormen.SterkeGroeiNorm, 1m) : null,
                    [new("Omzetgroei ten opzichte van ronde 1", groei, ScoreNormen.SterkeGroeiNorm, "percentage")]);
            }
            case ScoreHoofddoel.TevredenKlanten:
            {
                decimal? klant = rondes.Skip(1).Average(ronde => (decimal?)ronde.Klanttevredenheid);
                return new(klant is { } waarde ? Punten(waarde, ScoreNormen.DoelTevredenheidNorm, 1m) : null,
                    [new("Gemiddelde klanttevredenheid vanaf ronde 2", klant, ScoreNormen.DoelTevredenheidNorm, "score")]);
            }
            case ScoreHoofddoel.GezondeFinancien:
            {
                decimal winstnorm = ScoreNormen.GezondeFinancienWinstFactor * basis.Winst;
                decimal realisatie = Punten(winstgevendeRondes, ScoreNormen.GezondeFinancienWinstgevendeRondes,
                    1m - ScoreNormen.GezondeFinancienGewichtWinst) +
                    Punten(totaleWinst, winstnorm, ScoreNormen.GezondeFinancienGewichtWinst);
                return new(realisatie,
                [
                    new("Winstgevende rondes", winstgevendeRondes, ScoreNormen.GezondeFinancienWinstgevendeRondes, "rondes"),
                    new("Totale winst", totaleWinst, winstnorm, "euro")
                ]);
            }
            case ScoreHoofddoel.EfficientWerken:
            {
                decimal? kostenratio = totaleOmzet > 0m ? rondes.Sum(ronde => ronde.Kosten) / totaleOmzet : null;
                decimal? realisatie = kostenratio is { } waarde
                    ? Punten(basis.Kostenratio - waarde + ScoreNormen.EfficientWerkenCorrectie, ScoreNormen.EfficientWerkenNorm, 1m)
                    : null;
                return new(realisatie,
                    [new("Totale kosten als deel van de omzet", kostenratio,
                        basis.Kostenratio + ScoreNormen.EfficientWerkenCorrectie - ScoreNormen.EfficientWerkenNorm,
                        "percentage", LagerIsBeter: true)]);
            }
            case ScoreHoofddoel.GoedWerkgeverschap:
            {
                decimal? personeel = rondes.Skip(1).Average(ronde => (decimal?)ronde.Personeelstevredenheid);
                decimal? realisatie = personeel is { } waarde
                    ? Punten(waarde, ScoreNormen.DoelTevredenheidNorm, ScoreNormen.GoedWerkgeverschapGewichtTevredenheid) +
                        Punten(winstgevendeRondes, ScoreNormen.GoedWerkgeverschapWinstgevendeRondes,
                            1m - ScoreNormen.GoedWerkgeverschapGewichtTevredenheid)
                    : null;
                return new(realisatie,
                [
                    new("Gemiddelde personeelstevredenheid vanaf ronde 2", personeel, ScoreNormen.DoelTevredenheidNorm, "score"),
                    new("Winstgevende rondes", winstgevendeRondes, ScoreNormen.GoedWerkgeverschapWinstgevendeRondes, "rondes")
                ]);
            }
            default:
                throw new ArgumentOutOfRangeException(nameof(hoofddoel));
        }
    }
}
