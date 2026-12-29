
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

public static class TeamRondeLock
{
    public static async Task<bool> VergrendelAsync(
        GameFlowDb db,
        int teamId,
        int rondeId)
    {
        var transactie = db.Database.CurrentTransaction;

        if (transactie is null)
        {
            throw new InvalidOperationException(
                "Er moet eerst een database-transactie gestart worden."
            );
        }

        // Iedere combinatie van team en ronde krijgt dezelfde lock.
        var lockNaam = $"TeamRonde_{teamId}_{rondeId}";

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
