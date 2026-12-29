public class TeamAntwoordenDTO
{
    public List<TeamAntwoordItemDTO> Antwoorden { get; set; } = new();
}

public class TeamAntwoordItemDTO
{
    public int VraagId { get; set; }

    public decimal? Waarde { get; set; }
}