using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using UnityEngine.UI;

public class StockDetailControllerV2 : MonoBehaviour
{
    public TMP_Text companyName, stockCode, stockPrice, changePercent, companyDescription;
    public GameObject chartArea, companyDescriptionPanel;
    public Button chartButton, companyButton, oneDayButton, oneWeekButton, oneMonthButton, threeMonthsButton, oneYearButton;
    public CandlestickChartRenderer chart;
    public TradeController tradeController;
    public string quoteBaseUrl = "http://localhost:8000/api/v1/quotes/";
    public string historyBaseUrl = "http://localhost:8000/api/v1/history/";
    private InvestmentV2StockData selected;
    private Coroutine quoteRoutine, historyRoutine;
    private int period;
    [Serializable] private class Quote { public float price, change_percent; }
    [Serializable] private class History { public CandleBarV2[] bars; }
    void Awake()
    {
        if(chartButton) chartButton.onClick.AddListener(ShowChart);
        if(companyButton) companyButton.onClick.AddListener(ShowCompany);
        Button[] buttons = {oneDayButton,oneWeekButton,oneMonthButton,threeMonthsButton,oneYearButton};
        for(int i=0;i<buttons.Length;i++){ int index=i; if(buttons[i]) buttons[i].onClick.AddListener(()=>SetPeriod(index)); }
        ShowChart();
    }
    public void SelectStock(InvestmentV2StockData stock)
    {
        selected=stock;
        if(tradeController) tradeController.SelectStockFromJson(stock.code, stock.companyName, stock.description);
        if(companyName) companyName.text=stock.companyName;
        if(stockCode) stockCode.text=stock.code;
        if(companyDescription) companyDescription.text=stock.description;
        if(stockPrice) stockPrice.text="--";
        if(changePercent) changePercent.text="--";
        if(quoteRoutine!=null) StopCoroutine(quoteRoutine);
        quoteRoutine=StartCoroutine(GetQuote(stock.code));
        ShowChart();
    }
    public void ShowChart(){ if(chartArea) chartArea.SetActive(true); if(companyDescriptionPanel) companyDescriptionPanel.SetActive(false); RefreshChart(); }
    public void ShowCompany(){ if(chartArea) chartArea.SetActive(false); if(companyDescriptionPanel) companyDescriptionPanel.SetActive(true); }
    public void SetPeriod(int index){period=Mathf.Clamp(index,0,4); RefreshChart();}
    private void RefreshChart(){ if(selected==null || !chart || !chart.gameObject.activeInHierarchy) return; if(historyRoutine!=null) StopCoroutine(historyRoutine); chart.Clear(); historyRoutine=StartCoroutine(GetHistory(selected.code)); }
    IEnumerator GetQuote(string code)
    {
        using(var r=UnityWebRequest.Get(quoteBaseUrl+UnityWebRequest.EscapeURL(code)))
        {
            r.timeout=15; yield return r.SendWebRequest();
            if(r.result!=UnityWebRequest.Result.Success){Debug.LogWarning(r.error);yield break;}
            Quote q=null; try{q=JsonUtility.FromJson<Quote>(r.downloadHandler.text);}catch(Exception e){Debug.LogWarning(e.Message);}
            if(q==null || q.price<=0) yield break;
            if(stockPrice) stockPrice.text="¥"+q.price.ToString("N0");
            if(changePercent){changePercent.text=q.change_percent.ToString("+0.00;-0.00;0.00")+"%";changePercent.color=q.change_percent>0?new Color32(70,190,80,255):q.change_percent<0?new Color32(220,70,70,255):Color.gray;}
        }
    }
    IEnumerator GetHistory(string code)
    {
        DateTime now=DateTime.Today;
        DateTime[] starts={now.AddDays(-7),now.AddDays(-7),now.AddMonths(-1),now.AddMonths(-3),now.AddYears(-1)};
        string[] intervals={"5m","5m","1d","1d","1d"};
        string url=historyBaseUrl+UnityWebRequest.EscapeURL(code)+"?start="+starts[period].ToString("yyyy-MM-dd")+"&end="+now.AddDays(1).ToString("yyyy-MM-dd")+"&interval="+intervals[period];
        int requestedPeriod=period;
        using(var r=UnityWebRequest.Get(url))
        {
            r.timeout=20;yield return r.SendWebRequest();
            if(r.result!=UnityWebRequest.Result.Success){Debug.LogWarning(r.error);yield break;}
            History h=null;try{h=JsonUtility.FromJson<History>(r.downloadHandler.text);}catch(Exception e){Debug.LogWarning(e.Message);}
            if(h==null || h.bars==null || h.bars.Length==0){Debug.LogWarning("No history: "+code);yield break;}
            var bars=h.bars;
            if(requestedPeriod==0){int first=bars.Length-1;string day=Day(bars[first]);while(first>0 && Day(bars[first-1])==day)first--;var last=new CandleBarV2[bars.Length-first];Array.Copy(bars,first,last,0,last.Length);bars=last;}
            yield return null;
            if(chart && chart.gameObject.activeInHierarchy) chart.Draw(bars);
        }
    }
    static string Day(CandleBarV2 b){string s=string.IsNullOrEmpty(b.date)?b.ts:b.date;return string.IsNullOrEmpty(s)?"":s.Substring(0,Math.Min(10,s.Length));}
}
