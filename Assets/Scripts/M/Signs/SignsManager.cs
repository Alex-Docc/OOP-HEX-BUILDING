using UnityEngine;
using UnityEngine.UI;

public class SignsManager : MonoBehaviour
{
    public Sprite[] SSingDesignation;
    public Sprite[] SSingBack;

    private Image image_Designation;
    private Image image_Back;
    private Image image_Worker;
    private Image image_WorkerCount;

    private void Start()
    {
        GameObject _1 = transform.GetChild(0).gameObject;
        image_Designation = _1.GetComponent<Image>();

        GameObject _2 = transform.GetChild(1).gameObject;
        image_Back = _2.GetComponent<Image>();

        GameObject _3 = transform.GetChild(2).gameObject;
        image_Worker = _3.GetComponent<Image>();

        GameObject _4 = transform.GetChild(3).gameObject;
        image_WorkerCount = _4.GetComponent<Image>();

        Debug.Log(image_Worker.gameObject.name);
    }
    public void OnSigns(string name,int workerMan)
    {
        InfoWorkers(workerMan);

        bool conf_1 = false;
        bool conf_2 = false;

        foreach (var gets_1 in SSingDesignation)
        {
            if(name == gets_1.name)
            {
                image_Designation.sprite = gets_1;

                conf_1 = true;
            }
        }

        foreach (var gets_2 in SSingBack)
        {
            if (name == gets_2.name)
            {
                image_Back.sprite = gets_2;

                conf_2 = true;
            }
        }

        image_Designation.enabled = true;
        image_Back.enabled = true;

        if (conf_1 == false) { Debug.Log($" !!! Name Error For Icons (Designation) For Current Name => {name}"); }
        if (conf_2 == false) { Debug.Log($" !!! Name Error For Icons (Back) For Current Name => {name}"); }
    }
    public void OffSigns()
    {
        image_Designation.enabled = false;
        image_Back.enabled = false;
    }
    public void InfoWorkers(int val)
    {
        if (val > 0)
        {
            image_Worker.color = (Color.green);
        }
        else
        {
            image_Worker.color = (Color.gray);
        }

        Text text = image_WorkerCount.gameObject.transform.GetChild(0).gameObject.GetComponent<Text>();
        text.text = val.ToString();
    }
}
