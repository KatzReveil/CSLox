namespace CraftingInterpreters.CSLox;

public class LoxInstance
{
    private readonly LoxClass klass;
    private readonly Dictionary<string, object?> fields = new();

    public LoxInstance(LoxClass klass) { this.klass = klass; }

    public object? Get(Token name)
    {
        if (fields.TryGetValue(name.Lexeme, out var value))
            return value;
        LoxFunction? method = klass.FindMethod(name.Lexeme);
        if (method != null) return method.Bind(this);
        throw new RuntimeError(name, $"Undefined property '{name.Lexeme}'.");
    }

    public void Set(Token name, object? value) => fields[name.Lexeme] = value;

    public override string ToString() => $"{klass.Name} instance";
}