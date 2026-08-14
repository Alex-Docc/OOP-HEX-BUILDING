using System.Collections;
using System.Runtime.InteropServices;
using Unity.Profiling;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class Sawmill : MonoBehaviour, IObjectForProfit
{
    [SerializeField]
    private int workerMan = 3;

    [System.Serializable]
    public class LevelLine
    {
        public int lv;
    }
    [SerializeField]
    public LevelLine levelLine;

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
    private DragAndDropManager dropManager;
    private SignsManager signsManager;
    private GameManager profitManager;
    private MoneyManager moneyManager;
    private IDSpot iDSpot;

    public void OnEnable()
    {
        signsManager = transform.GetChild(0).gameObject.GetComponent<SignsManager>();

        profitManager = FindAnyObjectByType<GameManager>();
        moneyManager = FindAnyObjectByType<MoneyManager>();
        dropManager = GetComponent<DragAndDropManager>();

        signsManager.OnSigns(this.GetType().Name, workerMan);

        InfoWorker();
    }
    public void InfoWorker()
    {
        dropManager.UpdateInfoOfObject(this);
    }
    public void AddWorker()
    {
        Debug.Log("Adds");

        workerMan++;
        InfoWorker();

        signsManager.InfoWorkers(workerMan);
    }
    public void RemoveWorker()
    {
        Debug.Log("Mins");

        workerMan--;
        InfoWorker();

        signsManager.InfoWorkers(workerMan);
    }
    public void ResetObject()
    {
        if (profitManager != null)
        {
            profitManager.Register(this);
        }

        StartCoroutine(LifeCycle());
    }
    public void GetProfit(int val)
    {
        if (workerMan > 0)
        {
            moneyManager.Plus(specifications.ValProfit * workerMan);
        }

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
