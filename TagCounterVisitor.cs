using System.Collections.Generic;

public class TagCounterVisitor : ILightNodeVisitor
{
    public Dictionary<string, int> Counts { get; } = new();

    public void VisitElement(VisitableLightElementNode element)
    {
        Counts.TryGetValue(element.TagName, out int count);
        Counts[element.TagName] = count + 1;
    }

    public void VisitText(VisitableLightTextNode text) { }
}
