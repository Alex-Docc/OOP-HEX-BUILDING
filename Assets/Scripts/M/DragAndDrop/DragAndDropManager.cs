using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class DragAndDropManager : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler, IPointerDownHandler, IPointerUpHandler
{
    private GameObject gameObjectThis;

    private GameManager gameManager;

    private MonoBehaviour monoOder;

    private RectTransform rectTransformThis;

    private Vector3 cacheVec;

    private List<int> listDetals = new List<int>();

    private int workmansNow;
    private int levelNow;

    public bool isStartDrag;
    public bool isDropped;

    private void Start()
    {
        gameObjectThis = gameObject;
        rectTransformThis = gameObjectThis.GetComponent<RectTransform>();
    }
    private void Update()
    {
        if (!isStartDrag) { return; }
        else 
        {
            Vector3 start = transform.position;

            Vector3 screenPosition = new Vector3(
                cacheVec.x,
                cacheVec.y,
                -Camera.main.transform.position.z
            );

            Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(screenPosition);
            Vector2 endPoint = mouseWorld;
            mouseWorld.z = start.z;

            Vector2 direction = mouseWorld - start;
            float distance = direction.magnitude;

            direction.Normalize();

            RaycastHit2D hit1 = Physics2D.Raycast(
                endPoint,
                direction,
                0.01f
            );
            RaycastHit2D hit2 = Physics2D.Raycast(start, direction, distance);

            if (hit1.collider != null)
            {
                if(hit1.collider.tag == "WorkObject")
                {
                    Debug.DrawRay(start, direction * distance, Color.green);
                }
                else
                {
                    Debug.DrawRay(start, direction * distance, Color.red);
                }
            }
            if(hit2.collider != null) { Debug.DrawRay(start, direction * distance, Color.red); }
        } 
    }
    public void UpdateInfoWorkerMan(int val)
    {
        workmansNow = val;
    }
    public void UpdateInfoOfLevel(int val)
    {
        levelNow = val;
    }
    public void UpdateInfoOfObject(MonoBehaviour mono,GameManager game)
    {
        monoOder = mono;

        var type = monoOder.GetType();

        Component componentSp = GetComponent(type);

        gameManager = game;
    }
    public void UpdateInfoOfDetals(List<int> list)
    {
        listDetals = list;
    }
    public void UpdateInfoRevers_Add()
    {
       var type = monoOder.GetType();
       
       Component componentSp = GetComponent(type);
       
       var method1 = componentSp.GetType().GetMethod("AddWorker");
       method1.Invoke(componentSp, new object[] { 1 });

       var method2 = componentSp.GetType().GetMethod("GetInfoWorker");
       var workerInt = method2.Invoke(componentSp,null);

       workmansNow = (int)workerInt;
    }
    public void UpdateInfoRevers_Remove()
    {
       var type = monoOder.GetType();
       
       Component componentSp = GetComponent(type);
       
       var method = componentSp.GetType().GetMethod("RemoveWorker");
       method.Invoke(componentSp, new object[] { 1 });

       var method2 = componentSp.GetType().GetMethod("GetInfoWorker");
       var workerInt = method2.Invoke(componentSp, null);

       workmansNow = (int)workerInt;
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (workmansNow <= 0)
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
        cacheVec = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if(isDropped == true)
        {
            
        }
        else
        {
                 
        }

        isStartDrag = false;
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        rectTransformThis.DOScale(0.04f, 0.04f);
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        rectTransformThis.DOScale(0.038f, 0.04f);
        gameManager.UpdateInfoOfDetails(listDetals);
    }
    public void OnDrop(PointerEventData eventData)
    {
        isDropped = false;

        GameObject Obj_1 = eventData.pointerDrag;
        GameObject Obj_2 = eventData.pointerEnter;

        if (Obj_2 != null)
        {
            DragAndDropManager dragAndDropS2 = Obj_2.GetComponentInParent<DragAndDropManager>();
            DragAndDropManager dragAndDropS1 = Obj_1.GetComponentInParent<DragAndDropManager>();

            if (Obj_1 != null)
            {
                if (dragAndDropS2 != null)
                {
                    if (!dragAndDropS2.IsStartOrNot())
                    {
                        if (dragAndDropS1.workmansNow > 0)
                        {
                            if (levelNow <= gameManager.GetInfoLevel())
                            {
                                Obj_1.GetComponent<DragAndDropManager>().UpdateInfoRevers_Remove();
                                dragAndDropS2.UpdateInfoRevers_Add();

                                isDropped = true;

                                Debug.Log("Ѕыл уложен в €чейку");
                            }
                        }
                    }
                    else
                    {
                        Debug.Log("Ѕыл уложен обратно Ѕлизко");
                    }
                }
            }
        }
    }
}
