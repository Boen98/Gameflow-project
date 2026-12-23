public static class GetRestauranttypesHandler
{
    public static async Task<IResult> Handle(IRestauranttypeStore store)
    {
        var restauranttypes = await store.GetRestauranttypes();

        var response = restauranttypes
            .Select(restauranttype => new RestauranttypeDTO(
                restauranttype.Id,
                restauranttype.Naam,
                restauranttype.Beschrijving,
                restauranttype.Startbudget,
                restauranttype.Capaciteit,
                restauranttype.StartTevredenheid,
                restauranttype.StartDuurzaamheid,
                restauranttype.Vraag,
                restauranttype.Prijs,
                restauranttype.Inkoopprijs,
                restauranttype.VasteKosten))
            .ToList();

        return Results.Ok(response);
    }
}
