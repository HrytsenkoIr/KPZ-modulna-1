public abstract class LightElementNodeWithHooks : LightElementNode
{
    protected LightElementNodeWithHooks(string tagName, DisplayType display, ClosingType closing)
        : base(tagName, display, closing)
    {
        OnCreated();
    }

    protected virtual void OnCreated() { }
    protected virtual void OnBeforeRender() { }
    protected virtual void OnAfterRender() { }
    protected virtual void OnChildInserted(LightNode child) { }
    protected virtual void OnChildRemoved(LightNode child) { }
    protected virtual void OnClassAdded(string className) { }

    public void InsertChild(LightNode child)
    {
        Children.Add(child);
        OnChildInserted(child);
    }

    public void RemoveChild(LightNode child)
    {
        Children.Remove(child);
        OnChildRemoved(child);
    }

    public void AddCssClass(string className)
    {
        Classes.Add(className);
        OnClassAdded(className);
    }

    public override string OuterHTML()
    {
        OnBeforeRender();
        string result = base.OuterHTML();
        OnAfterRender();
        return result;
    }
}
