using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private Office office;
    private WorkManager workManager;
    private StatsManager statsManager;
    private MoneyManager moneyManager;
    private DetailsManager detailsManager;

    private List<IObjectForProfit> profitObjects = new List<IObjectForProfit>();

    private int LevelCanUp = 1;
    private int workerman_OFFIS = 0;

    public void Awake()
    {
        // GetAllScripts //   

        detailsManager = GetComponentInChildren<DetailsManager>();
        statsManager = GetComponentInChildren<StatsManager>();

        moneyManager = GetComponent<MoneyManager>();
        workManager = GetComponent<WorkManager>();
    }

    public void Start()
    {
        workManager.StartWork();
    }

    public void Update()
    {
        statsManager.StatsUpdata_Money(moneyManager.Val());
    }
    public void UpdateInfoOfDetails(List<int> listDetals)
    {
        detailsManager.UpdateInfoDetails(listDetals);
    }
    public void UpdateInfoOfObject(Office sp)
    {
        office = sp;
    }
    public int GetInfoLevel()
    {
        return LevelCanUp;
    }
    public void OfficeWorkersInfo(int val)
    {
        workerman_OFFIS = val;
    }

    public void ReturnWorkers(int val)
    {
        office.AddWorker(val);
    }

    public void Register(IObjectForProfit profitSource)
    {
       if (!profitObjects.Contains(profitSource))
       {
           profitObjects.Add(profitSource);

           if(profitObjects.Count == 0)
           {
                Debug.Log("Добавлен К Работе Новый Обьект");
           }
       }
    }  

    public void Unregister(IObjectForProfit profitSource,int lv)
    {
       if (profitObjects.Contains(profitSource))
       {
           profitObjects.Remove(profitSource);

            Debug.Log(lv);
            Debug.Log(LevelCanUp);
            if (lv >= LevelCanUp)
            {
                Debug.Log("Доступен новые обьекты для добычи LV++");
                LevelCanUp++;
            }

            if (profitObjects.Count == 0)
            {

                Debug.Log("Все Обьекты Для Работы Закончены");

                workManager.EndWork();
            }
       }
    }
}
