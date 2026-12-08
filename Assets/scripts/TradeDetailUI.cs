using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TradeDetailUI : MonoBehaviour
{
    [Header("取引詳細")]
    [SerializeField] private TMP_Text stockNameText;
    [SerializeField] private TMP_Text tradeDateText;

    [Header("取引種別")]
    [SerializeField] private Image tradeTypeBadge;
    [SerializeField] private TMP_Text tradeTypeText;

    [SerializeField] private Color buyColor =
        new Color32(34, 139, 34, 255);

    [SerializeField] private Color sellColor =
        new Color32(200, 50, 50, 255);

    [Header("数量")]
    [SerializeField] private TMP_Text quantityLabelText;
    [SerializeField] private TMP_Text quantityValueText;

    [Header("単価")]
    [SerializeField] private TMP_Text priceLabelText;
    [SerializeField] private TMP_Text priceValueText;

    [Header("平均取得単価・購入金額")]
    [SerializeField] private TMP_Text averagePriceLabelText;
    [SerializeField] private TMP_Text averagePriceValueText;

    [Header("実現損益")]
    [SerializeField] private Image profitPanel;
    [SerializeField] private TMP_Text realizedProfitValueText;

    [Header("背景色設定")]
    [SerializeField] private Color profitBackgroundColor =
        new Color32(170, 225, 180, 255);

    [SerializeField] private Color lossBackgroundColor =
        new Color32(245, 165, 165, 255);

    [SerializeField] private Color zeroBackgroundColor =
        new Color32(210, 210, 210, 255);

    [Header("文字色設定")]
    [SerializeField] private Color profitTextColor =
        new Color32(22, 128, 60, 255);

    [SerializeField] private Color lossTextColor =
        new Color32(200, 50, 50, 255);

    [SerializeField] private Color zeroTextColor =
        new Color32(85, 85, 85, 255);

    // 取引詳細を更新
    public void SetTradeDetails(
        string type,
        string stockName,
        string dateTime,
        int quantity,
        int price,
        float averagePurchasePrice,
        double realizedProfit)
    {
        if (type != "buy" && type != "sell")
        {
            Debug.LogWarning("不明な取引種別：" + type);
            return;
        }

        bool isBuy = type == "buy";

        SetText(stockNameText, stockName);
        SetText(tradeDateText, dateTime);

        // 取引種別
        SetText(
            tradeTypeText,
            isBuy ? "購入" : "売却"
        );

        if (tradeTypeBadge != null)
        {
            tradeTypeBadge.color =
                isBuy ? buyColor : sellColor;
        }

        // 数量
        SetText(
            quantityLabelText,
            isBuy ? "購入数量" : "売却数量"
        );

        SetText(
            quantityValueText,
            $"{quantity:N0}株"
        );

        // 単価
        SetText(
            priceLabelText,
            isBuy ? "購入単価" : "売却単価"
        );

        SetText(
            priceValueText,
            $"{price:N0}円"
        );

        // 購入・売却による表示切り替え
        if (isBuy)
        {
            SetText(
                averagePriceLabelText,
                "購入金額"
            );

            long totalPrice = (long)quantity * price;

            SetText(
                averagePriceValueText,
                $"{totalPrice:N0}円"
            );

            if (profitPanel != null)
                profitPanel.gameObject.SetActive(false);
        }
        else
        {
            SetText(
                averagePriceLabelText,
                "平均取得単価"
            );

            SetText(
                averagePriceValueText,
                $"{averagePurchasePrice:N2}円"
            );

            if (profitPanel != null)
                profitPanel.gameObject.SetActive(true);

            SetProfit(realizedProfit);
        }
    }

    // 既存の実現損益処理
    public void SetProfit(double realizedProfit)
    {
        SetText(
            realizedProfitValueText,
            $"{realizedProfit:+#,##0;-#,##0;0}円"
        );

        Color backgroundColor;
        Color textColor;

        if (realizedProfit > 0)
        {
            backgroundColor = profitBackgroundColor;
            textColor = profitTextColor;
        }
        else if (realizedProfit < 0)
        {
            backgroundColor = lossBackgroundColor;
            textColor = lossTextColor;
        }
        else
        {
            backgroundColor = zeroBackgroundColor;
            textColor = zeroTextColor;
        }

        if (profitPanel != null)
            profitPanel.color = backgroundColor;

        if (realizedProfitValueText != null)
            realizedProfitValueText.color = textColor;
    }

    private void SetText(TMP_Text target, string value)
    {
        if (target != null)
            target.text = value;
    }
}