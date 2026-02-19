using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class CardsFabric : MonoBehaviour
{
    [SerializeField] private CardAbstract[] _cardsPrefabs;
    [SerializeField] private ResourcesManager _resourcesManager;
    [SerializeField] private Transform _cardsParent;
    [SerializeField] private HistoryGraph _historyGraph;
    
    private CardAbstract _actualCard;
    private Stack<GameState> _historyStack = new Stack<GameState>();
    private Stack<GameState> _redoStack = new Stack<GameState>();
    
    private Dictionary<string, CardAbstract> _cardPrefabsDictionary;
    
    private void Awake()
    {
        ClearAllHistory();
        InitializeCardDictionary();
    }
    
    private void InitializeCardDictionary()
    {
        _cardPrefabsDictionary = new Dictionary<string, CardAbstract>();
        foreach (var prefab in _cardsPrefabs)
        {
            if (!_cardPrefabsDictionary.ContainsKey(prefab.name))
            {
                _cardPrefabsDictionary.Add(prefab.name, prefab);
            }
        }
    }
    
    private void Start()
    {
        if (_historyGraph == null)
            _historyGraph = ScriptableObject.CreateInstance<HistoryGraph>();
        
        SetNewCard();
    }
    
    private void ClearAllHistory()
    {
        _historyStack.Clear();
        _redoStack.Clear();
        
        if (_historyGraph != null)
        {
            _historyGraph.ClearHistory();
        }
        
        if (_actualCard != null)
        {
            Destroy(_actualCard.gameObject);
            _actualCard = null;
        }
    }
    
    public void SaveCurrentState()
    {
        GameState currentState = new GameState(
            _resourcesManager.GetMoney(),
            _resourcesManager.GetHappiness(),
            _resourcesManager.GetCitizens(),
            _actualCard  
        );
        
        _historyStack.Push(currentState);
        
        if (_historyGraph != null)
        {
            _historyGraph.AddState(currentState);
        }
        
        _redoStack.Clear();
        
        Debug.Log($"State saved: Money={currentState.money}, Card={currentState.cardPrefabName}");
    }
    
    public void UndoLastMove()
    {
        if (_historyStack.Count > 1)
        {
            GameState currentState = _historyStack.Pop();
            _redoStack.Push(currentState);
            
            GameState previousState = _historyStack.Peek();
            
            _resourcesManager.SetParameters(
                previousState.money,
                previousState.happiness,
                previousState.citizens
            );
            
            if (_actualCard != null)
            {
                Destroy(_actualCard.gameObject);
                _actualCard = null;
            }
            
            if (!string.IsNullOrEmpty(previousState.cardPrefabName))
            {
                RestoreCardFromPrefabName(previousState.cardPrefabName);
            }
            
            Debug.Log($"Undo to state: Money={previousState.money}, Card={previousState.cardPrefabName}");
        }
        else
        {
            Debug.Log("Cannot undo: at initial state");
        }
    }
    
    
    private void RestoreCardFromPrefabName(string prefabName)
    {
        if (_cardPrefabsDictionary != null && _cardPrefabsDictionary.TryGetValue(prefabName, out var cardPrefab))
        {
            _actualCard = Instantiate(cardPrefab, _cardsParent);
            _actualCard.SetCard(_resourcesManager, this);
            
            var basicCard = _actualCard as BasicCard;
            if (basicCard != null)
            {
                basicCard.ResetUseState();
            }
            
            Debug.Log($"Restored card: {prefabName}");
        }
    }
    
    private void CreateRandomCard()
    {
        if (_cardsPrefabs.Length > 0)
        {
            CardAbstract newCardPrefab = _cardsPrefabs[Random.Range(0, _cardsPrefabs.Length)];
            _actualCard = Instantiate(newCardPrefab, _cardsParent);
            _actualCard.SetCard(_resourcesManager, this);
            _actualCard.name = _actualCard.name.Replace("(Clone)", "").Trim();
        }
    }
    
    public void SetNewCard()
    {
        StartCoroutine(Delay());
    }
    
    IEnumerator Delay()
    {
        if (_actualCard != null)
        {
            Animator animator = _actualCard.GetComponent<Animator>();
            if (animator != null)
            {
                animator.SetTrigger("End");
            }
        }
        
        yield return new WaitForSeconds(1f);
        
        if (_actualCard != null)
        {
            Destroy(_actualCard.gameObject);
            _actualCard = null;
        }
        
        
        CreateRandomCard();
        
        SaveCurrentState();
    }
    public bool CanUndo()
    {
        return _historyStack.Count > 1;
    }
    
}