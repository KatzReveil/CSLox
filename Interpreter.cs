namespace CraftingInterpreters.CSLox;

using System;
using System.Collections.Generic;

public class Interpreter : Expr.IVisitor<object?>, Stmt.IVisitor<object?>
{
    public readonly Environment globals = new();
    private Environment environment;
    private readonly Dictionary<Expr, int> locals = new();

    public Interpreter()
    {
        environment = globals;
        globals.Define("clock", new ClockCallable());
    }

    public void Interpret(List<Stmt> statements)
    {
        try
        {
            foreach (var statement in statements)
                Execute(statement);
        }
        catch (RuntimeError error)
        {
            Lox.RuntimeError(error);
        }
    }

    private void Execute(Stmt stmt) => stmt.Accept(this);

    public void Resolve(Expr expr, int depth) => locals[expr] = depth;

    private object? Evaluate(Expr expr) => expr.Accept(this);

    // === Expression Visitors ===

    public object? VisitAssignExpr(Expr.Assign expr)
    {
        object? value = Evaluate(expr.Value);
        if (locals.TryGetValue(expr, out int distance))
            environment.AssignAt(distance, expr.Name, value);
        else
            globals.Assign(expr.Name, value);
        return value;
    }

    public object? VisitBinaryExpr(Expr.Binary expr)
    {
        object? left = Evaluate(expr.Left);
        object? right = Evaluate(expr.Right);

        switch (expr.Operator.Type)
        {
            case TokenType.Minus:
                CheckNumberOperands(expr.Operator, left, right);
                return (double)left! - (double)right!;
            case TokenType.Slash:
                CheckNumberOperands(expr.Operator, left, right);
                if ((double)right! == 0) throw new RuntimeError(expr.Operator, "Division by zero.");
                return (double)left! / (double)right!;
            case TokenType.Star:
                CheckNumberOperands(expr.Operator, left, right);
                return (double)left! * (double)right!;
            case TokenType.Plus:
                if (left is string lstr && right is string rstr) return lstr + rstr;
                if (left is double lnum && right is double rnum) return lnum + rnum;
                if (left is string ls && right is double rd) return ls + rd.ToString();
                if (left is double ld && right is string rs) return ld.ToString() + rs;
                throw new RuntimeError(expr.Operator, "Operands must be two numbers or two strings.");
            case TokenType.Greater:
                CheckNumberOperands(expr.Operator, left, right);
                return (double)left! > (double)right!;
            case TokenType.Greater_Equal:
                CheckNumberOperands(expr.Operator, left, right);
                return (double)left! >= (double)right!;
            case TokenType.Less:
                CheckNumberOperands(expr.Operator, left, right);
                return (double)left! < (double)right!;
            case TokenType.Less_Equal:
                CheckNumberOperands(expr.Operator, left, right);
                return (double)left! <= (double)right!;
            case TokenType.NotEqual: return !IsEqual(left, right);
            case TokenType.Equal_Equal: return IsEqual(left, right);
        }
        return null;
    }

    public object? VisitCallExpr(Expr.Call expr)
    {
        object? callee = Evaluate(expr.Callee);
        List<object?> arguments = new();
        foreach (var argument in expr.Arguments)
            arguments.Add(Evaluate(argument));

        if (callee is not LoxCallable function)
            throw new RuntimeError(expr.Paren, "Can only call functions and classes.");

        if (arguments.Count != function.Arity())
            throw new RuntimeError(expr.Paren, $"Expected {function.Arity()} arguments but got {arguments.Count}.");

        return function.Call(this, arguments);
    }

    public object? VisitGetExpr(Expr.Get expr)
    {
        object? obj = Evaluate(expr.Object);
        if (obj is LoxInstance instance)
            return instance.Get(expr.Name);
        throw new RuntimeError(expr.Name, "Only instances have properties.");
    }

    public object? VisitGroupingExpr(Expr.Grouping expr) => Evaluate(expr.Expression);

    public object? VisitLiteralExpr(Expr.Literal expr) => expr.Value;

    public object? VisitLogicalExpr(Expr.Logical expr)
    {
        object? left = Evaluate(expr.Left);
        if (expr.Operator.Type == TokenType.Or)
        {
            if (IsTruthy(left)) return left;
        }
        else
        {
            if (!IsTruthy(left)) return left;
        }
        return Evaluate(expr.Right);
    }

    public object? VisitSetExpr(Expr.Set expr)
    {
        object? obj = Evaluate(expr.Object);
        if (obj is not LoxInstance instance)
            throw new RuntimeError(expr.Name, "Only instances have fields.");
        object? value = Evaluate(expr.Value);
        instance.Set(expr.Name, value);
        return value;
    }

    public object? VisitSuperExpr(Expr.Super expr)
    {
        int distance = locals[expr];
        LoxClass superclass = (LoxClass)environment.GetAt(distance, "super")!;
        LoxInstance instance = (LoxInstance)environment.GetAt(distance - 1, "this")!;
        LoxFunction? method = superclass.FindMethod(expr.Method.Lexeme);
        if (method == null)
            throw new RuntimeError(expr.Method, $"Undefined property '{expr.Method.Lexeme}'.");
        return method.Bind(instance);
    }

    public object? VisitThisExpr(Expr.This expr) => LookUpVariable(expr.Keyword, expr);

    public object? VisitUnaryExpr(Expr.Unary expr)
    {
        object? right = Evaluate(expr.Right);
        switch (expr.Operator.Type)
        {
            case TokenType.Not: return !IsTruthy(right);
            case TokenType.Minus:
                CheckNumberOperand(expr.Operator, right);
                return -(double)right!;
        }
        return null;
    }

    public object? VisitVariableExpr(Expr.Variable expr) => LookUpVariable(expr.Name, expr);

    private object? LookUpVariable(Token name, Expr expr)
    {
        if (locals.TryGetValue(expr, out int distance))
            return environment.GetAt(distance, name.Lexeme);
        else
            return globals.Get(name);
    }

    // === Statement Visitors ===

    public object? VisitBlockStmt(Stmt.Block stmt)
    {
        ExecuteBlock(stmt.Statements, new Environment(environment));
        return null;
    }

    public object? VisitClassStmt(Stmt.Class stmt)
    {
        object? superclass = null;
        if (stmt.Superclass != null)
        {
            superclass = Evaluate(stmt.Superclass);
            if (superclass is not LoxClass)
                throw new RuntimeError(stmt.Superclass.Name, "Superclass must be a class.");
        }

        environment.Define(stmt.Name.Lexeme, null);

        if (stmt.Superclass != null)
        {
            environment = new Environment(environment);
            environment.Define("super", superclass);
        }

        Dictionary<string, LoxFunction> methods = new();
        foreach (var method in stmt.Methods)
        {
            LoxFunction function = new LoxFunction(method, environment, method.Name.Lexeme.Equals("init"));
            methods[method.Name.Lexeme] = function;
        }

        LoxClass klass = new LoxClass(stmt.Name.Lexeme, (LoxClass?)superclass, methods);

        if (superclass != null)
            environment = environment.Ancestor(1);

        environment.Assign(stmt.Name, klass);
        return null;
    }

    public object? VisitExpressionStmt(Stmt.Expression stmt) { Evaluate(stmt.Expr); return null; }

    public object? VisitFunctionStmt(Stmt.Function stmt)
    {
        LoxFunction function = new LoxFunction(stmt, environment, false);
        environment.Define(stmt.Name.Lexeme, function);
        return null;
    }

    public object? VisitIfStmt(Stmt.If stmt)
    {
        if (IsTruthy(Evaluate(stmt.Condition)))
            Execute(stmt.ThenBranch);
        else if (stmt.ElseBranch != null)
            Execute(stmt.ElseBranch);
        return null;
    }

    public object? VisitPrintStmt(Stmt.Print stmt)
    {
        object? value = Evaluate(stmt.Expr);
        Console.WriteLine(Stringify(value));
        return null;
    }

    public object? VisitReturnStmt(Stmt.Return stmt)
    {
        object? value = null;
        if (stmt.Value != null) value = Evaluate(stmt.Value);
        throw new Return(value);
    }

    public object? VisitVarStmt(Stmt.Let stmt)
    {
        object? value = null;
        if (stmt.Initializer != null)
            value = Evaluate(stmt.Initializer);
        environment.Define(stmt.Name.Lexeme, value);
        return null;
    }

    public object? VisitWhileStmt(Stmt.While stmt)
    {
        while (IsTruthy(Evaluate(stmt.Condition)))
            Execute(stmt.Body);
        return null;
    }

    public void ExecuteBlock(List<Stmt> statements, Environment blockEnv)
    {
        Environment previous = environment;
        try
        {
            environment = blockEnv;
            foreach (var statement in statements)
                Execute(statement);
        }
        finally
        {
            environment = previous;
        }
    }

    // === Helpers ===

    private static bool IsTruthy(object? value)
    {
        if (value == null) return false;
        if (value is bool b) return b;
        return true;
    }

    private static bool IsEqual(object? a, object? b)
    {
        if (a == null && b == null) return true;
        if (a == null) return false;
        return a.Equals(b);
    }

    private static void CheckNumberOperand(Token op, object? operand)
    {
        if (operand is double) return;
        throw new RuntimeError(op, "Operand must be a number.");
    }

    private static void CheckNumberOperands(Token op, object? left, object? right)
    {
        if (left is double && right is double) return;
        throw new RuntimeError(op, "Operands must be numbers.");
    }

    private static string Stringify(object? value)
    {
        if (value == null) return "nil";
        if (value is double d)
        {
            string text = d.ToString();
            if (text.EndsWith(".0"))
                text = text[..^2];
            return text;
        }
        return value.ToString()!;
    }
}