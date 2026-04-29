namespace CraftingInterpreters.CSLox;

public abstract class Stmt
{
    public interface IVisitor<R>
    {
        R VisitBlockStmt(Block stmt);
        R VisitClassStmt(Class stmt);
        R VisitExpressionStmt(Expression stmt);
        R VisitFunctionStmt(Function stmt);
        R VisitIfStmt(If stmt);
        R VisitPrintStmt(Print stmt);
        R VisitReturnStmt(Return stmt);
        R VisitVarStmt(Let stmt);
        R VisitWhileStmt(While stmt);
    }

    public abstract R Accept<R>(IVisitor<R> visitor);

    public class Block : Stmt
    {
        public readonly List<Stmt> Statements;
        public Block(List<Stmt> statements) { Statements = statements; }
        public override R Accept<R>(IVisitor<R> visitor) => visitor.VisitBlockStmt(this);
    }

    public class Class : Stmt
    {
        public readonly Token Name;
        public readonly Expr.Variable? Superclass;
        public readonly List<Function> Methods;
        public Class(Token name, Expr.Variable? superclass, List<Function> methods) { Name = name; Superclass = superclass; Methods = methods; }
        public override R Accept<R>(IVisitor<R> visitor) => visitor.VisitClassStmt(this);
    }

    public class Expression : Stmt
    {
        public readonly Expr Expr;
        public Expression(Expr expr) { Expr = expr; }
        public override R Accept<R>(IVisitor<R> visitor) => visitor.VisitExpressionStmt(this);
    }

    public class Function : Stmt
    {
        public readonly Token Name;
        public readonly List<Token> Params;
        public readonly List<Stmt> Body;
        public Function(Token name, List<Token> @params, List<Stmt> body) { Name = name; Params = @params; Body = body; }
        public override R Accept<R>(IVisitor<R> visitor) => visitor.VisitFunctionStmt(this);
    }

    public class If : Stmt
    {
        public readonly Expr Condition;
        public readonly Stmt ThenBranch;
        public readonly Stmt? ElseBranch;
        public If(Expr condition, Stmt thenBranch, Stmt? elseBranch) { Condition = condition; ThenBranch = thenBranch; ElseBranch = elseBranch; }
        public override R Accept<R>(IVisitor<R> visitor) => visitor.VisitIfStmt(this);
    }

    public class Print : Stmt
    {
        public readonly Expr Expr;
        public Print(Expr expr) { Expr = expr; }
        public override R Accept<R>(IVisitor<R> visitor) => visitor.VisitPrintStmt(this);
    }

    public class Return : Stmt
    {
        public readonly Token Keyword;
        public readonly Expr? Value;
        public Return(Token keyword, Expr? value) { Keyword = keyword; Value = value; }
        public override R Accept<R>(IVisitor<R> visitor) => visitor.VisitReturnStmt(this);
    }

    public class Let : Stmt
    {
        public readonly Token Name;
        public readonly Expr? Initializer;
        public Let(Token name, Expr? initializer) { Name = name; Initializer = initializer; }
        public override R Accept<R>(IVisitor<R> visitor) => visitor.VisitVarStmt(this);
    }

    public class While : Stmt
    {
        public readonly Expr Condition;
        public readonly Stmt Body;
        public While(Expr condition, Stmt body) { Condition = condition; Body = body; }
        public override R Accept<R>(IVisitor<R> visitor) => visitor.VisitWhileStmt(this);
    }
}