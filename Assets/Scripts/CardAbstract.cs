using UnityEngine;

public abstract class CardAbstract : MonoBehaviour
{
    protected ResourcesManager _resourcesManager;
    protected CardsFabric _fabric;
    protected bool _isUsed;
    public abstract void Accept();

    public abstract void Decline();

    public void SetCard(ResourcesManager resourcesManager, CardsFabric cardsFabric)
    {
        _resourcesManager = resourcesManager;
        _fabric = cardsFabric;
    }
}
