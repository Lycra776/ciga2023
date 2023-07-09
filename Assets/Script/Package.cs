using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class Package : MonoBehaviour
{
    public item myItemName;
    GameObject item;

    private void Awake()
    {
        item = this.transform.Find("item").gameObject;
        item.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

        foreach (item i in Main.S.itemlist)
        {
            if (i == myItemName)
            {
                GameObject item = this.transform.Find("item").gameObject;
                item.SetActive(true);
            }
        }

    }
}
