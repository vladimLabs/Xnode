using XNode;
using UnityEngine;

[CreateNodeMenu("Game/History Node")]
public class HistoryNode : Node
{
    [Input] public HistoryNode previous;
    [Output] public HistoryNode next;
    
    public GameState stateData;
    public int stepNumber;
    
    public override object GetValue(NodePort port)
    {
        if (port.fieldName == "next")
        {
            return GetOutputPort("next")?.Connection?.node as HistoryNode;
        }
        if (port.fieldName == "previous")
        {
            return GetInputPort("previous")?.Connection?.node as HistoryNode;
        }
        return null;
    }
    
    public void SetState(GameState state, int step)
    {
        stateData = state;
        stepNumber = step;
        name = $"Step_{step}";
    }
    
    public HistoryNode GetPreviousNode()
    {
        NodePort port = GetInputPort("previous");
        if (port != null && port.ConnectionCount > 0)
        {
            return port.GetConnection(0).node as HistoryNode;
        }
        return null;
    }
    
    public HistoryNode GetNextNode()
    {
        NodePort port = GetOutputPort("next");
        if (port != null && port.ConnectionCount > 0)
        {
            return port.GetConnection(0).node as HistoryNode;
        }
        return null;
    }
}