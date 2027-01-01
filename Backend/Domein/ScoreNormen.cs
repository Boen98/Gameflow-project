public static class ScoreNormen
{
    // Bezettingsscore volgens user story 8a (#46).
    public const decimal BezettingIdeaal = 0.90m;
    public const decimal BezettingMarge = 0.20m;
    public const decimal BezettingMaxPunten = 8m;

    // Spelontwerp §3 en §7: de winstnorm is 120% van de basiswinst per restauranttype.
    public const decimal WinstNormFactor = 1.20m;
    public const decimal WinstNormFastfood = 220m * WinstNormFactor;
    public const decimal WinstNormCafe = 75m * WinstNormFactor;
    public const decimal WinstNormBistro = 240m * WinstNormFactor;
    public const decimal WinstNormLuxeRestaurant = 300m * WinstNormFactor;
    public const decimal WinstNormFoodtruck = 100m * WinstNormFactor;
    public const decimal WinstMaxPunten = 20m;

    // Spelontwerp §7: klanttevredenheid gebruikt een schaal van 0 tot 100.
    public const decimal TevredenheidNorm = 100m;
    public const decimal TevredenheidMaxPunten = 15m;

    // Voorlopige waarden voor #46. Het spelontwerp geeft hiervoor geen scorenormen of maxima.
    public const decimal CashNorm = 10_000m;
    public const decimal CashMaxPunten = 10m;

    public const decimal GastenNorm = 100m;
    public const decimal GastenMaxPunten = 10m;

    // Duurzaamheid gebruikt voorlopig een schaal van 0 tot 1.
    public const decimal DuurzaamheidNorm = 0.80m;
    public const decimal DuurzaamheidMaxPunten = 10m;

    // Sluit aan bij de namen in RestauranttypeSeeder, ongeacht de database-id van het type.
    internal static decimal WinstnormVoor(string restauranttype) => restauranttype switch
    {
        "Fast food restaurant" => WinstNormFastfood,
        "Cafe" => WinstNormCafe,
        "Bistro" => WinstNormBistro,
        "Luxe restaurant" => WinstNormLuxeRestaurant,
        "Foodtruck" => WinstNormFoodtruck,
        _ => throw new InvalidOperationException($"Geen winstnorm ingesteld voor restauranttype '{restauranttype}'.")
    };
}
