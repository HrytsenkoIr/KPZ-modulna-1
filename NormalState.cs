public class NormalState : IElementState
{
    public string StateName => "Normal";

    public string GetRenderedHtml(LightElementNode context) => context.OuterHTML();
}
