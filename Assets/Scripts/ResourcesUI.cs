using System;
using TMPro;
using UnityEngine;

public class ResourcesUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _moneyText;
    [SerializeField] private TextMeshProUGUI _happinessText;
    [SerializeField] private TextMeshProUGUI _citizensText;

    public void UpdateUI(int money, int happiness, int citizens)
    {
        _moneyText.text = "деньги: " + money.ToString();
        _happinessText.text = "довольство: " + happiness.ToString();
        _citizensText.text = "население: " + citizens.ToString();
    }
}
