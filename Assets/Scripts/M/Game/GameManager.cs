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

    private List<IObjectForProfit> profitObjects = new List<IObjectForProfit>();

    private int workerman_OFFIS = 0;

    public void Awake()
    {
        // // GetAllScripts // //  

        statsManager = transform.GetChild(0).gameObject.GetComponent<StatsManager>();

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
        statsManager.StatsUpdata_Workers(workerman_OFFIS);
    }

    public void UpdateInfoOfObject(Office sp)
    {
        office = sp;
    }

    public void OfficeWorkersInfo(int val)
    {
        workerman_OFFIS = val;
    }

    public void ReturnWorkers(int val)
    {
        workerman_OFFIS += val;
        office.AddWorker(1);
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

    public void Unregister(IObjectForProfit profitSource)
    {
       if (profitObjects.Contains(profitSource))
       {
           profitObjects.Remove(profitSource);

           if (profitObjects.Count == 0)
           {
                Debug.Log("Все Обьекты Для Работы Закончены");

                workManager.EndWork();
            }
       }
    }
}
