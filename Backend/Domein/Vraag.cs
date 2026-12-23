public class Vraag
{
    public int Id { get; set; }

    public string Tekst { get; set; } = "";

    public VraagCategorie Categorie { get; set; }

    public int RondeNummer { get; set; }

    public Beslissing Beslissing { get; set; }

    public decimal Min { get; set; }

    public decimal Max { get; set; }
}