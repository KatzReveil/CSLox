namespace CraftingInterpreters.CSLox;

public abstract class Expr
{
    public interface IVisitor<R>
    {
        R VisitAssignExpr(Assign expr);
        R VisitBinaryExpr(Binary expr);
        R VisitCallExpr(Call expr);
        R VisitGetExpr(Get expr);
        R VisitGroupingExpr(Grouping expr);
        R VisitLiteralExpr(Literal expr);
        R VisitLogicalExpr(Logical expr);
        R VisitSetExpr(Set expr);
        R VisitSuperExpr(Super expr);
        R VisitThisExpr(This expr);
        R VisitUnaryExpr(Unary expr);
        R VisitVariableExpr(Variable expr);
    }

    public abstract R Accept<R>(IVisitor<R> visitor);

    public class Assign : Expr
    {
        public readonly Token Name;
        public readonly Expr Value;

        public Assign(Token name, Expr value) { Name = name; Value = value; }

        public override R Accept<R>(IVisitor<R> visitor) => visitor.VisitAssignExpr(this);
    }

    public class Binary : Expr
    {
        public readonly Expr Left;
        public readonly Token Operator;
        public readonly Expr Right;

        public Binary(Expr left, Token op, Expr right) { Left = left; Operator = op; Right = right; }

        public override R Accept<R>(IVisitor<R> visitor) => visitor.VisitBinaryExpr(this);
    }

    public class Call : Expr
    {
        public readonly Expr Callee;
        public readonly Token Paren;
        public readonly List<Expr> Arguments;

        public Call(Expr callee, Token paren, List<Expr> arguments) { Callee = callee; Paren = paren; Arguments = arguments; }

        public override R Accept<R>(IVisitor<R> visitor) => visitor.VisitCallExpr(this);
    }

    public class Get : Expr
    {
        public readonly Expr Object;
        public readonly Token Name;

        public Get(Expr obj, Token name) { Object = obj; Name = name; }

        public override R Accept<R>(IVisitor<R> visitor) => visitor.VisitGetExpr(this);
    }

    public class Grouping : Expr
    {
        public readonly Expr Expression;

        public Grouping(Expr expression) { Expression = expression; }

        public override R Accept<R>(IVisitor<R> visitor) => visitor.VisitGroupingExpr(this);
    }

    public class Literal : Expr
    {
        public readonly object? Value;

        public Literal(object? value) { Value = value; }

        public override R Accept<R>(IVisitor<R> visitor) => visitor.VisitLiteralExpr(this);
    }

    public class Logical : Expr
    {
        public readonly Expr Left;
        public readonly Token Operator;
        public readonly Expr Right;

        public Logical(Expr left, Token op, Expr right) { Left = left; Operator = op; Right = right; }

        public override R Accept<R>(IVisitor<R> visitor) => visitor.VisitLogicalExpr(this);
    }

    public class Set : Expr
    {
        public readonly Expr Object;
        public readonly Token Name;
        public readonly Expr Value;

        public Set(Expr obj, Token name, Expr value) { Object = obj; Name = name; Value = value; }

        public override R Accept<R>(IVisitor<R> visitor) => visitor.VisitSetExpr(this);
    }

    public class Super : Expr
    {
        public readonly Token Keyword;
        public readonly Token Method;

        public Super(Token keyword, Token method) { Keyword = keyword; Method = method; }

        public override R Accept<R>(IVisitor<R> visitor) => visitor.VisitSuperExpr(this);
    }

    public class This : Expr
    {
        public readonly Token Keyword;

        public This(Token keyword) { Keyword = keyword; }

        public override R Accept<R>(IVisitor<R> visitor) => visitor.VisitThisExpr(this);
    }

    public class Unary : Expr
    {
        public readonly Token Operator;
        public readonly Expr Right;

        public Unary(Token op, Expr right) { Operator = op; Right = right; }

        public override R Accept<R>(IVisitor<R> visitor) => visitor.VisitUnaryExpr(this);
    }

    public class Variable : Expr
    {
        public readonly Token Name;

        public Variable(Token name) { Name = name; }

        public override R Accept<R>(IVisitor<R> visitor) => visitor.VisitVariableExpr(this);
    }
}