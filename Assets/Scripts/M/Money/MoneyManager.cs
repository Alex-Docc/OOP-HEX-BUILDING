using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    private int money = 0;
    public int Val()
    {
        return money;
    }
    public void Plus(int val) // + 
    {
        money += val;
    }
    public void Cons(int val) // - 
    {
        money -= val;
    }
}
