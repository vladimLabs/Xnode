using UnityEngine;

public class BasicCard : CardAbstract
{
    [Header("When Accept")]
    [SerializeField] private int _acceptMoneyChange;
    [SerializeField] private int _acceptCitizensChange;
    [SerializeField] private int _acceptHappinessChange;
    
    [Header("When Decline")]
    [SerializeField] private int _declineMoneyChange;
    [SerializeField] private int _declineCitizensChange;
    [SerializeField] private int _declineHappinessChange;
    
    
    
    public override void Accept()
    {
        if(_isUsed) return;
        
        _resourcesManager.ChangeParameters(
            _acceptMoneyChange,
            _acceptCitizensChange,
            _acceptHappinessChange
        );
        
        _isUsed = true;
        _fabric.SetNewCard();
    }
    
    public override void Decline()
    {
        if(_isUsed) return;
        
        _resourcesManager.ChangeParameters(
            _declineMoneyChange,
            _declineCitizensChange,
            _declineHappinessChange
        );
        
        _isUsed = true;
        _fabric.SetNewCard();
    }
    
    public void ResetUseState()
    {
        _isUsed = false;
    }
}