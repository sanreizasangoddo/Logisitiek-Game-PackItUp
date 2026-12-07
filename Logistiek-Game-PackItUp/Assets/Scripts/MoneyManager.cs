using UnityEngine;
using TMPro;

public class MoneyManager : MonoBehaviour
{
    // Zorgt ervoor dat andere scripts de MoneyManager kunnen gebruiken
    public static MoneyManager Main;

    [Header("Geld")]
    [SerializeField] private int _money = 0;

    [Header("UI")]
    [SerializeField] private TMP_Text _moneyText;

    private void Awake()
    {
        Main = this;
    }

    private void Start()
    {
        UpdateMoneyUI();
    }

    // Geld toevoegen aan het saldo
    public void AddMoney(int amount)
    {
        _money += amount;

        UpdateMoneyUI();

        // Update de quota voortgang
        QuotaManager.Main.AddQuotaProgress(amount);
    }

    // Geld uitgeven aan bijvoorbeeld upgrades
    public bool SpendMoney(int amount)
    {
        if (_money >= amount)
        {
            _money -= amount;
            UpdateMoneyUI();

            return true;
        }

        Debug.Log("Je hebt niet genoeg geld!");
        return false;
    }

    // Het geld op het scherm bijwerken
    private void UpdateMoneyUI()
    {
        if (_moneyText != null)
        {
            _moneyText.text = "$ " + _money;
        }
    }

    // Het huidige saldo opvragen
    public int GetMoney()
    {
        return _money;
    }
}
