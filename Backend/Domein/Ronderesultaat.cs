public class Ronderesultaat
{
    public int Id { get; set; }
    public int RondeVoortgangId { get; set; }
    public TeamRondeVoortgang RondeVoortgang { get; set; } = null!;
    // Het type dat voor de berekening is gebruikt. Oudere resultaten hebben dit nog niet opgeslagen.
    public int? RestauranttypeId { get; set; }
    public decimal Omzet { get; set; }
    public decimal Kosten { get; set; }
    public decimal Winst { get; set; }
    public int AantalKlanten { get; set; }
    public decimal Klanttevredenheid { get; set; }
    public decimal Cash { get; set; }
    public decimal Bezetting { get; set; }
    public decimal Duurzaamheid { get; set; }
    public decimal Score { get; set; }
    public DateTime BerekendOp { get; set; }

    public static Ronderesultaat Bereken(Restauranttype restauranttype, Ronderesultaat? vorigResultaat,
        (IReadOnlyList<(Beslissing Type, decimal Waarde)> Waarden, IReadOnlySet<Beslissing> LegeBeslissingen) beslissingen,
        decimal winstnorm, bool isIngeleverd, DateTime berekendOp)
    {
        // In ronde 1 gelden de startwaarden. Daarna nemen we de stand van de vorige ronde over.
        var (startcapaciteit, _) = Simulatie.BerekenPersoneel(SimulatieConstanten.StandaardAantalMedewerkers, restauranttype.Capaciteit);
        var vorigeStand = new SimulatieStand(restauranttype,
            vorigResultaat?.Cash ?? restauranttype.Startbudget,
            vorigResultaat?.Klanttevredenheid ?? restauranttype.StartTevredenheid,
            vorigResultaat?.Duurzaamheid ?? restauranttype.StartDuurzaamheid,
            startcapaciteit);

        // De simulatie berekent de capaciteit opnieuw op basis van de personeelskeuze voor deze ronde.
        var uitkomst = Simulatie.BerekenRonde(vorigeStand, beslissingen.Waarden);
        var resultaat = new Ronderesultaat
        {
            Omzet = uitkomst.Omzet,
            Kosten = uitkomst.Kosten,
            Winst = uitkomst.Winst,
            AantalKlanten = uitkomst.Gasten,
            Klanttevredenheid = uitkomst.NieuweStand.Tevredenheid,
            Cash = uitkomst.NieuweStand.Cash,
            Bezetting = uitkomst.Bezetting,
            Duurzaamheid = uitkomst.NieuweStand.Duurzaamheid,
            BerekendOp = berekendOp
        };

        resultaat.Score = RondeScoreBerekening.Bereken(resultaat, winstnorm, isIngeleverd, beslissingen.LegeBeslissingen);
        return resultaat;
    }
}
