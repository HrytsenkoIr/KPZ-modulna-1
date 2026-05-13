using System.Text;

public class TextCollectorVisitor : ILightNodeVisitor
{
    private readonly StringBuilder _sb = new();

    public string CollectedText => _sb.ToString().Trim();

    public void VisitElement(VisitableLightElementNode element) { }

    public void VisitText(VisitableLightTextNode text)
    {
        if (_sb.Length > 0) _sb.Append(' ');
        _sb.Append(text.Text);
    }
}
