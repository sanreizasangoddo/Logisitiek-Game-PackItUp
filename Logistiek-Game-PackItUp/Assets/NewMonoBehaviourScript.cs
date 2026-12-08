using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] private GameObject UpgradeMenu;
    [SerializeField] Boolean Open = false;
    [SerializeField] private GameObject location1;
    [SerializeField] private GameObject location2;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            Open = !Open;
        }
        if (Open)
        {
            transform.position = location1.transform.position;
        }
        if (!Open)
        {
            transform.position = location2.transform.position;
        }
    }
}
