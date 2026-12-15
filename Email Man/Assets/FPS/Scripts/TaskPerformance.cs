using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class TaskPerformance : MonoBehaviour
{
    public float TaskTime;
    public float MaxTaskTime;
    public HUDCode hudCode;
    public TaskObject taskObject;
    public Image progressBar;
    public bool IsDoingTask;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        IsDoingTask = false;
    }

    // Update is called once per frame
    void Update()
    {
        progressBar.fillAmount = TaskTime / MaxTaskTime;
        if(IsDoingTask)
        {
            TaskTime += Time.deltaTime;
            if (TaskTime >= MaxTaskTime)
            {
                //task complete
                hudCode.MailDelivered++;
                taskObject.TaskUI.SetActive(false);
                taskObject.TaskBubble.SetActive(false);
                TaskTime = 0;
            }
            taskObject.TaskUI.SetActive(true);
        } 

    }
    public void OnTriggerStay(Collider collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            taskObject.TaskUI.SetActive(true);
            if(Input.GetKeyDown(KeyCode.F))
            {
                IsDoingTask = true;
            }
            else
            {
                TaskTime = 0;
            }
        }
        else
        {
            TaskTime = 0;
            taskObject.TaskUI.SetActive(true);
        }
    }
}
