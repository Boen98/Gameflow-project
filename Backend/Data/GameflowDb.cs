using System.Text.Json;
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
    public DbSet<TeamSpel> TeamSpellen { get; set; } = null!;
    public DbSet<TeamRondeResultaat> TeamRondeResultaten { get; set; } = null!;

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

        modelBuilder.Entity<Ronde>().Property(r => r.Eventfactor).HasPrecision(3, 2).HasDefaultValue(1m);

        modelBuilder.Entity<TeamSpel>(spel =>
        {
            spel.HasKey(s => s.TeamId);
            spel.HasOne<Team>().WithOne().HasForeignKey<TeamSpel>(s => s.TeamId);
        });

        modelBuilder.Entity<TeamRondeResultaat>(resultaat =>
        {
            // De samengestelde sleutel voorkomt dubbele indieningen door teamgenoten.
            resultaat.HasKey(r => new { r.TeamId, r.Nummer });
            resultaat.HasOne<TeamSpel>().WithMany(s => s.Resultaten).HasForeignKey(r => r.TeamId);
            resultaat.Property(r => r.Omzet).HasPrecision(18, 2);
            resultaat.Property(r => r.Kosten).HasPrecision(18, 2);
            resultaat.Property(r => r.Kas).HasPrecision(18, 2);
            resultaat.Property(r => r.Klanttevredenheid).HasPrecision(4, 1);
            resultaat.Property(r => r.Personeelstevredenheid).HasPrecision(28, 24);
            resultaat.Property(r => r.Marketingbereik).HasPrecision(18, 2);
            resultaat.Property(r => r.Reputatie).HasPrecision(28, 24);
            // Eerdere uitslagen hebben geen opgeslagen keuzes en blijven leesbaar.
            resultaat.Property(r => r.Keuzes).HasColumnName("KeuzesJson").HasConversion(
                keuzes => JsonSerializer.Serialize(keuzes, (JsonSerializerOptions?)null),
                json => JsonSerializer.Deserialize<SpelKeuzes>(json, (JsonSerializerOptions?)null));
        });
    }
}
