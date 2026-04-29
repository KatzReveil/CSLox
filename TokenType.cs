namespace CraftingInterpreters.CSLox;

public enum TokenType
{
    // 单字符 token
    Left_Paren, Right_Paren, Left_Brace, Right_Brace,
    Comma, Dot, Minus, Plus, Semicolon, Slash, Star,

    // 一到两个字符 token
    Not, NotEqual,
    Equal, Equal_Equal,
    Greater, Greater_Equal,
    Less, Less_Equal,

    // 字面量
    Identifier, String, Number,

    // 关键字
    And, CLASS, ELSE, FALSE, FUN, FOR, If, NIL, Or,
    Print, RETURN, SUPER, THIS, TRUE, Let, WHILE,

    EOF
}