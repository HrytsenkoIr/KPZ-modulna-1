public class RemoveChildCommand : ILightCommand
{
    private readonly LightElementNode _parent;
    private readonly LightNode _child;
    private int _removedIndex;

    public RemoveChildCommand(LightElementNode parent, LightNode child)
    {
        _parent = parent;
        _child = child;
    }

    public void Execute()
    {
        _removedIndex = _parent.Children.IndexOf(_child);
        _parent.Children.Remove(_child);
    }

    public void Undo() => _parent.Children.Insert(_removedIndex, _child);
}
