public interface ILightNodeVisitor
{
    void VisitElement(VisitableLightElementNode element);
    void VisitText(VisitableLightTextNode text);
}
