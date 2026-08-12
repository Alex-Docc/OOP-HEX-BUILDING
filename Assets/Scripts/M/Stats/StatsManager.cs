using UnityEngine;
using UnityEngine.UI;

public class StatsManager : MonoBehaviour
{
    private Text Tworkers;
    private Text Tmoney;

    private void Start()
    {
        Tmoney = transform.GetChild(0).gameObject.GetComponent<Text>();
        Tworkers = transform.GetChild(1).gameObject.GetComponent<Text>();
    }
    public void StatsUpdata_Workers(int val)
    {
        Tworkers.text = val.ToString();
    }
    public void StatsUpdata_Money(int val)
    {
        Tmoney.text = val.ToString();
    }
}
