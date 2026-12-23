public interface IVraagStore
{
    Task<List<Vraag>> GetVragenVanRondeAsync(int rondeNummer);
}