using System.Text;

namespace GBX.NET.Generators.Core;

internal sealed class SourceWriter
{
    private readonly StringBuilder sb = new();
    private int indent;

    public int Indent
    {
        get => indent;
        set => indent = value < 0 ? 0 : value;
    }

    public void IncreaseIndent() => indent++;
    public void DecreaseIndent() { if (indent > 0) indent--; }

    public void Write(string text)
    {
        sb.Append(text);
    }

    public void Write(char c)
    {
        sb.Append(c);
    }

    public void Write(uint value)
    {
        sb.Append(value);
    }

    public void Write(int value)
    {
        sb.Append(value);
    }

    public void Write(object? value)
    {
        sb.Append(value);
    }

    public void WriteIndented(string text)
    {
        AppendIndent();
        sb.Append(text);
    }

    public void WriteLine()
    {
        sb.AppendLine();
    }

    public void WriteLine(string text)
    {
        AppendIndent();
        sb.AppendLine(text);
    }

    public void WriteLineNoIndent(string text)
    {
        sb.AppendLine(text);
    }

    public void WriteHex(uint value)
    {
        sb.Append("0x");
        sb.Append(value.ToString("X8"));
    }

    public void OpenBlock()
    {
        WriteLine("{");
        IncreaseIndent();
    }

    public void CloseBlock(string suffix = "")
    {
        DecreaseIndent();
        if (string.IsNullOrEmpty(suffix))
            WriteLine("}");
        else
        {
            WriteIndented("}");
            sb.AppendLine(suffix);
        }
    }

    public IndentScope StartBlock()
    {
        OpenBlock();
        return new IndentScope(this);
    }

    public IndentScope IndentedScope()
    {
        IncreaseIndent();
        return new IndentScope(this);
    }

    private void AppendIndent()
    {
        for (var i = 0; i < indent; i++)
            sb.Append("    ");
    }

    public override string ToString() => sb.ToString();

    internal readonly struct IndentScope : IDisposable
    {
        private readonly SourceWriter writer;

        public IndentScope(SourceWriter writer) => this.writer = writer;

        public void Dispose()
        {
            writer.DecreaseIndent();
            writer.WriteLine("}");
        }
    }
}
