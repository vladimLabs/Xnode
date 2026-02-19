using XNode;
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Game/HistoryGraph")]
public class HistoryGraph : NodeGraph
{
    [System.Serializable]
    public class HistoryEntry
    {
        public GameState state;
        public int stepNumber;
        public string cardName;
        
        public HistoryEntry(GameState state, int step)
        {
            this.state = state;
            this.stepNumber = step;
            this.cardName = state.cardPrefabName;
        }
    }
    
    public List<HistoryEntry> historyEntries = new List<HistoryEntry>();
    private int currentIndex = -1;
    
    public void ClearHistory()
    {
        historyEntries.Clear();
        currentIndex = -1;
        ClearNodes();
    }
    
    private void ClearNodes()
    {
        for (int i = nodes.Count - 1; i >= 0; i--)
        {
            if (nodes[i] != null)
            {
                RemoveNode(nodes[i]);
            }
        }
    }
    
    public void AddState(GameState state)
    {
        HistoryEntry entry = new HistoryEntry(state, historyEntries.Count);
        historyEntries.Add(entry);
        currentIndex = historyEntries.Count - 1;
        
        Debug.Log($"HistoryGraph: Added state {historyEntries.Count - 1} with card {state.cardPrefabName}");
    }
    
    public GameState GetPreviousState()
    {
        if (currentIndex > 0)
        {
            currentIndex--;
            return historyEntries[currentIndex].state;
        }
        return null;
    }
    
    public GameState GetCurrentState()
    {
        if (currentIndex >= 0 && currentIndex < historyEntries.Count)
        {
            return historyEntries[currentIndex].state;
        }
        return null;
    }
    
    public bool HasPrevious()
    {
        return currentIndex > 0;
    }
    
    public int GetHistoryLength()
    {
        return historyEntries.Count;
    }
    
    public List<string> GetHistoryLog()
    {
        List<string> log = new List<string>();
        foreach (var entry in historyEntries)
        {
            log.Add($"Step {entry.stepNumber}: Money={entry.state.money}, Card={entry.cardName}");
        }
        return log;
    }
}