using TMPro;
using UnityEngine;

public class HUDCode : MonoBehaviour
{
    public int MailDelivered;
    public TextMeshProUGUI MailDeliveredText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        MailDeliveredText.text = $"Mail Delivered: {MailDelivered}".ToString();
    }
}
