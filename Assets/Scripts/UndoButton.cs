using UnityEngine;
using UnityEngine.UI;


public class UndoButton : MonoBehaviour
{
    [SerializeField] private Button _undoButton;
    [SerializeField] private CardsFabric _cardsFabric;
    [SerializeField] private bool _showDebugInfo = true;
    
    private void Start()
    {
        if (_undoButton == null)
            _undoButton = GetComponent<Button>();
            
        _undoButton.onClick.AddListener(OnUndoClick);
    }
    
    private void Update()
    {
        if (_undoButton != null && _cardsFabric != null)
        {
            _undoButton.interactable = _cardsFabric.CanUndo();
        }
    }
    
    private void OnUndoClick()
    {
        if (_cardsFabric != null)
        {
            _cardsFabric.UndoLastMove();
            
            if (_showDebugInfo)
            {
                Debug.Log("Undo button clicked");
            }
        }
    }
}