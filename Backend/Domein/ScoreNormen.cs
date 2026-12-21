public static class ScoreNormen
{
    // Basisomzet en basiswinst van de standaardronde per restauranttype.
    public static readonly RestaurantScoreBasis Fastfood = new(1_080m, 220m);
    public static readonly RestaurantScoreBasis Cafe = new(750m, 75m);
    public static readonly RestaurantScoreBasis Bistro = new(1_320m, 240m);
    public static readonly RestaurantScoreBasis LuxeRestaurant = new(1_800m, 300m);
    public static readonly RestaurantScoreBasis Foodtruck = new(845m, 100m);

    public const decimal FinancieleNormFactor = 1.20m;
    public const decimal KostenratioMarge = 0.20m;
    public const decimal TevredenheidNorm = 100m;
    public const decimal OmzetgroeiNorm = 0.15m;
    public const decimal OmzetgroeiFractieZonderVergelijking = 0.50m;
    public const decimal MarketingbereikNorm = 1_500m;
    public const decimal ReputatieNorm = 100m;

    public const decimal OmzetMaxPunten = 10m;
    public const decimal KostenbeheersingMaxPunten = 10m;
    public const decimal WinstMaxPunten = 20m;
    public const decimal KlanttevredenheidMaxPunten = 15m;
    public const decimal PersoneelstevredenheidMaxPunten = 10m;
    public const decimal OmzetgroeiMaxPunten = 10m;
    public const decimal MarketingbereikMaxPunten = 5m;
    public const decimal ReputatieMaxPunten = 5m;
    public const decimal PuntenPerStrategiecontrole = 7.5m;

    public const int AantalRondes = 5;
    public const decimal GewichtRondescores = 0.70m;
    public const decimal GewichtDoelrealisatie = 0.30m;
    public const decimal EindscoreMaxPunten = 100m;

    public const decimal MaximaleWinstFactor = 6m;
    public const decimal SterkeGroeiNorm = 0.20m;
    public const decimal DoelTevredenheidNorm = 85m;
    public const int GezondeFinancienWinstgevendeRondes = 4;
    public const decimal GezondeFinancienWinstFactor = 4m;
    public const decimal GezondeFinancienGewichtWinst = 0.50m;
    public const decimal EfficientWerkenCorrectie = 0.05m;
    public const decimal EfficientWerkenNorm = 0.10m;
    public const int GoedWerkgeverschapWinstgevendeRondes = 3;
    public const decimal GoedWerkgeverschapGewichtTevredenheid = 0.80m;
}
