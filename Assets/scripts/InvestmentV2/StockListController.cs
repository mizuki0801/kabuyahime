using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;

[Serializable]
public class InvestmentV2StockData
{
    public string code, ticker, companyName, industry, description;
}

public class StockListController : MonoBehaviour
{
    [Serializable] private class StockFile { public InvestmentV2StockData[] stocks; }
    [Serializable] private class Quote { public float price; public float change_percent; }
    public StockDetailControllerV2 detailController;
    public TMP_InputField searchInput;
    public Transform content;
    public StockItemUI stockItemPrefab;
    public string jsonFileName = "stocks.json";
    public string quoteBaseUrl = "http://localhost:8000/api/v1/quotes/";
    private readonly List<InvestmentV2StockData> stocks = new List<InvestmentV2StockData>();
    private readonly List<StockItemUI> items = new List<StockItemUI>();

    private IEnumerator Start()
    {
        if (!content || !stockItemPrefab) { Debug.LogError("StockList: Content / Prefab missing"); yield break; }
        string path = Path.Combine(Application.streamingAssetsPath, jsonFileName);
        string json;
        try { json = File.ReadAllText(path); }
        catch (Exception e) { Debug.LogError("StockList: " + e.Message); yield break; }
        StockFile data;
        try { data = JsonUtility.FromJson<StockFile>(json); }
        catch (Exception e) { Debug.LogError("StockList JSON: " + e.Message); yield break; }
        if (data == null || data.stocks == null) { Debug.LogError("StockList: stocks missing"); yield break; }
        foreach (var stock in data.stocks)
        {
            if (stock == null || string.IsNullOrWhiteSpace(stock.code)) continue;
            var item = Instantiate(stockItemPrefab, content);
            item.gameObject.SetActive(true);
            item.Bind(stock);
            var selected = stock;
            var button = item.GetComponent<UnityEngine.UI.Button>();
            if (button && detailController) button.onClick.AddListener(() => detailController.SelectStock(selected));
            stocks.Add(stock);
            items.Add(item);
        }
        if (detailController && stocks.Count > 0) detailController.SelectStock(stocks[0]);
        if (searchInput) { searchInput.onValueChanged.AddListener(Filter); Filter(searchInput.text); }
        for (int i = 0; i < items.Count; i++) yield return GetQuote(stocks[i].code, items[i]);
    }

    private IEnumerator GetQuote(string code, StockItemUI item)
    {
        using (var request = UnityWebRequest.Get(quoteBaseUrl + UnityWebRequest.EscapeURL(code)))
        {
            request.timeout = 10;
            yield return request.SendWebRequest();
            if (request.result != UnityWebRequest.Result.Success) { Debug.LogWarning(code + ": " + request.error); yield break; }
            Quote quote = null;
            try { quote = JsonUtility.FromJson<Quote>(request.downloadHandler.text); }
            catch (Exception e) { Debug.LogWarning(code + ": " + e.Message); }
            if (quote != null && quote.price > 0 && item) item.SetQuote(quote.price, quote.change_percent);
        }
    }

    private void Filter(string query)
    {
        query = (query ?? "").Trim();
        for (int i = 0; i < items.Count; i++)
        {
            var s = stocks[i];
            items[i].gameObject.SetActive(Matches(s.companyName, query) || Matches(s.code, query) || Matches(s.industry, query));
        }
    }
    private static bool Matches(string value, string query) => (value ?? "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
    private void OnDestroy() { if (searchInput) searchInput.onValueChanged.RemoveListener(Filter); }
}
