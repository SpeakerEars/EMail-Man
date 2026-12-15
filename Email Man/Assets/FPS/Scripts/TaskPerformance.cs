using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Events;
public class TaskPerformance : MonoBehaviour
{
    public float TaskTime;
    public float MaxTaskTime;
    public HUDCode hudCode;
    public TaskObject taskObject;
    public Image progressBar;
    public bool IsDoingTask;
    public HomeConsole homeConsole;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        IsDoingTask = false;
    }

    // Update is called once per frame
    void Update()
    {
        progressBar.fillAmount = TaskTime / MaxTaskTime;
        {

        } 

    }
    public void OnTriggerStay(Collider collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            taskObject.TaskUI.SetActive(true);
            if(Keyboard.current != null && Keyboard.current.eKey.isPressed)
            {
                TaskTime += Time.deltaTime;
                if (TaskTime >= MaxTaskTime)
                {
                    //task complete
                    hudCode.MailDelivered++;
                    taskObject.TaskUI.SetActive(false);
                    TaskTime = 0;
                    homeConsole.RandomNumber = -1;
                    taskObject.TaskBubble.SetActive(false);
                }
            }
        }
        else
        {
            TaskTime = 0;
            taskObject.TaskUI.SetActive(false);
        }
    }
}
