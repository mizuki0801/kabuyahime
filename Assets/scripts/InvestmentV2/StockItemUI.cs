using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StockItemUI : MonoBehaviour
{
    public TMP_Text companyName;
    public TMP_Text stockCode;
    public TMP_Text stockPrice;
    public TMP_Text changePercent;
    public Image companyLogo;

    public void Bind(InvestmentV2StockData data)
    {
        if (companyName) companyName.text = data.companyName;
        if (stockCode) stockCode.text = data.code;
        if (stockPrice) stockPrice.text = "--";
        if (changePercent) changePercent.text = "--";
        if (companyLogo)
        {
            Sprite logo = Resources.Load<Sprite>("StockLogos/" + data.code);
            companyLogo.sprite = logo;
            companyLogo.enabled = logo != null;
        }
    }

    public void SetQuote(float price, float change)
    {
        if (stockPrice) stockPrice.text = "¥" + price.ToString("N0");
        if (changePercent)
        {
            changePercent.text = change.ToString("+0.00;-0.00;0.00") + "%";
            changePercent.color = change > 0 ? new Color32(70,190,80,255) :
                change < 0 ? new Color32(220,70,70,255) : new Color32(80,80,80,255);
        }
    }
}
