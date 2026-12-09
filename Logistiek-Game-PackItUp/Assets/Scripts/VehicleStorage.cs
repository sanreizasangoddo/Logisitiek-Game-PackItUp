
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class VehicleStorage : MonoBehaviour
{
    [Header("Opslagcapaciteit")]
    [SerializeField] private int _maxCapacity = 1;

    // Houdt bij welke producten in het voertuig zitten
    private List<string> _products = new List<string>();

    [Header("UI")]
    [SerializeField] private TMP_Text _storageText;

    private void Start()
    {
        UpdateStorageUI();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            AddProduct("TestProduct");
        }
    }

    // Product toevoegen aan het voertuig
    public bool AddProduct(string productName)
    {
        // Controleer of er nog ruimte beschikbaar is
        if (_products.Count >= _maxCapacity)
        {
            StartCoroutine(ShowStorageFull());
            Debug.Log("Het voertuig zit vol!");
            return false;
        }

        // Voeg het product toe
        _products.Add(productName);

        Debug.Log(productName + " is opgehaald!");

        UpdateStorageUI();
        return true;
    }

    // Product verwijderen bij een bezorging
    public bool RemoveProduct(string productName)
    {
        // Controleer of het product in het voertuig zit
        if (_products.Contains(productName))
        {
            _products.Remove(productName);

            Debug.Log(productName + " is bezorgd!");

            UpdateStorageUI();
            return true;
        }

        Debug.Log("Dit product zit niet in het voertuig!");
        return false;
    }

    // Opslagcapaciteit vergroten
    public void UpgradeStorage(int extraCapacity)
    {
        _maxCapacity += extraCapacity;

        Debug.Log("Nieuwe opslagcapaciteit: " + _maxCapacity);

        UpdateStorageUI();
    }

    // De opslagruimte op het scherm bijwerken
    private void UpdateStorageUI()
    {
        if (_storageText != null)
        {
            _storageText.color = Color.white;
            _storageText.text = "Opslag: " + _products.Count + " / " + _maxCapacity;
        }
    }

    private IEnumerator ShowStorageFull()
    {
        _storageText.color = Color.red;
        _storageText.text = "Opslag: VOL!";

        yield return new WaitForSeconds(1f);

        UpdateStorageUI();
    }

    // Huidige opslagcapaciteit opvragen
    public int GetMaxCapacity()
    {
        return _maxCapacity;
    }

    // Huidige hoeveelheid producten opvragen
    public int GetCurrentCapacity()
    {
        return _products.Count;
    }
}
