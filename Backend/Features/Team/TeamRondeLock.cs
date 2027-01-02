
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

public static class TeamRondeLock
{
    public static Task<bool> VergrendelAsync(GameFlowDb db, int teamId, int rondeId) =>
        VergrendelAsync(db, $"TeamRonde_{teamId}_{rondeId}");

    public static Task<bool> VergrendelAfsluitingAsync(GameFlowDb db, int rondeId) =>
        VergrendelAsync(db, $"RondeAfsluiten_{rondeId}");

    private static async Task<bool> VergrendelAsync(GameFlowDb db, string lockNaam)
    {
        var transactie = db.Database.CurrentTransaction;

        if (transactie is null)
        {
            throw new InvalidOperationException(
                "Er moet eerst een database-transactie gestart worden."
            );
        }

        var connection = db.Database.GetDbConnection();

        await using var command = connection.CreateCommand();

        command.Transaction = transactie.GetDbTransaction();

        command.CommandText = """
            DECLARE @result int;

            EXEC @result = sp_getapplock
                @Resource = @LockNaam,
                @LockMode = 'Exclusive',
                @LockOwner = 'Transaction',
                @LockTimeout = 15000;

            SELECT @result;
            """;

        var parameter = command.CreateParameter();
        parameter.ParameterName = "@LockNaam";
        parameter.Value = lockNaam;

        command.Parameters.Add(parameter);

        var resultaat = await command.ExecuteScalarAsync();

        return resultaat is not null &&
               Convert.ToInt32(resultaat) >= 0;
    }
}
