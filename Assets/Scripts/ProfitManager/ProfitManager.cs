using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class ProfitManager : MonoBehaviour
{
    private List<ILifeCycleForProfit> profitObjects = new List<ILifeCycleForProfit>();

    public void Register(ILifeCycleForProfit profitSource)
    {
        if (!profitObjects.Contains(profitSource))
        {
            profitObjects.Add(profitSource);
        }
    }

    public void Unregister(ILifeCycleForProfit profitSource)
    {
        if (profitObjects.Contains(profitSource))
        {
            profitObjects.Remove(profitSource);
        }
    }
}