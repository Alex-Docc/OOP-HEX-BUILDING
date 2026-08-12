using System.Runtime.InteropServices.WindowsRuntime;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class DragAndDropManager : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    private GameObject gameObjectThis;
    private MonoBehaviour monoOder;

    private int workmansNow;

    public bool isStartDrag;
    public bool isDropped;

    private void Start()
    {
        gameObjectThis = GetComponent<GameObject>();
    }
    public void UpdateInfoOfObject(MonoBehaviour mono,int workmans)
    {
        workmansNow = workmans;

        monoOder = mono;

        var type = mono.GetType();

        Component componentSp = GetComponent(type);
    }
    public void UpdateInfoRevers_Add()
    {
       //var type = monoOder.GetType();
       //
       //Component componentSp = GetComponent(type);
       //
       //var method = componentSp.GetType().GetMethod("AddWorker"); 
       //
       //method.Invoke(componentSp, null);
    }
    public void UpdateInfoRevers_Remove()
    {
       // var type = monoOder.GetType();
       //
       // Component componentSp = GetComponent(type);
       //
       // var method = componentSp.GetType().GetMethod("RemoveWorker");
       //
       // method.Invoke(componentSp, null);
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        if(workmansNow <= 0)
        {
            ///
        }
        else
        {
            isStartDrag = true;
        }
    }
    public bool IsStartOrNot()
    {
        return isStartDrag;
    }
    public void OnDrag(PointerEventData eventData)
    {
       
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if(isDropped == true)
        {
            
        }
        else
        {
            Debug.Log("Возврат на место");

            isStartDrag = false;
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        isDropped = false;

        GameObject Obj_1 = eventData.pointerDrag;
        GameObject Obj_2 = eventData.pointerEnter;

        if (eventData.pointerEnter != null)
        {
            Debug.Log(eventData.pointerEnter.name);

            DragAndDropManager dragAndDropS2 = Obj_2.GetComponentInParent<DragAndDropManager>();

            if (dragAndDropS2 != null)
            {
                if(!dragAndDropS2.IsStartOrNot())
                {
                    this.UpdateInfoRevers_Remove();
                    dragAndDropS2.UpdateInfoRevers_Add();

                    isDropped = true;

                    Debug.Log("Был уложен в ячейку");
                }
                else
                {
                    Debug.Log("Был уложен обратно Далеко");
                }
            }
            else
            {
                Debug.Log("Был уложен обратно Близко");
            }
        }
    }
}
