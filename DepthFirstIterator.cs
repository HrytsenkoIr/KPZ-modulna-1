using System.Collections.Generic;

public class DepthFirstIterator : ILightNodeIterator
{
    private readonly List<LightNode> _nodes = new();
    private int _index;

    public DepthFirstIterator(LightElementNode root)
    {
        Traverse(root);
    }

    private void Traverse(LightNode node)
    {
        _nodes.Add(node);
        if (node is LightElementNode el)
            foreach (var child in el.Children)
                Traverse(child);
    }

    public bool HasNext() => _index < _nodes.Count;
    public LightNode Next() => _nodes[_index++];
    public void Reset() => _index = 0;
}
