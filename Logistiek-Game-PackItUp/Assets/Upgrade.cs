using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class Upgrade : MonoBehaviour
{
    [SerializeField] private int Upgrades = 0;
    [SerializeField] private TextMeshProUGUI Text;
    [SerializeField] private Button Button1;
    [SerializeField] private int MaxUpgrade = 5;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Click()
    {
        Upgrades += 1;
    }

    // Update is called once per frame
    void Update()
    {
        
        Text.text = Upgrades.ToString() + "x";
        if(Upgrades == MaxUpgrade)
        {
            Button1.interactable = false;
        }
        if (Upgrades >= MaxUpgrade)
        {
            Upgrades = MaxUpgrade;
            Button1.interactable = false;
        }
    }
}
