public class VisitableLightTextNode : LightTextNode
{
    public VisitableLightTextNode(string text) : base(text) { }

    public void Accept(ILightNodeVisitor visitor) => visitor.VisitText(this);
}
