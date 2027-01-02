using Microsoft.EntityFrameworkCore;

public static class PostStartGameSessieHandler
{
    public static async Task<IResult> Handle(
        int id,
        IGameSessieStore store)
    {
        var gamesessie = await store.GetGameSessie(id);

        if (gamesessie == null)
        {
            return Results.NotFound();
        }

        if (gamesessie.GameStatus == "gestart")
        {
            return Results.Conflict("Game sessie is al gestart");
        }

        try
        {
            await store.StartGameSessie(gamesessie);
        }
        catch (DbUpdateConcurrencyException)
        {
            // De gamesessie is ondertussen verwijderd.
            return Results.NotFound();
        }

        return Results.Ok();
    }
}