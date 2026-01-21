using System.Xml.Linq;

public class PokemonLogService
{
    private readonly List<PokemonLogEntry> _logs = new();
    public void Save(string name, int gainedAmount)
    {
        _logs.Add(new PokemonLogEntry(name, gainedAmount, DateTime.Now));
    }
    public List<PokemonLogEntry> GetAll()
    {
        return _logs;
    }
}