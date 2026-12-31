using Microsoft.EntityFrameworkCore;
using Xunit;

public class TeambeheerTests
{
    private static GameFlowDb MaakDb()
    {
        var options = new DbContextOptionsBuilder<GameFlowDb>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new GameFlowDb(options);
    }

    private static Team MaakTeam(int id, params TeamLid[] leden)
    {
        return new Team
        {
            Id = id,
            GameSessieId = 1,
            Teamnaam = $"Team {id}",
            Leden = leden.ToList()
        };
    }

    [Fact]
    public async Task AddLid_TeamBestaat_VoegtLidToe()
    {
        using var db = MaakDb();
        db.teams.Add(MaakTeam(1, new TeamLid { Id = 1, Naam = "Naam 1", TeamId = 1 }));
        await db.SaveChangesAsync();

        var lid = await new EfTeamStore(db).AddLid(1);

        Assert.NotNull(lid);
        Assert.Equal(1, lid!.TeamId);
        Assert.Equal(2, db.teams.Include(t => t.Leden).First().Leden.Count);
    }

    [Fact]
    public async Task AddLid_TeamBestaatNiet_GeeftNull()
    {
        using var db = MaakDb();

        Assert.Null(await new EfTeamStore(db).AddLid(99));
    }

    [Fact]
    public async Task WijzigTeamnaam_SlaatNaamOp_EnOnbekendTeamGeeftFalse()
    {
        using var db = MaakDb();
        db.teams.Add(MaakTeam(1));
        await db.SaveChangesAsync();
        var store = new EfTeamStore(db);

        Assert.True(await store.WijzigTeamnaamAsync(1, "Nieuw"));
        Assert.Equal("Nieuw", db.teams.First().Teamnaam);
        Assert.False(await store.WijzigTeamnaamAsync(99, "Nieuw"));
    }

    [Fact]
    public async Task WijzigLidnaam_LidVanAnderTeam_GeeftFalseEnVeranderNiets()
    {
        using var db = MaakDb();
        db.teams.Add(MaakTeam(1, new TeamLid { Id = 1, Naam = "Oud", TeamId = 1 }));
        db.teams.Add(MaakTeam(2));
        await db.SaveChangesAsync();

        var gelukt = await new EfTeamStore(db).WijzigLidnaamAsync(2, 1, "Nieuw");

        Assert.False(gelukt);
        Assert.Equal("Oud", db.teams.Include(t => t.Leden).First(t => t.Id == 1).Leden.Single().Naam);
    }
}