using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseUI : MonoBehaviour
{
    VictoryUI victoryUI;
    GameObject pause;
    // Start is called before the first frame update
    void Awake()
    {
        pause = this.transform.Find("Pause").gameObject;
        pause.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && pause.activeSelf == false /*&& !victoryUI.isVictory*/)
        {
            Time.timeScale = 0;
            pause.SetActive(true);
        }
        else if(Input.GetKeyDown(KeyCode.Escape) && pause.activeSelf == true)
        {
            Time.timeScale = 1;
            pause.SetActive(false);
        }


    }
}
