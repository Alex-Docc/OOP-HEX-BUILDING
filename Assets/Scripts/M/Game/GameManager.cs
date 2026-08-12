using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private WorkManager workManager;
    private StatsManager statsManager;
    private MoneyManager moneyManager;

    private List<IObjectForProfit> profitObjects = new List<IObjectForProfit>();

    private int workerman = 0;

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
        statsManager.StatsUpdata_Workers(workerman);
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
