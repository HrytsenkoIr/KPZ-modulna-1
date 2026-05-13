public class HiddenState : IElementState
{
    public string StateName => "Hidden";

    public string GetRenderedHtml(LightElementNode context) => string.Empty;
}
