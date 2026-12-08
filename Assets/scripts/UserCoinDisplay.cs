
using System;
using System.IO;
using System.Collections;
using TMPro;
using UnityEngine;

public class UserCoinDisplay : MonoBehaviour
{
    [Header("コインを表示するTextMeshPro")]
    [SerializeField] private TMP_Text coinText;

    [Header("表示するコインの種類")]
    [SerializeField] private CoinType coinType = CoinType.Oshi;

    [Header("デバッグ設定")]
    [SerializeField] private bool debugMode = true;

    [Header("自動更新間隔（秒）")]
    [SerializeField] private float refreshInterval = 0.5f;

    public enum CoinType
    {
        Investment,
        Oshi
    }

    [Serializable]
    private class UserData
    {
        public int investmentCoins;
        public int oshiCoins;
    }

    private int loadedCoins;
    private string jsonPath;
    private string lastJson;
    private Coroutine refreshCoroutine;

    private void OnEnable()
    {
        jsonPath = Path.Combine(
            Application.streamingAssetsPath,
            "user.json"
        );

        lastJson = null;

        LoadCoins();

        refreshCoroutine = StartCoroutine(AutoRefresh());
    }

    private void OnDisable()
    {
        if (refreshCoroutine != null)
        {
            StopCoroutine(refreshCoroutine);
            refreshCoroutine = null;
        }
    }

    public void LoadCoins()
    {
        jsonPath = Path.Combine(
            Application.streamingAssetsPath,
            "user.json"
        );

        if (!File.Exists(jsonPath))
        {
            Debug.LogError(
                "【JSONエラー】user.jsonが見つかりません: "
                + jsonPath
            );
            return;
        }

        try
        {
            string json = File.ReadAllText(jsonPath);

            UserData data =
                JsonUtility.FromJson<UserData>(json);

            if (data == null)
            {
                Debug.LogError(
                    "【JSONエラー】データの変換に失敗しました"
                );
                return;
            }

            int newCoins = coinType == CoinType.Investment
                ? data.investmentCoins
                : data.oshiCoins;

            if (debugMode && 
                (lastJson == null || loadedCoins != newCoins))
            {
                Debug.Log(
                    $"【コイン更新】{coinType}: " +
                    $"{loadedCoins} → {newCoins}"
                );
            }

            loadedCoins = newCoins;
            lastJson = json;

            UpdateCoinText();
        }
        catch (Exception e)
        {
            Debug.LogError(
                "【JSON読込エラー】" + e.Message
            );
        }
    }

    private void UpdateCoinText()
    {
        if (coinText == null)
        {
            Debug.LogError(
                "【表示失敗】Coin Textが設定されていません！"
            );
            return;
        }

        string newText = loadedCoins.ToString("N0");

        if (coinText.text != newText)
        {
            coinText.text = newText;
        }
    }

    private IEnumerator AutoRefresh()
    {
        while (true)
        {
            yield return new WaitForSecondsRealtime(
                Mathf.Max(0.1f, refreshInterval)
            );

            LoadCoins();
        }
    }
}
