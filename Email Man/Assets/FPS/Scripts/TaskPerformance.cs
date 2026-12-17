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
    public bool TaskCompleted;
    public HomeConsole homeConsole;
    public AudioSource ReceiverAudio;
    public AudioClip ReceiveSFX;
    public float Timer2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TaskCompleted = false;
    }

    // Update is called once per frame
    void Update()
    {
        progressBar.fillAmount = TaskTime / MaxTaskTime;
        if (TaskTime >= MaxTaskTime)
        {
            //task complete
            hudCode.MailDelivered++;
            taskObject.TaskUI.SetActive(false);
            homeConsole.RandomNumber = -1;
            homeConsole.letter.SetActive(true);
            homeConsole.ProximityBubble.enabled = true;
            ReceiverAudio.PlayOneShot(ReceiveSFX);
            TaskCompleted = true;
            TaskTime = 0;
            homeConsole.PlayerHand.SetActive(false);
            Timer2 += Time.deltaTime;
        }
        if(Timer2 >= 0.1f)
        {
            taskObject.TaskBubble.SetActive(false);
        }
        if(TaskCompleted)
        {
            ReceiverAudio.PlayOneShot(ReceiveSFX);
            Debug.Log("yes, it actually works, this shit is just stupid");
            TaskCompleted = false;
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

            }
        }
        else
        {
            TaskTime = 0;
            taskObject.TaskUI.SetActive(false);
        }
    }
}
