using System.Runtime.InteropServices;
using Unity.Profiling;
using UnityEngine;

public class Hex : MonoBehaviour , IProfit  
{
   [System.Serializable]
   public class Specifications
   {
      public int ID;
      public int ValProfit;
      public float SpeedProfit;
      public int SubsoilPotential;
   }
   private class IDSpot
   {
      public int ID;
   }

   [SerializeField]
   private Specifications specifications;
   private ProfitManager profitManager;
   private IDSpot iDSpot;

    public void Awake()
    {
      profitManager = FindAnyObjectByType<ProfitManager>();

      if (profitManager != null)
      {
         profitManager.RegisterHex(this);
      }
    }
   public void GetProfit(int val)
   {
      
   } 
   public void F_SetSpotPlace(int val)
   {
      iDSpot.ID = val;
   }
   public int F_GetSpotPlace()
   {
      return iDSpot.ID;
   }
}
