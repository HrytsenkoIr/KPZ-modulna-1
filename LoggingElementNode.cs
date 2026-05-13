using System;

public class LoggingElementNode : LightElementNodeWithHooks
{
    public LoggingElementNode(string tagName, DisplayType display, ClosingType closing)
        : base(tagName, display, closing) { }

    protected override void OnCreated() =>
        Console.WriteLine($"[Hook] OnCreated: <{TagName}>");

    protected override void OnBeforeRender() =>
        Console.WriteLine($"[Hook] OnBeforeRender: <{TagName}>");

    protected override void OnAfterRender() =>
        Console.WriteLine($"[Hook] OnAfterRender: <{TagName}>");

    protected override void OnChildInserted(LightNode child) =>
        Console.WriteLine($"[Hook] OnChildInserted into <{TagName}>");

    protected override void OnChildRemoved(LightNode child) =>
        Console.WriteLine($"[Hook] OnChildRemoved from <{TagName}>");

    protected override void OnClassAdded(string className) =>
        Console.WriteLine($"[Hook] OnClassAdded '{className}' to <{TagName}>");
}
