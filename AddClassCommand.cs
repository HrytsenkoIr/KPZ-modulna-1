public class AddClassCommand : ILightCommand
{
    private readonly LightElementNode _element;
    private readonly string _className;

    public AddClassCommand(LightElementNode element, string className)
    {
        _element = element;
        _className = className;
    }

    public void Execute() => _element.Classes.Add(_className);
    public void Undo() => _element.Classes.Remove(_className);
}
