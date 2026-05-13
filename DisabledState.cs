using System.Collections.Generic;
using System.Linq;

public class DisabledState : IElementState
{
    public string StateName => "Disabled";

    public string GetRenderedHtml(LightElementNode context)
    {
        var allClasses = context.Classes.Concat(new[] { "disabled" });
        string classAttr = $" class=\"{string.Join(" ", allClasses)}\"";
        string inner = string.Join("", context.Children.Select(c => c.OuterHTML()));
        return $"<{context.TagName}{classAttr} disabled>{inner}</{context.TagName}>";
    }
}
