using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class menucontroller : MonoBehaviour
{
    public GameObject menuCanva;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        menuCanva.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.tabKey.wasPressedThisFrame)
        {
            menuCanva.SetActive(!menuCanva.activeSelf);
        }
    }
}
