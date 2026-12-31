using Microsoft.EntityFrameworkCore;

public class EfVraagStore : IVraagStore
{
    private readonly GameFlowDb _db;

    public EfVraagStore(GameFlowDb db)
    {
        _db = db;
    }

    public async Task<List<Vraag>> GetVragenVanRondeAsync(int rondeNummer)
    {
        return await _db.vragen
            .Where(v => v.RondeNummer == rondeNummer)
            .OrderBy(v => v.Id)
            .ToListAsync();
    }
}