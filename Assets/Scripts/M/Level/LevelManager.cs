using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class LevelManager : MonoBehaviour
{
    private List<IObjectForProfit> allScripts_I = new List<IObjectForProfit>();
    private List<MonoBehaviour> allScripts_M = new List<MonoBehaviour>();

    private int IntForMapGeneration_Education; // 404 // 
    private int IntForMapGeneration_Standard; // On // 
    private int IntForMapGeneration_Travel; // 404 //

    private void Start()
    {
        GameObject Object = gameObject.transform.GetChild(0).gameObject;
        List<MonoBehaviour> mons = Object.GetComponents<MonoBehaviour>().ToList();
        foreach(MonoBehaviour script in mons)
        {
            IObjectForProfit res = script.GetComponent<IObjectForProfit>();
            allScripts_I.Add(res);
        }
        allScripts_M = mons;
    }

    private void Update()
    {
        if (Keyboard.current.wKey.wasPressedThisFrame) // Test //
        {
            int ranForOn = Random.Range(0, allScripts_I.Count - 1 );

            for(int i = 1; i < allScripts_I.Count; i++)
            {
                allScripts_M[i].enabled = false;
            }

            allScripts_M[allScripts_I.Count-1].enabled = true;
            allScripts_M[ranForOn].enabled = true; 
        }
    }
}
