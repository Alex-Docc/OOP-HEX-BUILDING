using JetBrains.Annotations;
using UnityEngine;

public interface IObjectForProfit 
{
    void ResetObject();
    void ResetDetails();
    void GetProfit(int val);
    void LowProfitPotential(int val);
    void LifeCycleEnd();
}
