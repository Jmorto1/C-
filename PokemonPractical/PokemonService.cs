public class PokemonService
{
    private PokemonRepository _repository = new();
    public void RegisterPokemon(string name)
    {
        var pokemon = new Pokemon(name);
        _repository.add(pokemon);

    }
    public void Train(string name, int amount)
    {
        var pokemon = _repository.GetByName(name);
        pokemon?.GainExperience(amount);
    }
    public List<Pokemon> GetPokemons()
    {
        return _repository.GetAll();
    }
}