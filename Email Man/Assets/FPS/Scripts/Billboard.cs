using System.Security.Cryptography;
using UnityEngine;

public class Billboard : MonoBehaviour
{
    public bool mirrorText = false;
    RectTransform mirror;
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
    }
}
