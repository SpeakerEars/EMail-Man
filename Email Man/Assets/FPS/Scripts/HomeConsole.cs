using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using System;
using Unity.FPS.Gameplay;

public class HomeConsole : MonoBehaviour
{
    public int RandomNumber;
    public SphereCollider ProximityBubble;
    public Canvas MailAssignment;
    public AudioSource PlayerAudio;
    public AudioClip ComputerChime;
    public GameObject letter;
    public TaskObject[] taskObject;
    public GameObject PlayerHand;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ProximityBubble.enabled = true;
        MailAssignment.enabled = false;
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    void OnTriggerStay(Collider collision)
    {
        MailAssignment.enabled = true;
        if(collision.gameObject.CompareTag("Player"))
        {
            MailAssignment.enabled = true;
            if(Keyboard.current != null && Keyboard.current.eKey.isPressed)
            {
                //collect mail
                letter.SetActive(false);
                PlayerAudio.PlayOneShot(ComputerChime);
                ProximityBubble.enabled = false;
                MailAssignment.enabled = false;
                RandomNumber = UnityEngine.Random.Range(1, 26);
                PlayerHand.SetActive(true);
                for (int i = 0; i < taskObject.Length; i++)
                {
                    taskObject[i].CheckForNumber();
                }
            }
        }
    }
    void OnTriggerExit(Collider collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            MailAssignment.enabled = false;
        }
    }
}
