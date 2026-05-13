using System.Collections.Generic;

public class CommandHistory
{
    private readonly Stack<ILightCommand> _history = new();
    private readonly Stack<ILightCommand> _redoStack = new();

    public bool CanUndo => _history.Count > 0;
    public bool CanRedo => _redoStack.Count > 0;

    public void Execute(ILightCommand command)
    {
        command.Execute();
        _history.Push(command);
        _redoStack.Clear();
    }

    public void Undo()
    {
        if (!CanUndo) return;
        var cmd = _history.Pop();
        cmd.Undo();
        _redoStack.Push(cmd);
    }

    public void Redo()
    {
        if (!CanRedo) return;
        var cmd = _redoStack.Pop();
        cmd.Execute();
        _history.Push(cmd);
    }
}
