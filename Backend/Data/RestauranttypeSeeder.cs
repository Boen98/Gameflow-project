using Microsoft.EntityFrameworkCore;

public class RestauranttypeSeeder
{
    public static async Task SeedAsync(GameFlowDb db)
    {
        if (await db.Restauranttypes.AnyAsync())
        {
            return;
        }

        db.Restauranttypes.AddRange(
            new Restauranttype
            {
                Naam = "Fast food restaurant",
                Beschrijving = "Veel volume, kleine marge per maaltijd.",
                Startbudget = 2000,
                Capaciteit = 30,
                StartTevredenheid = 70,
                StartDuurzaamheid = 70,
                Vraag = SimulatieConstanten.FastfoodBasisvraag,
                Prijs = 12,
                Inkoopprijs = SimulatieConstanten.FastfoodKostprijs,
                VasteKosten = 200
            },
            new Restauranttype
            {
                Naam = "Cafe",
                Beschrijving = "Kleinere besteding, terugkerende gasten.",
                Startbudget = 2000,
                Capaciteit = 25,
                StartTevredenheid = 70,
                StartDuurzaamheid = 70,
                Vraag = SimulatieConstanten.CafeBasisvraag,
                Prijs = 10,
                Inkoopprijs = SimulatieConstanten.CafeKostprijs,
                VasteKosten = 150
            },
            new Restauranttype
            {
                Naam = "Bistro",
                Beschrijving = "Balans tussen prijs, kwaliteit en service.",
                Startbudget = 2000,
                Capaciteit = 20,
                StartTevredenheid = 70,
                StartDuurzaamheid = 70,
                Vraag = SimulatieConstanten.BistroBasisvraag,
                Prijs = 22,
                Inkoopprijs = SimulatieConstanten.BistroKostprijs,
                VasteKosten = 300
            },
            new Restauranttype
            {
                Naam = "Luxe restaurant",
                Beschrijving = "Hoge prijs en hoge verwachtingen.",
                Startbudget = 2000,
                Capaciteit = 14,
                StartTevredenheid = 70,
                StartDuurzaamheid = 70,
                Vraag = SimulatieConstanten.LuxeRestaurantBasisvraag,
                Prijs = 45,
                Inkoopprijs = SimulatieConstanten.LuxeRestaurantKostprijs,
                VasteKosten = 600
            },
            new Restauranttype
            {
                Naam = "Foodtruck",
                Beschrijving = "Lage vaste kosten, beperkte capaciteit.",
                Startbudget = 2000,
                Capaciteit = 22,
                StartTevredenheid = 70,
                StartDuurzaamheid = 70,
                Vraag = SimulatieConstanten.FoodtruckBasisvraag,
                Prijs = 13,
                Inkoopprijs = SimulatieConstanten.FoodtruckKostprijs,
                VasteKosten = 120
            });

        await db.SaveChangesAsync();
    }
}
