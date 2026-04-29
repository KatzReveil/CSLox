namespace CraftingInterpreters.CSLox;

using System;
using System.Collections.Generic;
using System.Text;

public class Scanner
{
    private readonly string source;
    private readonly List<Token> tokens = new();
    private int start = 0;
    private int current = 0;
    private int line = 1;

    private static readonly Dictionary<string, TokenType> keywords = new()
    {
        ["class"] = TokenType.CLASS,
        ["else"] = TokenType.ELSE,
        ["false"] = TokenType.FALSE,
        ["for"] = TokenType.FOR,
        ["fun"] = TokenType.FUN,
        ["if"] = TokenType.If,
        ["nil"] = TokenType.NIL,
        ["print"] = TokenType.Print,
        ["return"] = TokenType.RETURN,
        ["super"] = TokenType.SUPER,
        ["this"] = TokenType.THIS,
        ["true"] = TokenType.TRUE,
        ["let"] = TokenType.Let,
        ["while"] = TokenType.WHILE,
    };

    public Scanner(string source)
    {
        this.source = source;
    }

    public List<Token> ScanTokens()
    {
        while (!IsAtEnd())
        {
            start = current;
            ScanToken();
        }

        tokens.Add(new Token(TokenType.EOF, "", null, line));
        return tokens;
    }

    private void ScanToken()
    {
        char c = Advance();
        switch (c)
        {
            case '(': AddToken(TokenType.Left_Paren); break;
            case ')': AddToken(TokenType.Right_Paren); break;
            case '{': AddToken(TokenType.Left_Brace); break;
            case '}': AddToken(TokenType.Right_Brace); break;
            case ',': AddToken(TokenType.Comma); break;
            case '.': AddToken(TokenType.Dot); break;
            case '-': AddToken(TokenType.Minus); break;
            case '+': AddToken(TokenType.Plus); break;
            case ';': AddToken(TokenType.Semicolon); break;
            case '*': AddToken(TokenType.Star); break;
            case '&': AddToken(TokenType.And); break;
            case '|': AddToken(TokenType.Or); break;

            case '~': AddToken(Match('=') ? TokenType.NotEqual : TokenType.Not); break;
            case '=': AddToken(Match('=') ? TokenType.Equal_Equal : TokenType.Equal); break;
            case '<': AddToken(Match('=') ? TokenType.Less_Equal : TokenType.Less); break;
            case '>': AddToken(Match('=') ? TokenType.Greater_Equal : TokenType.Greater); break;

            case '/':
                if (Match('/'))
                {
                    while (Peek() != '\n' && !IsAtEnd()) Advance();
                }
                else
                {
                    AddToken(TokenType.Slash);
                }
                break;

            case ' ':
            case '\r':
            case '\t':
                break;

            case '\n':
                line++;
                break;

            case '"': ScanString(); break;

            default:
                if (IsDigit(c))
                    ScanNumber();
                else if (IsAlpha(c))
                    ScanIdentifier();
                else
                    Lox.Error(line, $"Unexpected character '{c}'");
                break;
        }
    }

    private void ScanString()
    {
        while (Peek() != '"' && !IsAtEnd())
        {
            if (Peek() == '\n') line++;
            Advance();
        }

        if (IsAtEnd())
        {
            Lox.Error(line, "Unterminated string.");
            return;
        }

        Advance(); // 跳过右引号

        string value = source.Substring(start + 1, current - start - 2);
        AddToken(TokenType.String, value);
    }

    private void ScanNumber()
    {
        while (IsDigit(Peek())) Advance();

        if (Peek() == '.' && IsDigit(PeekNext()))
        {
            Advance();
            while (IsDigit(Peek())) Advance();
        }

        AddToken(TokenType.Number, double.Parse(source[start..current]));
    }

    private void ScanIdentifier()
    {
        while (IsAlphaNumeric(Peek())) Advance();

        string text = source[start..current];
        TokenType type = keywords.TryGetValue(text, out var keyword) ? keyword : TokenType.Identifier;
        AddToken(type);
    }

    private bool Match(char expected)
    {
        if (IsAtEnd() || source[current] != expected) return false;
        current++;
        return true;
    }

    private char Peek() => IsAtEnd() ? '\0' : source[current];
    private char PeekNext() => current + 1 >= source.Length ? '\0' : source[current + 1];
    private bool IsDigit(char c) => c >= '0' && c <= '9';
    private bool IsAlpha(char c) => (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || c == '_';
    private bool IsAlphaNumeric(char c) => IsAlpha(c) || IsDigit(c);
    private bool IsAtEnd() => current >= source.Length;

    private char Advance() => source[current++];

    private void AddToken(TokenType type) => AddToken(type, null);

    private void AddToken(TokenType type, object? literal)
    {
        string text = source[start..current];
        tokens.Add(new Token(type, text, literal, line));
    }
}