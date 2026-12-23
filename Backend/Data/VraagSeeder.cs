
using Microsoft.EntityFrameworkCore;

public static class VraagSeeder
{
    public static async Task SeedAsync(GameFlowDb db)
    {
        // Controleren of er al vragen bestaan
        if (await db.vragen.AnyAsync())
        {
            return;
        }

        var vragen = new List<Vraag>
        {
            // Financiële vragen
            new Vraag
            {
                Tekst = "Welke verkoopprijs stel je in voor een hoofdgerecht? (in euro's)",
                Categorie = VraagCategorie.Financieel,
                RondeNummer = 1,
                Beslissing = Beslissing.Menuprijs,
                Min = 8m,
                Max = 35m
            },

            new Vraag
            {
                Tekst = "Hoeveel medewerkers plan je per dienst in?",
                Categorie = VraagCategorie.Financieel,
                RondeNummer = 1,
                Beslissing = Beslissing.Personeel,
                Min = 1m,
                Max = 15m
            },

            new Vraag
            {
                Tekst = "Hoeveel euro reserveer je voor de inkoop van ingrediënten?",
                Categorie = VraagCategorie.Financieel,
                RondeNummer = 1,
                Beslissing = Beslissing.Inkoopbudget,
                Min = 250m,
                Max = 5000m
            },

            // Marketingvraag
            new Vraag
            {
                Tekst = "Hoeveel euro investeer je in marketing deze ronde?",
                Categorie = VraagCategorie.Marketing,
                RondeNummer = 1,
                Beslissing = Beslissing.Marketingbudget,
                Min = 0m,
                Max = 1500m
            },

            // Duurzaamheidsvragen
            new Vraag
            {
                Tekst = "Hoeveel euro reserveer je voor het verminderen van voedselverspilling?",
                Categorie = VraagCategorie.Duurzaamheid,
                RondeNummer = 1,
                Beslissing = Beslissing.Duurzaamheidsbudget,
                Min = 0m,
                Max = 2000m
            },

            new Vraag
            {
                Tekst = "Hoeveel euro investeer je in energiezuinige keukenapparatuur?",
                Categorie = VraagCategorie.Duurzaamheid,
                RondeNummer = 1,
                Beslissing = Beslissing.Investering,
                Min = 0m,
                Max = 5000m
            }
        };

        // Alle vragen toevoegen aan de database
        await db.vragen.AddRangeAsync(vragen);

        await db.SaveChangesAsync();
    }
}
