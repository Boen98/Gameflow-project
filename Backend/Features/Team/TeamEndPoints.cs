public static class TeamEndpoints
{
    public static RouteGroupBuilder MapTeamEndpoints(this IEndpointRouteBuilder app)
    {
        var teams = app.MapGroup("/teams");
        
        teams.MapGetTeamEndpoint();
        teams.MapGetTeamsEndpoint();
        teams.MapDeleteTeamEndpoint();
        teams.MapJoinTeamEndpoint();
        teams.MapPostStartsituatieEndpoint();
        teams.MapGetTeamRondeEndpoint();
        teams.MapPostTeamToevoegenEndpoint();
        teams.MapDeleteLidEndpoint();
        teams.MapLidToevoegenEndpoint();
        teams.MapLeaveTeamEndpoint();
        teams.MapPostTeamAntwoordenEndpoint();
        teams.MapGetTeamAntwoordenEndpoint();
        teams.MapPostTeamRondeAfrondenEndpoint();
        teams.MapWijzigTeamnaamEndpoint();
        teams.MapWijzigLidnaamEndpoint();
        teams.MapPutTeamEndpoint();
        teams.MapGetRondeResultaatEndpoint();
        
        return teams;
    }
}