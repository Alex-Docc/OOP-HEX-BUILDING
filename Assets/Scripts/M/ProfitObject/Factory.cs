using DG.Tweening;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.EventSystems;


public class Factory : MonoBehaviour, IObjectForProfit 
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
        public int SubsoilPotentialStart;
    }
    [System.Serializable]
    public class IDDetails
    {
        public int[] ID;
    }

    [SerializeField]
    private Specifications specifications;
    [SerializeField]
    private IDDetails iD_D;

    private DragAndDropManager dropManager;
    private SignsManager signsManager;
    private GameManager gameManager;
    private MoneyManager moneyManager;

    private RectTransform rectTransformThis;

    public void OnEnable()
    {
        signsManager = transform.GetChild(0).gameObject.GetComponent<SignsManager>();

        rectTransformThis = gameObject.GetComponent<RectTransform>();
        gameManager = FindAnyObjectByType<GameManager>();
        moneyManager = FindAnyObjectByType<MoneyManager>();
        dropManager = GetComponent<DragAndDropManager>();

        signsManager.OnSigns(this.GetType().Name, workerMan);

        ResetObject();
        InfoWorker();
        ResetDetails();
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
    public void ResetDetails() // You can see the implementation target ID in the DetailsManager script // 
    {
        int ChansForSkip_1 = Random.Range(0, 100);
        int ChansForSkip_2 = Random.Range(0, 100);
        int ChansForSkip_3 = Random.Range(0, 100);

        bool _1 = true;
        bool _2 = true;

        iD_D.ID = new int[30]; 

        if (ChansForSkip_1 > 10) { iD_D.ID[0] = Random.Range(1, 5); } else { iD_D.ID[0] = 0; _1 = false; }
        if (ChansForSkip_2 > 30 && _1 == true) { iD_D.ID[1] = Random.Range(1, 5); } else { iD_D.ID[1] = 0; _2 = false; }
        if (ChansForSkip_3 > 70 && _1 == true && _2 == true) { iD_D.ID[2] = Random.Range(1, 5); } else { iD_D.ID[2] = 0; }

        List<int> listDetals = new List<int>(); listDetals.Add(iD_D.ID[0]); listDetals.Add(iD_D.ID[1]); listDetals.Add(iD_D.ID[2]);

        dropManager.UpdateInfoOfDetals(listDetals);
    }
    public void GetProfit(int val)
    {
        rectTransformThis.DOKill();
        Sequence shake = DOTween.Sequence();

        shake.Append(rectTransformThis.DORotate(new Vector3(0f, 0f, 1f), 0.07f)); 
        shake.Append(rectTransformThis.DORotate(new Vector3(0f, 0f, -1f), 0.07f)); 
        shake.Append(rectTransformThis.DORotate(new Vector3(0f, 0f, 1f), 0.07f)); 
        shake.Append(rectTransformThis.DORotate(new Vector3(0f, 0f, -1f), 0.07f));
        shake.Append(rectTransformThis.DORotate(Vector3.zero, 0.07f));

        ChanceAccident();
        ChanceNewWorker();

        int FinalProfit = specifications.ValProfit + ChanceMoreProfit() + ChanceLowProfit();

        Debug.Log(FinalProfit);

        moneyManager.Plus(FinalProfit * workerMan);
    }
    private bool ChanceForRestart() // 4 // (Influence)
    {
        int chanceForRestart = Random.Range(0, 100);

        foreach (int gets in iD_D.ID) { if (gets == 4) { if (chanceForRestart > 80) { return true; } }; }

        return false;
    }
    private int ChanceLowProfit() // 3 || 5 // (Influence)
    {
        int Debaf = 0;

        foreach (int gets in iD_D.ID)
        {
            if (gets == 3) { Debaf -= (int)(specifications.ValProfit / 2); }

            if (gets == 5) 
            {
                if (workerMan == 1) { Debaf -= specifications.ValProfit; }
                if (workerMan == 2) { Debaf -= (int)(specifications.ValProfit / 2); }
                if (workerMan == 3) { Debaf -= (int)(specifications.ValProfit / 3); }
            } 
        }

        Debug.Log(Debaf);

        return Debaf;
    }

    private int ChanceMoreProfit() // 1 // (Influence)
    {
        int moreProfit = Random.Range(0, 100);
        
        foreach (int gets in iD_D.ID) { if (gets == 1) { moreProfit += 20; } ;}

        if (moreProfit > 90) { Debug.Log("2X"); return (specifications.ValProfit);  }

        return 0;
    }
    private void ChanceAccident() // 2 || 3 // (Influence)
    {
        int chanceAccident = Random.Range(0, 100);

        foreach (int gets in iD_D.ID) { if (gets == 2) { chanceAccident += 15; }; if (3 == gets) chanceAccident -= 25; }

        if (chanceAccident > 95) { Debug.Log("ACCIDENT"); RemoveWorker(1); } 
    }
    private void ChanceNewWorker()
    {
        int chanceNewWorker = Random.Range(0, 100);

        foreach (int gets in iD_D.ID) { if (gets == 2) { chanceNewWorker += 15; }; }

        if (chanceNewWorker > 90) { Debug.Log("NEW WORKER"); AddWorker(1); }
    }
    public void LowProfitPotential(int val)
    {
        specifications.SubsoilPotential -= val;
    }

    public void LifeCycleEnd()
    {
        Destroy(gameObject);
    }
    public void F_SetDetalsPlace(int val_1, int val_2, int val_3)
    {
        iD_D.ID[0] = val_1;
        iD_D.ID[1] = val_2;
        iD_D.ID[2] = val_3;
    }
    public IDDetails F_GetDetalsPlace()
    {
        return iD_D;
    }
    private IEnumerator LifeCycle()
    {
        yield return new WaitForSeconds(specifications.SpeedProfit);

        if (workerMan > 0)
        {
            GetProfit(specifications.ValProfit);
            LowProfitPotential(specifications.ValProfit);

            if (specifications.SubsoilPotential <= 0) 
            {
                if (ChanceForRestart() == false)
                {
                    gameManager.ReturnWorkers(workerMan); gameManager.Unregister(this, levelLine.lv); LifeCycleEnd();
                }
                else
                {
                    specifications.SubsoilPotential += specifications.SubsoilPotentialStart;
                }
            }
        }
        StartCoroutine(LifeCycle());
    }
}
