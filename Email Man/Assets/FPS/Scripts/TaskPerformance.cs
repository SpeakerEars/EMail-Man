using UnityEngine;
using UnityEngine.InputSystem;
public class TaskPerformance : MonoBehaviour
{
    public float TaskTime;
    public float MaxTaskTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnTriggerStay(Collider collision)
    {
        if(collision.gameObject.CompareTag("player"))
        {
            if(Input.GetKey(KeyCode.E))
            {
                TaskTime += Time.deltaTime;
                if (TaskTime >= MaxTaskTime)
                {
                    //task complete
                    
                }
            }
            else
            {
                TaskTime = 0;
            }
        }
        else
        {
            TaskTime = 0;
        }
    }
}
