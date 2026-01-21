using Microsoft.VisualBasic;

public class PokemonRepository
{
    private List<Pokemon> _pokemons = new();
    public void add(Pokemon pokemon)
    {
        _pokemons.Add(pokemon);
    }
    public Pokemon? GetByName(string name)
    {
        return _pokemons.Find(p => p.Name == name);
    }
    public List<Pokemon> GetAll()
    {
        return _pokemons;
    }

}