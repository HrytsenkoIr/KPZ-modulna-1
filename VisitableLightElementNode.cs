public class VisitableLightElementNode : LightElementNode
{
    public VisitableLightElementNode(string tagName, DisplayType display, ClosingType closing)
        : base(tagName, display, closing) { }

    public void Accept(ILightNodeVisitor visitor)
    {
        visitor.VisitElement(this);
        foreach (var child in Children)
        {
            if (child is VisitableLightElementNode el)
                el.Accept(visitor);
            else if (child is VisitableLightTextNode txt)
                txt.Accept(visitor);
        }
    }
}
