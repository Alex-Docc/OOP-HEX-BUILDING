using System.Collections;
using System.Runtime.InteropServices;
using Unity.Profiling;
using Unity.VisualScripting;
using UnityEngine;

public class Hex : MonoBehaviour , ILifeCycleForProfit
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
         profitManager.Register(this);
      }
    }
    public void Start()
    {
        StartCoroutine(LifeCycle());
    }
    public void GetProfit(int val)
    {
        Debug.Log($"Hex - {specifications.ID} - " + $" Get Profit - {specifications.ValProfit} ");
    }
    public void LowProfitPotential(int val)
    {
        specifications.SubsoilPotential -= val;
        
        Debug.Log(specifications.SubsoilPotential);
    }
    public void LifeCycleEnd()
    {
        Destroy(gameObject);
    }
    public void F_SetSpotPlace(int val)
    {
       iDSpot.ID = val;
    }
    public int F_GetSpotPlace()
    {
       return iDSpot.ID;
    }
    private IEnumerator LifeCycle()
    {
        yield return new WaitForSeconds(specifications.SpeedProfit);

        GetProfit(specifications.ValProfit);
        LowProfitPotential(specifications.ValProfit);

        if (specifications.SubsoilPotential <= 0) { profitManager.Unregister(this); LifeCycleEnd(); }
        else { StartCoroutine(LifeCycle()); }
    }

}
