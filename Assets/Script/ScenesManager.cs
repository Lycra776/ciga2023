using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenesManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ReLoad()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    //返回开始场景
    public void OnStartScence()
    {
        SceneManager.LoadScene(0);
    }
    //进入游戏场景
    public void OnPlayScence()
    {
        SceneManager.LoadScene(1);
    }
    //推出游戏
    public void OnExitGame()
    {
        Application.Quit();
    }
}

