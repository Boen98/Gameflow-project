public record PutTeamRequest(string Naam, List<PutTeamRequest.Lid> Leden)
{
    public record Lid(int Id, string Naam);
}