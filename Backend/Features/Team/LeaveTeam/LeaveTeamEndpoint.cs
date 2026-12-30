public static class LeaveTeamEndpoint
{
    public static RouteHandlerBuilder MapLeaveTeamEndpoint(
        this RouteGroupBuilder group)
    {
        return group.MapPost(
            "/{teamId:int}/leave",
            LeaveTeamHandler.Handle
        ).RequireAuthorization("IsPlayer");
    }
}