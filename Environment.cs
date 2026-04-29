namespace CraftingInterpreters.CSLox;

public class Environment
{
    private readonly Environment? enclosing;
    private readonly Dictionary<string, object?> values = new();

    public Environment() => enclosing = null;
    public Environment(Environment enclosing) => this.enclosing = enclosing;

    public void Define(string name, object? value) => values[name] = value;

    public object? Get(Token name)
    {
        if (values.TryGetValue(name.Lexeme, out var value))
            return value;
        if (enclosing != null)
            return enclosing.Get(name);
        throw new RuntimeError(name, $"Undefined variable '{name.Lexeme}'.");
    }

    public void Assign(Token name, object? value)
    {
        if (values.ContainsKey(name.Lexeme))
        {
            values[name.Lexeme] = value;
            return;
        }
        if (enclosing != null)
        {
            enclosing.Assign(name, value);
            return;
        }
        throw new RuntimeError(name, $"Undefined variable '{name.Lexeme}'.");
    }

    public object? GetAt(int distance, string name)
    {
        Environment environment = this;
        for (int i = 0; i < distance; i++)
            environment = environment.enclosing!;
        return environment.values[name];
    }

    public void AssignAt(int distance, Token name, object? value)
    {
        Environment environment = this;
        for (int i = 0; i < distance; i++)
            environment = environment.enclosing!;
        environment.values[name.Lexeme] = value;
    }

    public Environment Ancestor(int distance)
    {
        Environment environment = this;
        for (int i = 0; i < distance; i++)
            environment = environment.enclosing!;
        return environment;
    }
}