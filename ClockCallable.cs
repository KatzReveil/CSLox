namespace CraftingInterpreters.CSLox;

public class ClockCallable : LoxCallable
{
    public int Arity() => 0;

    public object? Call(Interpreter interpreter, List<object?> arguments)
    {
        return (DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds;
    }

    public override string ToString() => "<native fn>";
}