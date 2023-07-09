using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TriggerActive : MonoBehaviour
{
    private Collider2D triggerCollider;
    private void Awake()
    {
        triggerCollider = GetComponent<Collider2D>();
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
/*    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Obstacles" && other != null)
        {
            other.gameObject.SetActive(false);
            Debug.Log("2");
        }
        
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Obstacles" && other != null)
        {
            other.gameObject.SetActive(true);
            Debug.Log("1");
        }

    }*/
}
