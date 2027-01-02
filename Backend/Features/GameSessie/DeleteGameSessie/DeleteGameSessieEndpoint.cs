public static class DeleteGameSessieEndpoint
{
    public static RouteHandlerBuilder MapDeleteGameSessieEndpoint(
        this RouteGroupBuilder group)
    {
        return group.MapDelete(
            "/{id:int}",
            DeleteGameSessieHandler.Handle
        ).RequireAuthorization("canManageGameSessions");
    }
}