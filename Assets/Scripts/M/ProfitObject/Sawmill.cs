using System.Collections;
using System.Runtime.InteropServices;
using Unity.Profiling;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class Sawmill : MonoBehaviour, IObjectForProfit
{
    [SerializeField]
    private int workerMan = 0;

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
    private MoneyManager moneyManager;
    private GameManager gameManager;
    private IDSpot iDSpot;

    public void OnEnable()
    {
        SignsManager gameSing = transform.GetChild(0).gameObject.GetComponent<SignsManager>();

        gameManager = FindAnyObjectByType<GameManager>();
        moneyManager = FindAnyObjectByType<MoneyManager>();

        gameSing.OnSigns(this.GetType().Name);

        //ResetObject();    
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
        moneyManager.Plus(val);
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

        if (specifications.SubsoilPotential <= 0) { gameManager.Unregister(this); LifeCycleEnd(); }
        else { StartCoroutine(LifeCycle()); }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {

    }

    public void OnDrag(PointerEventData eventData)
    {
        Debug.Log("Держит");
    }

    public void OnEndDrag(PointerEventData eventData)
    {

    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag != null)
        {
            workerMan++;

            Debug.Log("Рабочих - " + workerMan);
            Debug.Log("В Оффисе - " + workerMan);
        }
    }
}
