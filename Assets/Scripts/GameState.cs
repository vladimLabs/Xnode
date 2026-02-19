[System.Serializable]
public class GameState
{
    public int money;
    public int happiness;
    public int citizens;
    public string cardPrefabName; 
    
    public GameState(int money, int happiness, int citizens, CardAbstract card)
    {
        this.money = money;
        this.happiness = happiness;
        this.citizens = citizens;
        
        if (card != null)
        {
            this.cardPrefabName = card.name; 
        }
    }
}