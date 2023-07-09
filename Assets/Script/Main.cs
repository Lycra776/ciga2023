using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 物品
/// </summary>
public enum item
{
    nul,
    dianYuanXian,          //电源线
    yaoShi,
    yaShua,
    zhanHuaPin,
    jianGuo,
    qiaoGun
}

/// <summary>
/// 可交互
/// </summary>
public enum interoperable { 
    nul,        //重复点击以搜索地点
    start,
    diannao,
    laoshudong,
    shangsuogui,
    zuozi,
    mimagui,
    shafa,
    sigui,
    shudui,
    deng1,
    deng2,
    deng3,
    door,
    end
}

[System.Serializable]
public class interoperableDialogue
{
    public interoperable obj;
    public string[] Dialogue;
}

public class Main : MonoBehaviour
{
    public static Main S;

    [Header("Set in Inspector")]
    public List<item> itemlist = new List<item>();
    public GameObject blindPerson;
    public interoperableDialogue[] interoperableDialogues;
    public Text t;

    private void Start()
    {
        S = this;
        blindPerson = GameObject.Find("CM vcam1");

        PlayText(interoperable.start, true);
        
    }

    public void PlayText(interoperable ob, bool islock)
    {
        if (islock)
        {
            t.text = interoperableDialogues[(int)ob].Dialogue[0];
        }
        else
        {
            t.text = interoperableDialogues[(int)ob].Dialogue[1];
        }
    }
}
