using System.Collections.Generic;

public class BreadthFirstIterator : ILightNodeIterator
{
    private readonly List<LightNode> _nodes = new();
    private int _index;

    public BreadthFirstIterator(LightElementNode root)
    {
        var queue = new Queue<LightNode>();
        queue.Enqueue(root);
        while (queue.Count > 0)
        {
            var node = queue.Dequeue();
            _nodes.Add(node);
            if (node is LightElementNode el)
                foreach (var child in el.Children)
                    queue.Enqueue(child);
        }
    }

    public bool HasNext() => _index < _nodes.Count;
    public LightNode Next() => _nodes[_index++];
    public void Reset() => _index = 0;
}
