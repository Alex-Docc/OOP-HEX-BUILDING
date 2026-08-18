using System.Collections;
using System.Runtime.InteropServices;
using Unity.Profiling;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;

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
    public LevelLine levelLine = new LevelLine { lv = 0 };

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

        ResetDetails();
        ResetObject();
        InfoWorker();
    }
    public void InfoWorker()
    {
        dropManager.UpdateInfoOfObject(this, gameManager);
    }
    public int GetInfoWorker()
    {
        return workerMan;
    }
    public void SetLevelLine(int val)
    {
        levelLine.lv = val;

        dropManager.UpdateInfoOfLevel(levelLine.lv);
    }
    public void AddWorker(int val)
    {
        workerMan += val;
        signsManager.InfoWorkers(workerMan);
    }
    public void RemoveWorker(int val)
    {
        workerMan -= val;
        signsManager.InfoWorkers(workerMan);
    }
    public void ResetObject()
    {
        if (gameManager != null)
        {
            gameManager.Register(this);
        }

        StartCoroutine(LifeCycle());
    }
    public void ResetDetails()
    {

    }
    public void GetProfit(int val)
    {
        moneyManager.Plus(specifications.ValProfit * workerMan);
    }
    public void LowProfitPotential(int val)
    {
        specifications.SubsoilPotential -= val;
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

        if (workerMan > 0)
        {
            GetProfit(specifications.ValProfit);
            LowProfitPotential(specifications.ValProfit);

            if (specifications.SubsoilPotential <= 0) { Debug.Log(workerMan + " 2222"); gameManager.ReturnWorkers(workerMan); gameManager.Unregister(this, levelLine.lv); LifeCycleEnd(); }
        }

        StartCoroutine(LifeCycle());
    }

}
