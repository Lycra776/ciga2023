using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class VictoryUI : MonoBehaviour
{
    public bool isVictory;
    GameObject vectoryUI;

    private void Awake()
    {
        isVictory = false;
        vectoryUI = this.transform.Find("VictoryUI").gameObject;
        vectoryUI.SetActive(false);
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        /*if (Input.GetKeyDown(KeyCode.Space))
        {
            ShowVictory();
        }*/
    }
    public void ShowVictory()
    {
        isVictory=true;
        vectoryUI.SetActive(true);

    }
}
