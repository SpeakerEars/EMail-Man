using UnityEngine;

public class TaskObject : MonoBehaviour
{
    public GameObject TaskBubble;
    public GameObject TaskUI;
    public int TaskNumber;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TaskBubble.SetActive(false);
        TaskUI.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
