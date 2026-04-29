namespace CraftingInterpreters.CSLox;

using System;
using System.Collections.Generic;
using static TokenType;

public class Parser
{
    private class ParseError : Exception { }

    private readonly List<Token> tokens;
    private int current = 0;

    public Parser(List<Token> tokens) { this.tokens = tokens; }

    public List<Stmt> Parse()
    {
        List<Stmt> statements = new();
        while (!IsAtEnd())
            statements.Add(Declaration());
        return statements;
    }

    private Expr Expression() => Assignment();

    private Stmt Declaration()
    {
        try
        {
            if (Match(CLASS)) return ClassDeclaration();
            if (Match(FUN)) return Function("function");
            if (Match(Let)) return LetDeclaration();
            return Statement();
        }
        catch (ParseError)
        {
            Synchronize();
            return null!;
        }
    }

    private Stmt ClassDeclaration()
    {
        Token name = Consume(Identifier, "Expect class name.");

        Expr.Variable? superclass = null;
        if (Match(Less))
        {
            Consume(Identifier, "Expect superclass name.");
            superclass = new Expr.Variable(Previous());
        }

        Consume(Left_Brace, "Expect '{' before class body.");

        List<Stmt.Function> methods = new();
        while (!Check(Right_Brace) && !IsAtEnd())
            methods.Add(Function("method"));

        Consume(Right_Brace, "Expect '}' after class body.");
        return new Stmt.Class(name, superclass, methods);
    }

    private Stmt Statement()
    {
        if (Match(FOR)) return ForStatement();
        if (Match(If)) return IfStatement();
        if (Match(Print)) return PrintStatement();
        if (Match(RETURN)) return ReturnStatement();
        if (Match(WHILE)) return WhileStatement();
        if (Match(Left_Brace)) return new Stmt.Block(Block());
        return ExpressionStatement();
    }

    private Stmt ForStatement()
    {
        Consume(Left_Paren, "Expect '(' after 'for'.");

        Stmt? initializer = null;
        if (Match(Semicolon)) { }
        else if (Match(Let)) initializer = LetDeclaration();
        else initializer = ExpressionStatement();

        Expr? condition = null;
        if (!Check(Semicolon))
            condition = Expression();
        Consume(Semicolon, "Expect ';' after loop condition.");

        Expr? increment = null;
        if (!Check(Right_Paren))
            increment = Expression();
        Consume(Right_Paren, "Expect ')' after for clauses.");

        Stmt body = Statement();

        if (increment != null)
            body = new Stmt.Block(new List<Stmt> { body, new Stmt.Expression(increment) });
        condition ??= new Expr.Literal(true);
        body = new Stmt.While(condition, body);
        if (initializer != null)
            body = new Stmt.Block(new List<Stmt> { initializer, body });

        return body;
    }

    private Stmt IfStatement()
    {
        Consume(Left_Paren, "Expect '(' after 'if'.");
        Expr condition = Expression();
        Consume(Right_Paren, "Expect ')' after if condition.");

        Stmt thenBranch = Statement();
        Stmt? elseBranch = null;
        if (Match(ELSE))
            elseBranch = Statement();

        return new Stmt.If(condition, thenBranch, elseBranch);
    }

    private Stmt PrintStatement()
    {
        Expr value = Expression();
        Consume(Semicolon, "Expect ';' after value.");
        return new Stmt.Print(value);
    }

    private Stmt ReturnStatement()
    {
        Token keyword = Previous();
        Expr? value = null;
        if (!Check(Semicolon))
            value = Expression();
        Consume(Semicolon, "Expect ';' after return value.");
        return new Stmt.Return(keyword, value);
    }

    private Stmt LetDeclaration()
    {
        Token name = Consume(Identifier, "Expect variable name.");
        Expr? initializer = null;
        if (Match(Equal))
            initializer = Expression();
        Consume(Semicolon, "Expect ';' after variable declaration.");
        return new Stmt.Let(name, initializer);
    }

    private Stmt WhileStatement()
    {
        Consume(Left_Paren, "Expect '(' after 'while'.");
        Expr condition = Expression();
        Consume(Right_Paren, "Expect ')' after condition.");
        Stmt body = Statement();
        return new Stmt.While(condition, body);
    }

    private Stmt ExpressionStatement()
    {
        Expr expr = Expression();
        Consume(Semicolon, "Expect ';' after expression.");
        return new Stmt.Expression(expr);
    }

    private Stmt.Function Function(string kind)
    {
        Token name = Consume(Identifier, $"Expect {kind} name.");
        Consume(Left_Paren, $"Expect '(' after {kind} name.");

        List<Token> parameters = new();
        if (!Check(Right_Paren))
        {
            do
            {
                if (parameters.Count >= 255)
                    Error(Peek(), "Can't have more than 255 parameters.");
                parameters.Add(Consume(Identifier, "Expect parameter name."));
            } while (Match(Comma));
        }
        Consume(Right_Paren, "Expect ')' after parameters.");

        Consume(Left_Brace, $"Expect '{{' before {kind} body.");
        List<Stmt> body = Block();
        return new Stmt.Function(name, parameters, body);
    }

    private List<Stmt> Block()
    {
        List<Stmt> statements = new();
        while (!Check(Right_Brace) && !IsAtEnd())
            statements.Add(Declaration());
        Consume(Right_Brace, "Expect '}' after block.");
        return statements;
    }

    private Expr Assignment()
    {
        Expr expr = Or();
        if (Match(Equal))
        {
            Token equals = Previous();
            Expr value = Assignment();
            if (expr is Expr.Variable variable)
                return new Expr.Assign(variable.Name, value);
            else if (expr is Expr.Get get)
                return new Expr.Set(get.Object, get.Name, value);
            Error(equals, "Invalid assignment target.");
        }
        return expr;
    }

    private Expr Or()
    {
        Expr expr = And();
        while (Match(TokenType.Or))
            expr = new Expr.Logical(expr, Previous(), And());
        return expr;
    }

    private Expr And()
    {
        Expr expr = Equality();
        while (Match(TokenType.And))
            expr = new Expr.Logical(expr, Previous(), Equality());
        return expr;
    }

    private Expr Equality()
    {
        Expr expr = Comparison();
        while (Match(NotEqual, Equal_Equal))
            expr = new Expr.Binary(expr, Previous(), Comparison());
        return expr;
    }

    private Expr Comparison()
    {
        Expr expr = Term();
        while (Match(Greater, Greater_Equal, Less, Less_Equal))
            expr = new Expr.Binary(expr, Previous(), Term());
        return expr;
    }

    private Expr Term()
    {
        Expr expr = Factor();
        while (Match(Minus, Plus))
            expr = new Expr.Binary(expr, Previous(), Factor());
        return expr;
    }

    private Expr Factor()
    {
        Expr expr = Unary();
        while (Match(Slash, Star))
            expr = new Expr.Binary(expr, Previous(), Unary());
        return expr;
    }

    private Expr Unary()
    {
        if (Match(Not, Minus))
            return new Expr.Unary(Previous(), Unary());
        return Call();
    }

    private Expr FinishCall(Expr callee)
    {
        List<Expr> arguments = new();
        if (!Check(Right_Paren))
        {
            do
            {
                if (arguments.Count >= 255)
                    Error(Peek(), "Can't have more than 255 arguments.");
                arguments.Add(Expression());
            } while (Match(Comma));
        }
        Token paren = Consume(Right_Paren, "Expect ')' after arguments.");
        return new Expr.Call(callee, paren, arguments);
    }

    private Expr Call()
    {
        Expr expr = Primary();
        while (true)
        {
            if (Match(Left_Paren))
                expr = FinishCall(expr);
            else if (Match(Dot))
                expr = new Expr.Get(expr, Consume(Identifier, "Expect property name after '.'."));
            else
                break;
        }
        return expr;
    }

    private Expr Primary()
    {
        if (Match(FALSE)) return new Expr.Literal(false);
        if (Match(TRUE)) return new Expr.Literal(true);
        if (Match(NIL)) return new Expr.Literal(null);
        if (Match(Number, TokenType.String)) return new Expr.Literal(Previous().Literal!);
        if (Match(SUPER))
        {
            Token keyword = Previous();
            Consume(Dot, "Expect '.' after 'super'.");
            Token method = Consume(Identifier, "Expect superclass method name.");
            return new Expr.Super(keyword, method);
        }
        if (Match(THIS)) return new Expr.This(Previous());
        if (Match(Identifier)) return new Expr.Variable(Previous());
        if (Match(Left_Paren))
        {
            Expr expr = Expression();
            Consume(Right_Paren, "Expect ')' after expression.");
            return new Expr.Grouping(expr);
        }
        throw Error(Peek(), "Expect expression.");
    }

    private bool Match(params TokenType[] types)
    {
        foreach (var type in types)
        {
            if (Check(type))
            {
                Advance();
                return true;
            }
        }
        return false;
    }

    private Token Consume(TokenType type, string message)
    {
        if (Check(type)) return Advance();
        throw Error(Peek(), message);
    }

    private bool Check(TokenType type) => !IsAtEnd() && Peek().Type == type;
    private Token Advance() { if (!IsAtEnd()) current++; return Previous(); }
    private bool IsAtEnd() => Peek().Type == EOF;
    private Token Peek() => tokens[current];
    private Token Previous() => tokens[current - 1];

    private ParseError Error(Token token, string message)
    {
        Lox.Error(token, message);
        return new ParseError();
    }

    private void Synchronize()
    {
        Advance();
        while (!IsAtEnd())
        {
            if (Previous().Type == Semicolon) return;
            switch (Peek().Type)
            {
                case CLASS:
                case FUN:
                case Let:
                case FOR:
                case If:
                case WHILE:
                case Print:
                case RETURN:
                    return;
            }
            Advance();
        }
    }
}