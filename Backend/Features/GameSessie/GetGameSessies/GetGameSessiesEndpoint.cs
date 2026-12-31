public static class GetGameSessiesEndpoint
{
     public static RouteHandlerBuilder MapGetGameSessiesEndpoint (this RouteGroupBuilder group)
    {
        return group.MapGet("", GetGameSessiesHandler.Handle).RequireAuthorization("canManageGameSessions");
    }
}
