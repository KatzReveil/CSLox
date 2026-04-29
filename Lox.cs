namespace CraftingInterpreters.CSLox;

using System;
using System.Collections.Generic;
using System.IO;

public class Lox
{
    private static readonly Interpreter interpreter = new();
    public static bool HadError = false;
    public static bool HadRuntimeError = false;

    public static void Main(string[] args)
    {
        if (args.Length > 1)
        {
            Console.WriteLine("Usage: cslox [script]");
            System.Environment.Exit(64);
        }
        else if (args.Length == 1)
        {
            RunFile(args[0]);
        }
        else
        {
            RunPrompt();
        }
    }

    private static void RunFile(string path)
    {
        string source = File.ReadAllText(path);
        Run(source);
        if (HadError) System.Environment.Exit(65);
        if (HadRuntimeError) System.Environment.Exit(70);
    }

    private static void RunPrompt()
    {
        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line == null) break;
            Run(line);
            HadError = false;
        }
    }

    private static void Run(string source)
    {
        Scanner scanner = new(source);
        List<Token> tokens = scanner.ScanTokens();
        Parser parser = new(tokens);
        List<Stmt> statements = parser.Parse();

        if (HadError) return;

        Resolver resolver = new(interpreter);
        resolver.Resolve(statements);

        if (HadError) return;

        interpreter.Interpret(statements);
    }

    public static void Error(int line, string message) => Report(line, "", message);
    public static void Error(Token token, string message)
    {
        if (token.Type == TokenType.EOF)
            Report(token.Line, " at end", message);
        else
            Report(token.Line, $" at '{token.Lexeme}'", message);
    }

    public static void RuntimeError(RuntimeError error)
    {
        Console.Error.WriteLine($"{error.Message}\n[line {error.Token.Line}]");
        HadRuntimeError = true;
    }

    private static void Report(int line, string where, string message)
    {
        Console.Error.WriteLine($"[line {line}] Error{where}: {message}");
        HadError = true;
    }
}