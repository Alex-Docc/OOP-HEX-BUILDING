using System.Collections;
using System.Runtime.InteropServices;
using Unity.Profiling;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class Office : MonoBehaviour, IObjectForProfit 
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
    private GameManager gameManager;
    private MoneyManager moneyManager;
    private IDSpot iDSpot;

    public void OnEnable()
    {
        signsManager = transform.GetChild(0).gameObject.GetComponent<SignsManager>();

        gameManager = FindAnyObjectByType<GameManager>();
        moneyManager = FindAnyObjectByType<MoneyManager>();
        dropManager = GetComponent<DragAndDropManager>();

        signsManager.OnSigns(this.GetType().Name, workerMan);

        GiveInfoWorkerMan();
        GiveInfoObject();
        ResetObject();
    }
    private void GiveInfoWorkerMan()
    {
        dropManager.UpdateInfoWorkerMan(workerMan);
    }
    private void GiveInfoObject()
    {
        gameManager.UpdateInfoOfObject(this);
        dropManager.UpdateInfoOfObject(this, gameManager);
    }
    public int GetInfoWorker()
    {
        return workerMan;
    }
    public void AddWorker(int val)
    {
        workerMan += val;

        signsManager.InfoWorkers(workerMan);
        dropManager.UpdateInfoWorkerMan(workerMan);
    }
    public void RemoveWorker(int val)
    {
        workerMan -= val;

        signsManager.InfoWorkers(workerMan);
        dropManager.UpdateInfoWorkerMan(workerMan);
    }
    public void ResetObject()
    {
        if (gameManager != null)
        {
            gameManager.Register(this);
        }

        StartCoroutine(LifeCycle());
    }
    public void GetProfit(int val)
    {
        //AddWorker(1);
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

        // LifeCycleEnd(); //

        { StartCoroutine(LifeCycle()); }

    }

}
