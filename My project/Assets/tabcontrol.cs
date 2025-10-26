using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class tabcontrol : MonoBehaviour
{
    public Image[] tabImages;
    public GameObject[] pages;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ActivateTab(0);
    }

    // Update is called once per frame
    public void ActivateTab(int tabN)
    {
        for(int i = 0; i<pages.Length; i++)
        {
            pages[i].SetActive(false);
            tabImages[i].color = Color.grey;
        }
        pages[tabN].SetActive(true);
        tabImages[tabN].color = Color.white;
    }   
}
