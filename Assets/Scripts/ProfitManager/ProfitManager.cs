using System.Collections.Generic;
using UnityEngine;

public class ProfitManager : MonoBehaviour
{
    private List<IProfit> profitObjects = new List<IProfit>();
    private List<Spot> spots = new List<Spot>();
    private class Spot
    {
        public int ID;
        public bool ON;
    }

    public void RegisterHex(Hex hex)
    {
        if (!profitObjects.Contains(hex))
        {
            profitObjects.Add(hex);   
            hex.F_SetSpotPlace(spots.Count);
        }
    }
    public void UnRegister(Hex hex)
    {
        if (profitObjects.Contains(hex))
        profitObjects.Insert(hex.F_GetSpotPlace(),hex);
    }
}
