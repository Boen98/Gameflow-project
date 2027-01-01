using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class GameFlowDb : IdentityDbContext<User>
{
    public GameFlowDb(DbContextOptions options) : base(options)
    {
        
    }
    public DbSet<GameSessie> gameSessies {get; set;}
    public DbSet<Team> teams {get; set;} = null!;
    public DbSet<Ronde> rondes { get; set; } = null!;
    public DbSet<Restauranttype> Restauranttypes { get; set; } = null!;
    public DbSet<Vraag> vragen { get; set; } = null!;
    public DbSet<TeamAntwoord> teamAntwoorden { get; set; } = null!;
    public DbSet<TeamRondeVoortgang> teamRondeVoortgangen { get; set; } = null!;
    public DbSet<Ronderesultaat> ronderesultaten { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        //veiligheid check dat in de databse een team wordt altijd aangemaakt dus teamcode nooit null, hasmaxlength zodat hij niet meer opslag neemt
         modelBuilder.Entity<Team>().Property(team => team.Teamcode).IsRequired().HasMaxLength(4);

        //zorgen dat teamcode uniek is binnen gamesessies niet hetzelfde is, ipv alle game sessies
         modelBuilder.Entity<Team>().HasIndex(team => new { team.GameSessieId,team.Teamcode}).IsUnique();
         
         //zorgen dat rondes gekoppeld zijn aan een gamesessie, en dat de foreign key in de ronde tabel wordt gezet
         modelBuilder.Entity<GameSessie>() .HasMany(g => g.Rondes) .WithOne() .HasForeignKey(r => r.GameSessieId);

         //zorgen dat rondes uniek zijn binnen een gamesessie, dus niet hetzelfde ronde nummer in dezelfde gamesessie
         modelBuilder.Entity<Ronde>() .HasIndex(r => new { r.GameSessieId, r.Nummer }) .IsUnique();

         modelBuilder.Entity<Restauranttype>().Property(r => r.Startbudget).HasPrecision(10, 2);
         modelBuilder.Entity<Restauranttype>().Property(r => r.StartTevredenheid).HasPrecision(5, 2);
         modelBuilder.Entity<Restauranttype>().Property(r => r.StartDuurzaamheid).HasPrecision(5, 2);
         modelBuilder.Entity<Restauranttype>().Property(r => r.Prijs).HasPrecision(10, 2);
         modelBuilder.Entity<Restauranttype>().Property(r => r.Inkoopprijs).HasPrecision(10, 2);
         modelBuilder.Entity<Restauranttype>().Property(r => r.VasteKosten).HasPrecision(10, 2);

         //zorgen dat vragen gekoppeld zijn aan een ronde, en dat de foreign key in de vraag tabel wordt gezet
         modelBuilder.Entity<Vraag>() .Property(v => v.Min) .HasPrecision(18, 2);
         modelBuilder.Entity<Vraag>() .Property(v => v.Max)  .HasPrecision(18, 2);

         // Een team kan per vraag maar één antwoord hebben.
         modelBuilder.Entity<TeamAntwoord>().HasIndex(a => new { a.TeamId, a.VraagId })
            .IsUnique();

         // De gekozen waarde wordt opgeslagen met twee decimalen.
         modelBuilder.Entity<TeamAntwoord>().Property(a => a.Waarde).HasPrecision(18, 2);

         // Koppel het antwoord aan het team.
         modelBuilder.Entity<TeamAntwoord>().HasOne<Team>().WithMany().HasForeignKey(a => a.TeamId).OnDelete(DeleteBehavior.Cascade);

         // Koppel het antwoord aan de vraag.
         modelBuilder.Entity<TeamAntwoord>().HasOne<Vraag>().WithMany().HasForeignKey(a => a.VraagId).OnDelete(DeleteBehavior.Restrict);
         // Een team kan per ronde maar één voortgangsregistratie hebben.
         modelBuilder.Entity<TeamRondeVoortgang>().HasIndex(v => new { v.TeamId, v.RondeId }).IsUnique();

         // Koppel de voortgang aan het team.
         modelBuilder.Entity<TeamRondeVoortgang>().HasOne<Team>().WithMany().HasForeignKey(v => v.TeamId).OnDelete(DeleteBehavior.Cascade);

         // Koppel de voortgang aan de ronde.
         modelBuilder.Entity<TeamRondeVoortgang>().HasOne<Ronde>().WithMany().HasForeignKey(v => v.RondeId).OnDelete(DeleteBehavior.Restrict);

         // De een-op-een-koppeling dwingt maximaal één resultaat per team en ronde af.
         modelBuilder.Entity<Ronderesultaat>(resultaat =>
         {
            resultaat.HasOne(r => r.RondeVoortgang).WithOne()
                .HasForeignKey<Ronderesultaat>(r => r.RondeVoortgangId);
            resultaat.HasOne<Restauranttype>().WithMany()
                .HasForeignKey(r => r.RestauranttypeId).OnDelete(DeleteBehavior.Restrict);
            resultaat.Property(r => r.Omzet).HasPrecision(18, 2);
            resultaat.Property(r => r.Kosten).HasPrecision(18, 2);
            resultaat.Property(r => r.Winst).HasPrecision(18, 2);
            resultaat.Property(r => r.Cash).HasPrecision(18, 2);
            resultaat.Property(r => r.Klanttevredenheid).HasPrecision(5, 2);
            resultaat.Property(r => r.Duurzaamheid).HasPrecision(7, 4);
            resultaat.Property(r => r.Bezetting).HasPrecision(18, 12);
            resultaat.Property(r => r.Score).HasPrecision(18, 12);
         });
           
    }
}
