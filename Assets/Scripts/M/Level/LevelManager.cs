using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class LevelManager : MonoBehaviour
{
    private List<IObjectForProfit> allScripts_I = new List<IObjectForProfit>();
    private List<MonoBehaviour> allScripts_M = new List<MonoBehaviour>();
    private int[,] cashIntForLevel = new int[100,10];

    private int IntForMapGeneration_Education; // 404 // 
    private int IntForMapGeneration_Standard; // On // 
    private int IntForMapGeneration_Travel; // 404 //

    private GameObject Hex;

    private void Start()
    {
        Hex = transform.GetChild(1).gameObject; GenerateNewLevel();
    }

    private void Update()
    {
        if (Keyboard.current.wKey.wasPressedThisFrame) // Test //
        {
            int childInt = (transform.childCount - 1);
            int forLevelInt = 1;

            for (int u = 1; u <= childInt; u++)
            {
                allScripts_I.Clear();
                allScripts_M.Clear();

                List<MonoBehaviour> mons = gameObject.transform.GetChild(u).GetComponents<MonoBehaviour>().ToList();

                foreach (MonoBehaviour script in mons)
                {
                    IObjectForProfit res = script.GetComponent<IObjectForProfit>();
                    allScripts_I.Add(res);
                }

                allScripts_M = mons;

                for (int i = 1; i < allScripts_I.Count; i++)
                {
                    allScripts_M[i].enabled = false;
                }

                int ranForOn = 1; //int ranForOn = Random.Range(1, allScripts_I.Count - 2);

                allScripts_M[allScripts_I.Count - 1].enabled = true;
                allScripts_M[ranForOn].enabled = true;

                if (u == 4 || u == 7 || u == 10) { forLevelInt++; } // Test //

                allScripts_M[ranForOn]
               .GetType()
               .GetMethod("SetLevelLine")
               .Invoke(
                allScripts_M[ranForOn],
                new object[] { forLevelInt }
                );
            }
        }
    }
    public void GenerateNewLevel() // IntForMapGeneration_Standard // 
    {
        int distance = 175; // Редактируй это значение

        RectTransform Hex_Rect = Hex.GetComponent<RectTransform>();
        Vector2 newVec = Hex_Rect.anchoredPosition;

        GameObject _1 = Instantiate(Hex, newVec, Quaternion.identity, transform);
        RectTransform rec_1 = _1.GetComponent<RectTransform>();
        rec_1.anchoredPosition = new Vector2(-distance, -distance);
        _1.name = "Objcet_W_1";

        GameObject _2 = Instantiate(Hex, newVec, Quaternion.identity, transform);
        RectTransform rec_2 = _2.GetComponent<RectTransform>();
        rec_2.anchoredPosition = new Vector2(0, -distance);
        _2.name = "Objcet_W_2";

        GameObject _3 = Instantiate(Hex, newVec, Quaternion.identity, transform);
        RectTransform rec_3 = _3.GetComponent<RectTransform>();
        rec_3.anchoredPosition = new Vector2(distance, -distance);
        _3.name = "Objcet_W_3";

        GameObject _4 = Instantiate(Hex, newVec, Quaternion.identity, transform);
        RectTransform rec_4 = _4.GetComponent<RectTransform>();
        rec_4.anchoredPosition = new Vector2(-distance, 0);
        _4.name = "Objcet_W_4";

        GameObject _5 = Instantiate(Hex, newVec, Quaternion.identity, transform);
        RectTransform rec_5 = _5.GetComponent<RectTransform>();
        rec_5.anchoredPosition = new Vector2(0, 0);
        _5.name = "Objcet_W_5";

        GameObject _6 = Instantiate(Hex, newVec, Quaternion.identity, transform);
        RectTransform rec_6 = _6.GetComponent<RectTransform>();
        rec_6.anchoredPosition = new Vector2(distance, 0);
        _6.name = "Objcet_W_6";

        GameObject _7 = Instantiate(Hex, newVec, Quaternion.identity, transform);
        RectTransform rec_7 = _7.GetComponent<RectTransform>();
        rec_7.anchoredPosition = new Vector2(-distance, distance);
        _7.name = "Objcet_W_7";

        GameObject _8 = Instantiate(Hex, newVec, Quaternion.identity, transform);
        RectTransform rec_8 = _8.GetComponent<RectTransform>();
        rec_8.anchoredPosition = new Vector2(0, distance);
        _8.name = "Objcet_W_8";

        GameObject _9 = Instantiate(Hex, newVec, Quaternion.identity, transform);
        RectTransform rec_9 = _9.GetComponent<RectTransform>();
        rec_9.anchoredPosition = new Vector2(distance, distance);
        _9.name = "Objcet_W_9";

        GameObject _10 = Instantiate(Hex, newVec, Quaternion.identity, transform);
        RectTransform rec_10 = _10.GetComponent<RectTransform>();
        rec_10.anchoredPosition = new Vector2(-distance, distance * 2);
        _10.name = "Objcet_W_10";

        GameObject _11 = Instantiate(Hex, newVec, Quaternion.identity, transform);
        RectTransform rec_11 = _11.GetComponent<RectTransform>();
        rec_11.anchoredPosition = new Vector2(0, distance * 2);
        _11.name = "Objcet_W_11";

        GameObject _12 = Instantiate(Hex, newVec, Quaternion.identity, transform);
        RectTransform rec_12 = _12.GetComponent<RectTransform>();
        rec_12.anchoredPosition = new Vector2(distance, distance * 2);
        _12.name = "Objcet_W_12";

        Destroy(Hex);
    }
}
