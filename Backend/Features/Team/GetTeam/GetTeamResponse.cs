public record GetTeamResponse(
    int Id,
    string Teamcode,
    string Teamnaam,
    string Afbeelding,
    string Alt,
    List<TeamLid> Leden,
    int GameSessieId,
    int? RestauranttypeId,
    DateTime? StartsituatieDeadline,
    string GameStatus,
    int AantalIngesteldeRondes
);