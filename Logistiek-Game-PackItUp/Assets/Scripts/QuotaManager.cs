using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class QuotaManager : MonoBehaviour
{
    public static QuotaManager Main;

    [Header("Quota")]
    [SerializeField] private int _quota = 500;

    [Header("UI")]
    [SerializeField] private TMP_Text _quotaText;

    private bool _quotaReached = false;

    private void Awake()
    {
        Main = this;
    }

    private void Start()
    {
        UpdateQuotaUI();
    }

    public void AddQuotaProgress(int amount)
    {
        int currentMoney = MoneyManager.Main.GetMoney();

        if (currentMoney >= _quota)
        {
            CompleteQuota();
        }
        else
        {
            UpdateQuotaUI();
        }
    }

    private void UpdateQuotaUI()
    {
        _quotaText.text = "$" + MoneyManager.Main.GetMoney() + " / $" + _quota;
    }

    private void CompleteQuota()
    {
        _quotaReached = true;
        SceneManager.LoadScene("WinScene");

        _quotaText.text = "QUOTA COMPLETED!";

        Debug.Log("Quota bereikt!");
    }
}