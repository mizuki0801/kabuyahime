using UnityEngine;
using UnityEngine.UI;

public class TradePanelControllerV2 : MonoBehaviour
{
    [Header("Panels")]
    public GameObject buyOrderPanel;
    public GameObject holdingsPanel;
    public GameObject sellOrderPanel;

    [Header("Buttons")]
    public Button buyButton;
    public Button holdingButton;
    public Button backButton;
    public Button cancelButton;

    [Header("Trade Controller")]
    public TradeController tradeController;

    private void Start()
    {
        if (buyButton != null)
            buyButton.onClick.AddListener(ShowBuy);

        if (holdingButton != null)
            holdingButton.onClick.AddListener(ShowHoldings);

        if (backButton != null)
            backButton.onClick.AddListener(ShowHoldings);

        if (cancelButton != null)
            cancelButton.onClick.AddListener(ShowBuy);

        ShowBuy();
    }

    public void ShowBuy()
    {
        SetPanel(true, false, false);

        if (tradeController != null)
            tradeController.RefreshCoins();
    }

    public void ShowHoldings()
    {
        SetPanel(false, true, false);

        if (tradeController != null)
            tradeController.RefreshHoldingsList();
    }

    public void ShowSell()
    {
        SetPanel(false, false, true);
    }

    private void SetPanel(bool buy, bool holdings, bool sell)
    {
        buyOrderPanel.SetActive(buy);
        holdingsPanel.SetActive(holdings);
        sellOrderPanel.SetActive(sell);
    }
}