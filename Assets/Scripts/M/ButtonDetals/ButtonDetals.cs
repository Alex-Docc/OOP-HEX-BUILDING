using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonDetals : MonoBehaviour , IPointerDownHandler, IPointerUpHandler
{
    private DetailsManager detailsManager;

    public int CountVal;

    private void Start()
    {
        detailsManager = transform.GetComponentInParent<DetailsManager>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        detailsManager.ShowInfo(CountVal);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        detailsManager.CloceInfo();
    }
}
