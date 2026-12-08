using UnityEngine;

public class Delivery : MonoBehaviour
{
    public void CompleteDelivery()
    {
        // Geef de speler 50 euro
        MoneyManager.Main.AddMoney(50);

        // Voeg 50 euro toe aan de quota voortgang
        QuotaManager.Main.AddQuotaProgress(50);

        Debug.Log("Bestelling succesvol bezorgd!");
    }
}