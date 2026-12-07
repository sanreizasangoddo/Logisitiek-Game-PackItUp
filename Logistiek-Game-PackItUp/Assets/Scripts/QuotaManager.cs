
using UnityEngine;
using TMPro;

public class QuotaManager : MonoBehaviour
{
    public static QuotaManager Main;

    [Header("Quota")]
    [SerializeField] private int _quota = 500;
    private int _earnedMoney = 0;

    [Header("UI")]
    [SerializeField] private TMP_Text _quotaText;
    [SerializeField] private GameObject _winPanel;

    private bool _quotaReached = false;

    private void Awake()
    {
        Main = this;
    }

    private void Start()
    {
        // Verberg het win-scherm bij het starten
        _winPanel.SetActive(false);

        UpdateQuotaUI();
    }

    private void Update()
    {
        // TEST: Druk op P om 50 dollar te verdienen
        if (Input.GetKeyDown(KeyCode.P))
        {
            MoneyManager.Main.AddMoney(50);
        }
    }

    // Quota voortgang verhogen
    public void AddQuotaProgress(int amount)
    {
        if (_quotaReached)
            return;

        _earnedMoney += amount;

        if (_earnedMoney >= _quota)
        {
            _earnedMoney = _quota;
            CompleteQuota();
        }

        UpdateQuotaUI();
    }

    // Quota tekst bijwerken
    private void UpdateQuotaUI()
    {
        if (_quotaText != null)
        {
            _quotaText.text = "$" + _earnedMoney + " / $" + _quota;
        }
    }

    // Win-scherm openen
    private void CompleteQuota()
    {
        _quotaReached = true;

        _winPanel.SetActive(true);
    }
}
