namespace CraftingInterpreters.CSLox;

public class LoxClass : LoxCallable
{
    public readonly string Name;
    public readonly LoxClass? Superclass;
    private readonly Dictionary<string, LoxFunction> methods;

    public LoxClass(string name, LoxClass? superclass, Dictionary<string, LoxFunction> methods)
    {
        Name = name;
        Superclass = superclass;
        this.methods = methods;
    }

    public LoxFunction? FindMethod(string name)
    {
        if (methods.TryGetValue(name, out var method))
            return method;
        if (Superclass != null)
            return Superclass.FindMethod(name);
        return null;
    }

    public int Arity()
    {
        LoxFunction? initializer = FindMethod("init");
        return initializer?.Arity() ?? 0;
    }

    public object? Call(Interpreter interpreter, List<object?> arguments)
    {
        LoxInstance instance = new(this);
        LoxFunction? initializer = FindMethod("init");
        initializer?.Bind(instance).Call(interpreter, arguments);
        return instance;
    }

    public override string ToString() => Name;
}