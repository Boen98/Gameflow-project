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
                Vraag = 90,
                Prijs = 12,
                Inkoopprijs = 4,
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
                Vraag = 75,
                Prijs = 10,
                Inkoopprijs = 3,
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
                Vraag = 60,
                Prijs = 22,
                Inkoopprijs = 8,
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
                Vraag = 40,
                Prijs = 45,
                Inkoopprijs = 15,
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
                Vraag = 65,
                Prijs = 13,
                Inkoopprijs = 5,
                VasteKosten = 120
            });

        await db.SaveChangesAsync();
    }
}
