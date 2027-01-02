public record GetRondeResultaatResponse(
    int RondeNummer,
    RondeStats Huidig,
    RondeStats? Vorig,
    decimal Score,
    decimal TotaalScore
);

// Omzet, kosten, winst en klanten zijn leeg bij de startwaarden van ronde 1.
public record RondeStats(
    decimal Cash,
    decimal Klanttevredenheid,
    decimal Duurzaamheid,
    decimal? Omzet,
    decimal? Kosten,
    decimal? Winst,
    int? AantalKlanten
);