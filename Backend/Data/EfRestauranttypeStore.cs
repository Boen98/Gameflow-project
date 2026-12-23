using Microsoft.EntityFrameworkCore;

public class EfRestauranttypeStore : IRestauranttypeStore
{
    private readonly GameFlowDb _db;

    public EfRestauranttypeStore(GameFlowDb db)
    {
        _db = db;
    }

    public async Task<List<Restauranttype>> GetRestauranttypes()
    {
        return await _db.Restauranttypes.OrderBy(restauranttype => restauranttype.Id).ToListAsync();
    }
}
