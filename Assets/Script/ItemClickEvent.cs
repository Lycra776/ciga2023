using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class ItemClickEvent : MonoBehaviour
{
    Ray ray;
    RaycastHit hit;
    GameObject obj;
    private Transform tran;
    private Vector3 pos;      //玩家位置

    public item needItem;
    public item acquireItem;        //获得物品
    public interoperable interoperableObject;

    private bool isLock = true;
    private bool isUse = false;
    public interoperable ob;

    private void Start()
    {
        tran = GetComponent<Transform>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out hit))
            {
                obj = hit.collider.gameObject;
                print("11");
                //通过标签
                if (obj.tag == "item")
                {
                    pos = Main.S.blindPerson.transform.position;
                    if (Vector2.Distance( transform.position, pos) > 5f) return;        //距离超出无法点击
                    print(hit.collider.gameObject.name);

                    if(isUse)
                    {
                        ob = interoperable.nul;
                    }
                    else if (needItem == item.nul)       //如果没有需要的物品
                    {
                        AcquireItem(acquireItem);
                        ob = interoperableObject;
                        isUse = true;
                    }
                    else
                    {
                        foreach (item i in Main.S.itemlist)
                        {
                            if (i == needItem)
                            {
                                AcquireItem(acquireItem);
                                ob = interoperableObject;
                                isLock = false;
                            }
                        }
                        isUse = true;
                    }
                    Main.S.PlayText(ob, isLock);
                }
            }
            
        }
        //返回位置
        gameObject.transform.position = tran.position;
    }

    /// <summary>
    /// 获取物品
    /// </summary>
    /// <param name="i"></param>
    public void AcquireItem(item i)
    {
        foreach (item j in Main.S.itemlist)
        {
            if (j == i)
            {
                return;     //避免重复加
            }
        }
        Main.S.itemlist.Add(i);
    }

}
