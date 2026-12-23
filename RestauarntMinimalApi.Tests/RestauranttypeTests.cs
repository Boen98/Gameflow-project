using Microsoft.AspNetCore.Http.HttpResults;
using Xunit;

public class RestauranttypeTests
{
    private class FakeRestauranttypeStore : IRestauranttypeStore
    {
        public List<Restauranttype> RestauranttypesOmTerugTeGeven { get; set; } = new List<Restauranttype>();

        public Task<List<Restauranttype>> GetRestauranttypes() => Task.FromResult(RestauranttypesOmTerugTeGeven);
    }

    [Fact]
    public async Task GeeftAlleRestauranttypesMetStartwaardenTerug()
    {
        var fakeStore = new FakeRestauranttypeStore
        {
            RestauranttypesOmTerugTeGeven = new List<Restauranttype>
            {
                new Restauranttype { Id = 1, Naam = "Bistro", Startbudget = 2000, Capaciteit = 20, Vraag = 60 },
                new Restauranttype { Id = 2, Naam = "Foodtruck", Startbudget = 2000, Capaciteit = 22, Vraag = 65 }
            }
        };

        var resultaat = await GetRestauranttypesHandler.Handle(fakeStore);

        var ok = Assert.IsType<Ok<List<RestauranttypeDTO>>>(resultaat);
        Assert.Equal(2, ok.Value!.Count);
        Assert.Equal("Bistro", ok.Value[0].Naam);
        Assert.Equal(22, ok.Value[1].Capaciteit);
    }
}
