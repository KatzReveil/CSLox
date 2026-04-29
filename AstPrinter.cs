namespace CraftingInterpreters.CSLox;

using System.Text;

public class AstPrinter : Expr.IVisitor<string>
{
    public string Print(Expr expr) => expr.Accept(this);

    public string VisitAssignExpr(Expr.Assign expr) => Parenthesize("=", expr);
    public string VisitBinaryExpr(Expr.Binary expr) => Parenthesize(expr.Operator.Lexeme, expr.Left, expr.Right);
    public string VisitCallExpr(Expr.Call expr) => Parenthesize("call", expr);
    public string VisitGetExpr(Expr.Get expr) => Parenthesize("get " + expr.Name.Lexeme, expr.Object);
    public string VisitGroupingExpr(Expr.Grouping expr) => Parenthesize("group", expr.Expression);
    public string VisitLiteralExpr(Expr.Literal expr) => expr.Value == null ? "nil" : expr.Value.ToString()!;
    public string VisitLogicalExpr(Expr.Logical expr) => Parenthesize(expr.Operator.Lexeme, expr.Left, expr.Right);
    public string VisitSetExpr(Expr.Set expr) => Parenthesize("set", expr);
    public string VisitSuperExpr(Expr.Super expr) => Parenthesize($"super.{expr.Method.Lexeme}", []);
    public string VisitThisExpr(Expr.This expr) => Parenthesize("this", []);
    public string VisitUnaryExpr(Expr.Unary expr) => Parenthesize(expr.Operator.Lexeme, expr.Right);
    public string VisitVariableExpr(Expr.Variable expr) => Parenthesize(expr.Name.Lexeme, []);

    private string Parenthesize(string name, params Expr[] exprs)
    {
        StringBuilder builder = new();
        builder.Append('(').Append(name);
        foreach (var expr in exprs)
        {
            builder.Append(' ');
            builder.Append(expr.Accept(this));
        }
        builder.Append(')');
        return builder.ToString();
    }
}