public class StatefulLightElementNode : LightElementNode
{
    private IElementState _state;

    public string CurrentState => _state.StateName;

    public StatefulLightElementNode(string tagName, DisplayType display, ClosingType closing)
        : base(tagName, display, closing)
    {
        _state = new NormalState();
    }

    public void TransitionTo(IElementState state) => _state = state;

    public override string OuterHTML() => _state.GetRenderedHtml(this);
}
