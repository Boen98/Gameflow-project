public class TeamRondeVoortgang
{
    public int Id { get; set; }

    public int TeamId { get; set; }

    public int RondeId { get; set; }

    public bool IsAfgerond { get; set; } = false;

    public DateTime? AfgerondOp { get; set; }
}