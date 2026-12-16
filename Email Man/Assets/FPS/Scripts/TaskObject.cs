using UnityEngine;

public class TaskObject : MonoBehaviour
{
    public GameObject TaskBubble;
    public GameObject TaskUI;
    public GameObject DirectionArrow;
    public int TaskNumber;
    public HomeConsole homeConsole;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TaskBubble.SetActive(false);
        TaskUI.SetActive(false);
        DirectionArrow.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if(homeConsole.RandomNumber != TaskNumber)
        {
            TaskBubble.SetActive(false);
            DirectionArrow.SetActive(false);
        }
    }
    public void CheckForNumber()
    {
        if (homeConsole.RandomNumber == TaskNumber)
        {
            TaskBubble.SetActive(true);
            DirectionArrow.SetActive(true);
        }

    }
}
