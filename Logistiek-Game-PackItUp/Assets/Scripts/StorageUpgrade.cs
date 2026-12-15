
using UnityEngine;

public class StorageUpgrade : MonoBehaviour
{
    [Header("Upgrade instellingen")]
    [SerializeField] private VehicleStorage _vehicleStorage;

    [SerializeField] private int _upgradeCost = 100;
    [SerializeField] private int _extraCapacity = 1;

    // Opslagupgrade kopen
    public void BuyStorageUpgrade()
    {
        // Controleer of de speler genoeg geld heeft
        if (MoneyManager.Main.SpendMoney(_upgradeCost))
        {
            // Vergroot de opslagcapaciteit
            _vehicleStorage.UpgradeStorage(_extraCapacity);

            Debug.Log("Opslagupgrade gekocht!");
        }
        else
        {
            Debug.Log("Je hebt niet genoeg geld!");
        }
    }
}
