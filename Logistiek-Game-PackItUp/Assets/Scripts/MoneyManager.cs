using UnityEngine;
using TMPro;

public class MoneyManager : MonoBehaviour
{
    // Zorgt ervoor dat andere scripts de MoneyManager kunnen gebruiken
    public static MoneyManager Main;

    [Header("Geld")]
    [SerializeField] private int _money = 0;

    private void Awake()
    {
        Main = this;
    }

    // Geld toevoegen aan het saldo
    public void AddMoney(int amount)
    {
        _money += amount;

        // Update de quota voortgang
        QuotaManager.Main.AddQuotaProgress(amount);
    }

    // Geld uitgeven aan bijvoorbeeld upgrades
    public bool SpendMoney(int amount)
    {
        if (_money >= amount)
        {
            _money -= amount;

            return true;
        }

        Debug.Log("Je hebt niet genoeg geld!");
        return false;
    }

    // Het huidige saldo opvragen
    public int GetMoney()
    {
        return _money;
    }
}
