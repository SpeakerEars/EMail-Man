using System.Security.Cryptography;
using UnityEngine;

public class Billboard : MonoBehaviour
{
    public bool mirrorText = false;
    RectTransform mirror;
    public Transform camera1;
    public Transform self;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mirror = GetComponent<RectTransform>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(Camera.main.transform.position);
        if (mirrorText)
        {
            mirror.localScale = new Vector3(-0.01f, 0.01f, 0.01f);
        }
        Vector3 distance = self.position - camera1.position;
        self.localScale = distance * 2;
    }
}
