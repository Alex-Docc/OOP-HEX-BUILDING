using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class DetailsManager : MonoBehaviour
{
    // 0 - 404
    // 1 - More profit per second
    // 2 - More chance of dying on the job
    // 3 - Mori Protection against industrial fatalities
    // 4 - Restart facility when resources are exhausted
    // 5 - Normal profit (usual) requires several workstations

    public Sprite[] detailsSprite = new Sprite[30];
    public string[] detailsInfo = new string[30];

    private Text objectPaletInfo_Text;
    private GameObject objectPaletInfo_Object;

    private List<int> objectsDetals_int = new List<int>();
    private List<GameObject> objectsDetals_object = new List<GameObject>();

    private void Start()
    {
        objectPaletInfo_Object = transform.GetChild(0).gameObject; objectPaletInfo_Object.SetActive(false);
        objectPaletInfo_Text = objectPaletInfo_Object.transform.GetChild(0).gameObject.GetComponent<Text>(); 

        for (int i = 1; i < transform.childCount; i++)
        {
            objectsDetals_object.Add(transform.GetChild(i).gameObject);
        }
    }
    public void UpdateInfoDetails(List<int> listDetals)
    {
        objectsDetals_int = listDetals;

        int count = listDetals.Count;

        for (int i = 0; i < count; i++)
        {
            objectsDetals_object[i].GetComponent<Image>().sprite = detailsSprite[listDetals[i]];
        }
    }
    public void ShowInfo(int val)
    {
        objectPaletInfo_Object.SetActive(true);

        objectPaletInfo_Text.text = detailsInfo[objectsDetals_int[val]];
    }
    public void CloceInfo()
    {
        objectPaletInfo_Object.SetActive(false);
        objectPaletInfo_Text.text = "Detail info - " ;
    }
}
