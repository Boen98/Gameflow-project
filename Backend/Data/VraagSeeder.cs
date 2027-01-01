
using Microsoft.EntityFrameworkCore;

public static class VraagSeeder
{

    public static async Task seedAsync(GameFlowDb db)
    {
        await SeedRonde1(db);
        await SeedRonde2(db);
        await SeedRonde3(db);
        await SeedRonde4(db);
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

    public static List<Vraag> MaakRonde3()
{
    return new List<Vraag>
    {
        // Financieel
        new Vraag
        {
            Tekst = "Het pand naast je restaurant komt vrij. Uitbreiden is een grote gok: je geeft het geld nu uit, zonder zekerheid dat je het terugverdient. Hoeveel euro investeer je?",
            Categorie = VraagCategorie.Financieel,
            RondeNummer = 3,
            Beslissing = Beslissing.Investering,
            Min = 0m,
            Max = 10000m
        },

        // Financieel
        new Vraag
        {
            Tekst = "Een groot evenement in de buurt kan veel extra gasten opleveren, maar je betaalt het loon ook als ze wegblijven. Hoeveel medewerkers plan je in?",
            Categorie = VraagCategorie.Financieel,
            RondeNummer = 3,
            Beslissing = Beslissing.Personeel,
            Min = 1m,
            Max = 20m
        },

        // Marketing
        new Vraag
        {
            Tekst = "Een bekende foodvlogger wil je restaurant laten zien, maar vraagt daar flink geld voor. Hoeveel euro steek je deze ronde in marketing?",
            Categorie = VraagCategorie.Marketing,
            RondeNummer = 3,
            Beslissing = Beslissing.Marketingbudget,
            Min = 0m,
            Max = 3000m
        },

        // Marketing
        new Vraag
        {
            Tekst = "Een nieuwe concurrent lokt gasten met lage prijzen. Ga je mee omlaag of kies je juist voor een exclusieve uitstraling? Bepaal de prijs van een hoofdgerecht. (in euro's)",
            Categorie = VraagCategorie.Marketing,
            RondeNummer = 3,
            Beslissing = Beslissing.Menuprijs,
            Min = 8m,
            Max = 60m
        },

        // Duurzaamheid
        new Vraag
        {
            Tekst = "Je wilt een officieel duurzaamheidskeurmerk halen, maar de eisen zijn streng en kosten veel geld. Hoeveel euro trek je hiervoor uit?",
            Categorie = VraagCategorie.Duurzaamheid,
            RondeNummer = 3,
            Beslissing = Beslissing.Duurzaamheidsbudget,
            Min = 0m,
            Max = 4000m
        },

        // Duurzaamheid
        new Vraag
        {
            Tekst = "Je kunt overstappen op biologische ingrediënten. Koop je te weinig in, dan moet je gasten teleurstellen. Hoeveel euro reserveer je voor de inkoop?",
            Categorie = VraagCategorie.Duurzaamheid,
            RondeNummer = 3,
            Beslissing = Beslissing.Inkoopbudget,
            Min = 250m,
            Max = 7500m
        }
    };
}
    public static async Task SeedRonde3(GameFlowDb db)
    {
        //controleren voor ronde 3 vragen of die er zijn
        if (await db.vragen.AnyAsync(v => v.RondeNummer == 3))
        {
            return;
        }
        await db.vragen.AddRangeAsync(MaakRonde3());
        await db.SaveChangesAsync();
    }
    public static List<Vraag> MaakRonde4()
{
    return new List<Vraag>
    {
        // Financieel
        new Vraag
        {
            Tekst = "Voor het laatste stadsweekend kun je je keuken grondig vernieuwen. Hoeveel euro investeer je, en hoeveel geld wil je in kas houden voor de eindstand?",
            Categorie = VraagCategorie.Financieel,
            RondeNummer = 4,
            Beslissing = Beslissing.Investering,
            Min = 0m,
            Max = 15000m
        },
        new Vraag
        {
            Tekst = "Op de slotavond komen veel groepen tegelijk eten. Extra personeel helpt om gasten sneller te bedienen, maar verhoogt je loonkosten. Hoeveel medewerkers plan je per dienst in?",
            Categorie = VraagCategorie.Financieel,
            RondeNummer = 4,
            Beslissing = Beslissing.Personeel,
            Min = 1m,
            Max = 25m
        },

        // Marketing
        new Vraag
        {
            Tekst = "De stad deelt een restaurantgids uit voor het slotweekend. Je kunt extra zichtbaarheid inkopen om nog één keer meer gasten te bereiken. Hoeveel euro besteed je aan marketing?",
            Categorie = VraagCategorie.Marketing,
            RondeNummer = 4,
            Beslissing = Beslissing.Marketingbudget,
            Min = 0m,
            Max = 4000m
        },
        new Vraag
        {
            Tekst = "Voor het slotweekend bied je een speciaal hoofdgerecht aan. Met een lage prijs bereik je meer gasten, terwijl een hoge prijs per verkocht gerecht meer oplevert. Welke prijs kies je?",
            Categorie = VraagCategorie.Marketing,
            RondeNummer = 4,
            Beslissing = Beslissing.Menuprijs,
            Min = 8m,
            Max = 60m
        },

        // Duurzaamheid
        new Vraag
        {
            Tekst = "Je kunt op de slotavond voedseloverschotten doneren en herbruikbare verpakkingen inzetten. Hoeveel euro reserveer je voor duurzaamheid in deze laatste ronde?",
            Categorie = VraagCategorie.Duurzaamheid,
            RondeNummer = 4,
            Beslissing = Beslissing.Duurzaamheidsbudget,
            Min = 0m,
            Max = 6000m
        },
        new Vraag
        {
            Tekst = "Voor het slotmenu verwacht je veel bestellingen. Koop je te weinig in, dan moet je gasten teleurstellen. Koop je te veel in, dan houd je na afloop voorraad over. Hoeveel euro reserveer je voor de inkoop?",
            Categorie = VraagCategorie.Duurzaamheid,
            RondeNummer = 4,
            Beslissing = Beslissing.Inkoopbudget,
            Min = 250m,
            Max = 10000m
        }
    };
}

public static async Task SeedRonde4(GameFlowDb db)
{
    if (await db.vragen.AnyAsync(v => v.RondeNummer == 4))
    {
        return;
    }

    await db.vragen.AddRangeAsync(MaakRonde4());
    await db.SaveChangesAsync();
}
}
