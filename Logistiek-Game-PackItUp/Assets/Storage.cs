using TMPro;
using UnityEngine;

public class NewMonoBehaviourScript1 : MonoBehaviour
{
    [SerializeField] private int _maxCapacity = 100;
    [SerializeField] private int _upgradeCapacity = 50;
    [SerializeField] private int _storedItem = 0;
    [SerializeField] private TextMeshProUGUI _text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Upgrade()
    {
        _maxCapacity = _maxCapacity + _upgradeCapacity;
     
    }

    // Update is called once per frame
    void Update()
    {
        _text.text = _storedItem.ToString() + "/" + _maxCapacity;
        if (_storedItem > _maxCapacity)
        {
            _storedItem = _maxCapacity;
        }
    }
}
