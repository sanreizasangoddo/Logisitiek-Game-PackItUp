using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class Upgrade : MonoBehaviour
{
    [SerializeField] private int _upgrades = 0;
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private Button Button1;
    [SerializeField] private int _maxUpgrade = 5;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Click()
    {
        _upgrades += 1;
    }

    // Update is called once per frame
    void Update()
    {
        
        _text.text = _upgrades.ToString() + "/5";
        if(_upgrades == _maxUpgrade)
        {
            Button1.interactable = false;
        }
        if (_upgrades >= _maxUpgrade)
        {
            _upgrades = _maxUpgrade;
            Button1.interactable = false;
        }
    }
}
