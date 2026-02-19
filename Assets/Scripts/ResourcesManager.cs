using UnityEngine;
using UnityEngine.SceneManagement;

public class ResourcesManager : MonoBehaviour
{
    [SerializeField] private ResourcesUI _resourcesUI;
    
    private int _money = 500;
    private int _happiness = 120;
    private int _citizens = 560;
    
    private void Start()
    {
        _resourcesUI.UpdateUI(_money, _happiness, _citizens);
    }
    
    public void ChangeParameters(int money, int happiness, int citizens)
    {
        _money += money;
        _happiness += happiness;
        _citizens += citizens;
        _resourcesUI.UpdateUI(_money, _happiness, _citizens);
        
        if (_money <= 0 || _happiness <= 0 || _citizens <= 0)
        {
            SceneManager.LoadScene(0);
        }
    }
    
    public int GetMoney() => _money;
    public int GetHappiness() => _happiness;
    public int GetCitizens() => _citizens;
    
    public void SetParameters(int money, int happiness, int citizens)
    {
        _money = money;
        _happiness = happiness;
        _citizens = citizens;
        _resourcesUI.UpdateUI(_money, _happiness, _citizens);
    }
}