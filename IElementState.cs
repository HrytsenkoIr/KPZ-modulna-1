public interface IElementState
{
    string StateName { get; }
    string GetRenderedHtml(LightElementNode context);
}
