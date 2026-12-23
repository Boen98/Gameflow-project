
using Microsoft.EntityFrameworkCore;

public static class VraagSeeder
{

    public static async Task seedAsync(GameFlowDb db)
    {
        await SeedRonde1(db);
        await SeedRonde2(db);

    }
    public static async Task SeedRonde1(GameFlowDb db)
    {
        // Controleren PER ronde anders return je altijd bij latere rondes ook
        if (await db.vragen.AnyAsync(v => v.RondeNummer == 1))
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

public static List<Vraag> MaakRonde2()
{
    return new List<Vraag>
    {
        // financieel
        new Vraag
        {
            Tekst = "Andere restaurants in de buurt verhogen hun prijzen. Welke verkoopprijs vraag je nu voor een hoofdgerecht? (in euro's)",
            Categorie = VraagCategorie.Financieel,
            RondeNummer = 2,
            Beslissing = Beslissing.Menuprijs,
            Min = 8m,
            Max = 35m
        },

        // Financieel
        new Vraag
        {
            Tekst = "Je leverancier geeft korting bij een grotere bestelling, maar verse ingrediënten blijven niet lang goed. Hoeveel euro reserveer je voor de inkoop?",
            Categorie = VraagCategorie.Financieel,
            RondeNummer = 2,
            Beslissing = Beslissing.Inkoopbudget,
            Min = 250m,
            Max = 5000m
        },

        // Marketing
        new Vraag
        {
            Tekst = "Je restaurant heeft nog weinig online reviews. Hoeveel euro investeer je in social media en advertenties om bekender te worden?",
            Categorie = VraagCategorie.Marketing,
            RondeNummer = 2,
            Beslissing = Beslissing.Marketingbudget,
            Min = 0m,
            Max = 1500m
        },

        // Marketing
        new Vraag
        {
            Tekst = "Gasten die snel geholpen worden, komen terug en vertellen het door. Maar elke extra medewerker kost je loon. Met hoeveel personeel ga je deze ronde spelen?",
            Categorie = VraagCategorie.Marketing,
            RondeNummer = 2,
            Beslissing = Beslissing.Personeel,
            Min = 1m,
            Max = 15m
        },

        // Duurzaamheid
        new Vraag
        {
            Tekst = "Een lokale boer levert seizoensgroenten, maar die zijn duurder dan die van je groothandel. Hoeveel euro reserveer je voor lokale en seizoensgebonden ingrediënten?",
            Categorie = VraagCategorie.Duurzaamheid,
            RondeNummer = 2,
            Beslissing = Beslissing.Duurzaamheidsbudget,
            Min = 0m,
            Max = 2000m
        },

        // Duurzaamheid
        new Vraag
        {
            Tekst = "Je restaurant wordt deze ronde gerenoveerd. Hoeveel euro investeer je in een duurzamere inrichting, zoals isolatie, ledverlichting en afvalscheiding?",
            Categorie = VraagCategorie.Duurzaamheid,
            RondeNummer = 2,
            Beslissing = Beslissing.Investering,
            Min = 0m,
            Max = 5000m
        }
    };
}
    public static async Task SeedRonde2(GameFlowDb db)
    {
        //controleren voor ronde 2 vragen of die er zijn
        if (await db.vragen.AnyAsync(v => v.RondeNummer == 2))
        {
            return;
        }
        await db.vragen.AddRangeAsync(MaakRonde2());
        await db.SaveChangesAsync();
    }
}
