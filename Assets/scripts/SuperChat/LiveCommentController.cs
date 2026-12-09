
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LiveCommentController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_InputField commentInput;
    [SerializeField] private Button sendButton;
    [SerializeField] private RectTransform commentContent;
    [SerializeField] private TMP_Text commentPrefab;

    [Header("User Settings")]
    [SerializeField] private string userName = "あなた";

    [Header("AI Character")]
    [SerializeField] private string aiCharacterName = "博多香";

    [SerializeField] private CustomizeCharacterData[] characters;

    [Serializable]
    private class CharacterSelectionData
    {
        public string selectedCharacter = "character_000";
    }

    [Header("AI API Settings")]
    [SerializeField] private AIAPIManager aiAPIManager;
    [SerializeField] private string userId = "test_user";
    private bool isAIRequesting;

    [Header("Test Settings")]
    [SerializeField] private bool enableTestAIReply = false;

    [Header("SuperChat")]
    [SerializeField] private RectTransform giftGrid;
    [SerializeField] private Color selectedGiftColor =
        new Color(1f, 0.82f, 0.35f, 1f);

    [Header("SuperChat Effects")]
    [SerializeField] private WeddingCakeEffect weddingCakeEffect;
    [SerializeField] private DiamondRingEffect diamondRingEffect;
    [SerializeField] private HeroSwordEffect heroSwordEffect;
    [SerializeField] private InvestmentCrownEffect investmentCrownEffect;
    [SerializeField] private InvestmentPCEffect investmentPCEffect;
    [SerializeField] private FlowerBouquetEffect flowerBouquetEffect;
    [SerializeField] private HeartMouseEffect heartMouseEffect;
    [SerializeField] private MoneyRainEffect moneyRainEffect;
    [SerializeField] private StockIconEffect stockIconEffect;

    private readonly string[] stockIconThanks =
    {
        "株価アイコンありがとう！一緒に投資の勉強を頑張ろうね♡",
        "素敵なアイコンをありがとう！今日も一緒に学ぼうね！",
        "応援ありがとう！もっと投資に詳しくなろうね♡",
        "わぁ、株価アイコンだ！プレゼントありがとう！"
    };

    private readonly string[] moneyRainThanks =
    {
        "わぁ、お札がいっぱい！素敵なプレゼントをありがとう♡",
        "お札の雨だ！応援してくれてありがとう！",
        "たくさんの贈り物、嬉しいよ！一緒に勉強を頑張ろうね！",
        "素敵なお札の束をありがとう！元気をもらったよ♡"
    };

    private readonly string[] heartMouseThanks =
    {
        "可愛いハートをありがとう！とっても嬉しいよ♡",
        "たくさんのハート、しっかり受け取ったよ！",
        "わぁ、可愛いプレゼント！応援ありがとう♡",
        "ハートのおかげで元気が出たよ！一緒に頑張ろうね！"
    };

    private readonly string[] flowerBouquetThanks =
    {
        "こんなに綺麗なお花をもらえて嬉しいよ♡",
        "色とりどりのお花、見ているだけで幸せになるね！",
        "わぁ、綺麗な花束！大切に飾るね♡",
        "お花に元気をもらったよ！これからも一緒に頑張ろうね！"
    };

    private readonly string[] investmentPCThanks =
    {
        "これで一緒にもっと投資の勉強ができるね♡",
        "素敵なPCだね！これからも一緒に学ぼう！",
        "株価をチェックするのが楽しみになったよ！ありがとう♡",
        "頼もしいプレゼントだね！大切に使うよ！"
    };

    private readonly string[] investmentCrownThanks =
    {
        "素敵な王冠をありがとう！とっても嬉しいよ♡",
        "キラキラの王冠、ありがとう！大切にするね！",
        "わぁ、投資の王冠だ！応援ありがとう♡",
        "素敵なプレゼントをありがとう！これからも一緒に学ぼうね！"
    };

    private readonly string[] heroSwordThanks =
    {
        "わぁ、勇者の剣！これがあればどんな冒険も乗り越えられそう！ありがとう♡",
        "頼もしい贈り物をありがとう！一緒に新しい冒険に出かけようね！",
        "伝説の剣みたいで素敵！あなたの応援が私の力になるよ♡",
        "こんなにかっこいい剣をありがとう！大切にするね！"
    };

    private readonly string[] diamondRingThanks =
    {
        "こんなに綺麗な指輪をもらえるなんて……！ずっと大切にするね♡",
        "キラキラしていて素敵！あなたからの贈り物、本当に嬉しいよ♡",
        "わぁ、ダイヤの指輪！こんな特別なプレゼントをありがとう♡",
        "素敵な指輪にびっくりしちゃった！大切な思い出にするね♡"
    };

    private readonly string[] weddingCakeThanks =
    {
        "わぁ……！こんなに素敵なウェディングケーキをありがとう！本当に幸せです♡",
        "こんな豪華なプレゼントをもらえるなんて夢みたい！これからもずっと一緒にいようね♡",
        "ありがとう！あなたからの特別な贈り物、一生忘れないよ♡",
        "えっ！？ウェディングケーキ！？嬉しすぎて言葉にできないよ！本当にありがとう♡"
    };

    [Header("Coin Settings")]
    [SerializeField] private TMP_Text coinBalanceText;
    [SerializeField] private TMP_Text selectedGiftPriceText;

    [Header("Gift Prices (GiftGrid Order)")]
    private int[] giftPrices =
    {
        50, 100, 500, 1000, 2500, 5000,
        10000, 20000, 40000, 45000, 60000, 100000
    };

    [Header("Settings")]
    [SerializeField] private int maxComments = 30;

    [Serializable]
    private class UserData
    {
        public int investmentCoins;
        public int oshiCoins;
    }

    private readonly Queue<GameObject> comments = new();
    private readonly List<Button> giftButtons = new();
    private readonly Dictionary<Button, Color> originalColors = new();

    private Button selectedGift;
    private int selectedGiftIndex = -1;

    private int currentCoins;
    private UserData userData;
    private string savePath;

    private void Start()
    {
        savePath = Path.Combine(
            Application.streamingAssetsPath,
            "user.json"
        );

        if (aiAPIManager == null)
            aiAPIManager = FindFirstObjectByType<AIAPIManager>();

        LoadSelectedCharacterName();
        LoadUserData();
        UpdateCoinUI();

        if (sendButton != null)
            sendButton.onClick.AddListener(SendComment);

        if (commentInput != null)
            commentInput.onSubmit.AddListener(OnSubmit);

        SetupGiftButtons();
    }

    private void LoadSelectedCharacterName()
    {
        try
        {
            string path = Path.Combine(Application.streamingAssetsPath, "customize.json");
            CharacterSelectionData data = File.Exists(path)
                ? JsonUtility.FromJson<CharacterSelectionData>(File.ReadAllText(path))
                : new CharacterSelectionData();
            string id = data != null ? data.selectedCharacter : "character_000";
            if (characters == null || characters.Length == 0)
            {
                Debug.LogWarning("[会話キャラクター] Charactersが未登録です");
                return;
            }
            CustomizeCharacterData selected = Array.Find(characters,
                c => c != null && c.characterId == id && c.live2DModel != null);
            if (selected == null)
                selected = Array.Find(characters, c => c != null && c.live2DModel != null);
            if (selected == null || string.IsNullOrWhiteSpace(selected.characterName))
            {
                Debug.LogWarning("[会話キャラクター] 名前またはモデルが未登録です");
                return;
            }
            aiCharacterName = selected.characterName;
            Debug.Log("[会話キャラクター] " + aiCharacterName);
        }
        catch (Exception e)
        {
            Debug.LogWarning("[会話キャラクター読込失敗] " + e.Message);
        }
    }

    private void LoadUserData()
    {
        string defaultPath = Path.Combine(
            Application.streamingAssetsPath,
            "user.json"
        );

        try
        {
            string loadPath = File.Exists(savePath)
                ? savePath
                : defaultPath;

            if (!File.Exists(loadPath))
            {
                Debug.LogError(
                    "【JSONエラー】user.jsonが見つかりません: "
                    + loadPath
                );

                userData = new UserData();
                currentCoins = 0;
                return;
            }

            string json = File.ReadAllText(loadPath);

            userData = JsonUtility.FromJson<UserData>(json);

            if (userData == null)
            {
                Debug.LogError("【JSONエラー】データが不正です");
                userData = new UserData();
            }

            currentCoins = Mathf.Max(0, userData.oshiCoins);

            Debug.Log(
                $"【推し活コイン読込成功】{currentCoins} / {loadPath}"
            );
        }
        catch (Exception e)
        {
            Debug.LogError(
                "【JSON読込失敗】" + e.Message
            );

            userData = new UserData();
            currentCoins = 0;
        }
    }

    private bool SaveUserData()
    {
        if (userData == null)
            return false;

        try
        {
            // 保存直前に最新のデータを取得し、
            // 他の項目をなるべく保持する
            if (File.Exists(savePath))
            {
                string latestJson = File.ReadAllText(savePath);

                UserData latestData =
                    JsonUtility.FromJson<UserData>(latestJson);

                if (latestData != null)
                    userData = latestData;
            }

            userData.oshiCoins = currentCoins;

            string json = JsonUtility.ToJson(userData, true);

            Directory.CreateDirectory(
                Application.streamingAssetsPath
            );

            File.WriteAllText(savePath, json);

            Debug.Log(
                $"【推し活コイン保存成功】{currentCoins}"
            );

            return true;
        }
        catch (Exception e)
        {
            Debug.LogError(
                "【JSON保存失敗】" + e.Message
            );

            return false;
        }
    }

    private void SetupGiftButtons()
    {
        if (giftGrid == null)
        {
            Debug.LogWarning("GiftGridが未設定です。");
            return;
        }

        if (giftPrices == null ||
            giftPrices.Length != giftGrid.childCount)
        {
            Debug.LogWarning(
                "ギフト数と価格設定の数が一致していません。"
            );
        }

        for (int i = 0; i < giftGrid.childCount; i++)
        {
            Button button =
                giftGrid.GetChild(i).GetComponent<Button>();

            if (button == null)
                continue;

            giftButtons.Add(button);

            Image image = button.GetComponent<Image>();

            if (image != null)
                originalColors[button] = image.color;

            Button currentButton = button;
            int currentIndex = i;

            button.onClick.AddListener(
                () => SelectGift(currentButton, currentIndex)
            );
        }
    }

    private void SelectGift(Button button, int index)
    {
        if (selectedGift == button)
        {
            ClearGiftSelection();
            return;
        }

        ClearGiftSelection();

        selectedGift = button;
        selectedGiftIndex = index;

        Image image = button.GetComponent<Image>();

        if (image != null)
            image.color = selectedGiftColor;

        UpdateCoinUI();
    }

    private void ClearGiftSelection()
    {
        if (selectedGift != null)
        {
            Image image = selectedGift.GetComponent<Image>();

            if (image != null &&
                originalColors.TryGetValue(
                    selectedGift, out Color color))
            {
                image.color = color;
            }
        }

        selectedGift = null;
        selectedGiftIndex = -1;

        UpdateCoinUI();
    }

    private int GetGiftPrice(int index)
    {
        if (giftPrices == null ||
            index < 0 ||
            index >= giftPrices.Length)
        {
            return -1;
        }

        return giftPrices[index];
    }

    private void UpdateCoinUI()
    {
        if (coinBalanceText != null)
        {
            coinBalanceText.text =
                currentCoins.ToString("N0");
        }

        if (selectedGiftPriceText != null)
        {
            int price = GetGiftPrice(selectedGiftIndex);

            selectedGiftPriceText.text =
                price >= 0
                    ? price.ToString("N0") + " コイン"
                    : "";
        }
    }

    private void OnSubmit(string value)
    {
        SendComment();
    }

    public void SendComment()
    {
        string message = commentInput != null
            ? commentInput.text.Trim()
            : "";

        bool hasMessage = !string.IsNullOrEmpty(message);
        bool hasGift = selectedGift != null;
        bool isWeddingCake = hasGift && selectedGift.gameObject.name == "Cake";
        bool isDiamondRing = hasGift && selectedGift.gameObject.name == "Fingerring";
        bool isHeroSword = hasGift && selectedGift.gameObject.name == "Soud";
        bool isInvestmentCrown = hasGift && selectedGift.gameObject.name == "King";
        bool isInvestmentPC = hasGift && selectedGift.gameObject.name == "PC";
        bool isFlowerBouquet = hasGift && selectedGift.gameObject.name == "Flower";
        bool isHeartMouse = hasGift && selectedGift.gameObject.name == "Maus";
        bool isMoneyRain = hasGift && selectedGift.gameObject.name == "Many";
        bool isStockIcon = hasGift && selectedGift.gameObject.name == "Icon";

        if (!hasMessage && !hasGift)
            return;

        if (hasMessage && !enableTestAIReply && isAIRequesting)
        {
            Debug.Log("【会話AI】回答生成中です");
            return;
        }

        LoadSelectedCharacterName();

        if (hasGift)
        {
            LoadUserData();
            UpdateCoinUI();

            int price = GetGiftPrice(selectedGiftIndex);

            if (price < 0)
            {
                Debug.LogWarning(
                    "ギフトの価格が未設定です。"
                );
                return;
            }

            if (currentCoins < price)
            {
                Debug.LogWarning(
                    "コインが不足しています。"
                );
                return;
            }

            string giftName =
                GetGiftDisplayName(
                    selectedGift.gameObject.name
                );

            int previousCoins = currentCoins;

            currentCoins -= price;

            // 保存失敗時はコインを戻して送信中止
            if (!SaveUserData())
            {
                currentCoins = previousCoins;
                UpdateCoinUI();
                return;
            }

            UpdateCoinUI();

            string giftMessage =
                $"{giftName}を贈りました！";

            if (hasMessage)
                giftMessage += $" {message}";

            if (isWeddingCake)
                AddWeddingGiftComment(userName, message, price);
            else if (isDiamondRing)
                AddDiamondGiftComment(userName, message, price);
            else if (isHeroSword)
                AddHeroSwordGiftComment(userName, message, price);
            else if (isInvestmentCrown)
                AddInvestmentCrownGiftComment(userName, message, price);
            else if (isInvestmentPC)
                AddInvestmentPCGiftComment(userName, message, price);
            else if (isFlowerBouquet)
                AddFlowerBouquetGiftComment(userName, message, price);
            else if (isHeartMouse)
                AddHeartMouseGiftComment(userName, message, price);
            else if (isMoneyRain)
                AddMoneyRainGiftComment(userName, message, price);
            else if (isStockIcon)
                AddStockIconGiftComment(userName, message, price);
            else
                AddGiftComment(userName, giftMessage);

            if (isWeddingCake)
            {
                if (weddingCakeEffect != null)
                    weddingCakeEffect.PlayEffect();
                else
                    Debug.LogWarning("【花火】WeddingCakeEffectが未設定です。");

                AddWeddingThanksComment();
            }
            else if (isDiamondRing)
            {
                if (diamondRingEffect != null)
                    diamondRingEffect.PlayEffect();
                else
                    Debug.LogWarning("【花火】DiamondRingEffectが未設定です。");
                AddDiamondThanksComment();
            }
            else if (isHeroSword)
            {
                if (heroSwordEffect != null)
                    heroSwordEffect.PlayEffect();
                else
                    Debug.LogWarning("【滝】HeroSwordEffectが未設定です。");
                AddHeroSwordThanksComment();
            }
            else if (isInvestmentCrown)
            {
                if (investmentCrownEffect != null)
                    investmentCrownEffect.PlayEffect();
                else
                    Debug.LogWarning("【流れ星】InvestmentCrownEffectが未設定です。");
                AddInvestmentCrownThanksComment();
            }
            else if (isInvestmentPC)
            {
                if (investmentPCEffect != null)
                    investmentPCEffect.PlayEffect();
                else
                    Debug.LogWarning("【矢印】InvestmentPCEffectが未設定です。");
                AddInvestmentPCThanksComment();
            }
            else if (isFlowerBouquet)
            {
                if (flowerBouquetEffect != null)
                    flowerBouquetEffect.PlayEffect();
                else
                    Debug.LogWarning("【花束】FlowerBouquetEffectが未設定です。");
                AddFlowerBouquetThanksComment();
            }
            else if (isHeartMouse)
            {
                if (heartMouseEffect != null)
                    heartMouseEffect.PlayEffect();
                else
                    Debug.LogWarning("【ハート】HeartMouseEffectが未設定です。");
                AddHeartMouseThanksComment();
            }
            else if (isMoneyRain)
            {
                if (moneyRainEffect != null)
                    moneyRainEffect.PlayEffect();
                else
                    Debug.LogWarning("【お札の雨】MoneyRainEffectが未設定です。");
                AddMoneyRainThanksComment();
            }
            else if (isStockIcon)
            {
                if (stockIconEffect != null)
                    stockIconEffect.PlayEffect();
                else
                    Debug.LogWarning("【株価アイコン】StockIconEffectが未設定です。");
                AddStockIconThanksComment();
            }
        }
        else
        {
            AddComment(userName, message);
        }

        if (commentInput != null)
        {
            commentInput.text = "";
            commentInput.ActivateInputField();
        }

        // テスト用：コメント／スパチャ送信後にキャラクターが自動返信する
        if (isWeddingCake || isDiamondRing || isHeroSword || isInvestmentCrown || isInvestmentPC || isFlowerBouquet || isHeartMouse || isMoneyRain || isStockIcon)
        {
            // お礼は送信成功時に表示済み。文章付きなら通常のAI会話も維持。
            if (hasMessage && !enableTestAIReply)
                RequestAIReply(message);
        }
        else if (enableTestAIReply)
        {
            LoadSelectedCharacterName();
            AddComment(
                aiCharacterName,
                hasGift ? "スパチャありがとうございます！" : "コメントありがとうございます！"
            );
        }

        else if (hasMessage)
        {
            RequestAIReply(message);
        }
        else if (hasGift)
        {
            AddComment(aiCharacterName, "スパチャありがとうございます！");
        }

        ClearGiftSelection();
    }

    private void RequestAIReply(string message)
    {
        if (aiAPIManager == null || !aiAPIManager.isActiveAndEnabled ||
            string.IsNullOrWhiteSpace(userId))
        {
            AddComment(aiCharacterName, "AI接続が未設定です。");
            return;
        }

        string replyName = aiCharacterName;
        isAIRequesting = true;
        Debug.Log("【会話AI】回答生成開始");
        aiAPIManager.RequestChat(userId, message,
            answer =>
            {
                if (this == null) return;
                isAIRequesting = false;
                string reply = answer.Replace("\r\n", " ").Replace("\n", " ").Replace("\r", " ").Trim();
                AddComment(replyName, reply);
                Debug.Log("【会話AI】回答表示完了");
            },
            error =>
            {
                if (this == null) return;
                isAIRequesting = false;
                AddComment(replyName, "回答を取得できませんでした。もう一度コメントしてください。");
                Debug.LogError("【会話AI】" + error);
            });
    }

    private string GetGiftDisplayName(string objectName)
    {
        switch (objectName)
        {
            case "Finger": return "指ハート";
            case "BankBook": return "通帳＆印鑑";
            case "Rose": return "バラ";
            case "Icon": return "株価アイコン";
            case "Many": return "お札の束";
            case "Maus": return "ハートマウス";
            case "Flower": return "花束";
            case "PC": return "投資PCセット";
            case "King": return "投資の王冠";
            case "Soud": return "勇者の剣";
            case "Fingerring": return "ダイヤの指輪";
            case "Cake": return "ウェディングケーキ";
            default: return objectName;
        }
    }

    public void AddComment(
        string username,
        string message)
    {
        string nameColor =
            username == aiCharacterName
                ? "#F7B3C8"
                : "#E9B75A";

        CreateComment(
            $"<color={nameColor}>{username}</color>：{message}"
        );
    }

    private void AddGiftComment(
        string username,
        string message)
    {
        CreateComment(
            $"<color=#E9B75A>{username}</color>：" +
            $"<color=#FFD36B>{message}</color>"
        );
    }

    private void AddWeddingGiftComment(string username, string message, int price)
    {
        string text =
            "<color=#FFD36B><b>━━ ✦ LEGENDARY ✦ ━━</b></color>\n" +
            $"<color=#FFE49A><size=145%><b>{price:N0} COIN</b></size></color>\n" +
            "<color=#FFD36B><size=115%><b>ウェディングケーキ</b></size></color>\n" +
            $"<color=#FFD36B>{username}から特別な贈り物が届きました！</color>";
        if (!string.IsNullOrEmpty(message))
            text += "\n" + message;
        text += "\n<color=#FFD36B>━━━━━━━━━━━━</color>";
        TMP_Text item = CreateComment(text);
        if (item != null)
            StartCoroutine(ShimmerWeddingComment(item));
    }

    private void AddWeddingThanksComment()
    {
        string thanks = weddingCakeThanks[UnityEngine.Random.Range(0, weddingCakeThanks.Length)];
        string text = $"<color=#F7B3C8>{aiCharacterName}</color>：\n" +
            "<color=#FFF1CE><size=125%><b>♡ 本当にありがとう！ ♡</b></size></color>\n" +
            thanks + "\n<color=#FFD36B><b>✧ SPECIAL THANKS ✧</b></color>";
        TMP_Text item = CreateComment(text);
        if (item != null)
            StartCoroutine(RevealWeddingThanks(item));
    }

    private IEnumerator RevealWeddingThanks(TMP_Text item)
    {
        item.ForceMeshUpdate();
        int total = item.textInfo.characterCount;
        item.maxVisibleCharacters = 0;
        float elapsed = 0f;
        while (item != null && item.maxVisibleCharacters < total)
        {
            elapsed += Time.unscaledDeltaTime;
            item.maxVisibleCharacters = Mathf.Min(total, Mathf.FloorToInt(elapsed * 45f));
            yield return null;
        }
        if (item != null)
        {
            item.maxVisibleCharacters = int.MaxValue;
            yield return ShimmerWeddingComment(item);
        }
    }

    // 金色の文字だけを短時間明滅させ、最後に元の色へ戻す。
    private IEnumerator ShimmerWeddingComment(TMP_Text item)
    {
        float elapsed = 0f;
        const float duration = 2.5f;
        while (item != null && elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            item.ForceMeshUpdate();
            float strength = (0.5f + 0.5f * Mathf.Sin(elapsed * 6f)) * 0.65f;
            TMP_TextInfo info = item.textInfo;
            for (int i = 0; i < info.characterCount; i++)
            {
                TMP_CharacterInfo ch = info.characterInfo[i];
                if (!ch.isVisible) continue;
                Color32[] colors = info.meshInfo[ch.materialReferenceIndex].colors32;
                int v = ch.vertexIndex;
                Color32 original = colors[v];
                if (original.r < 230 || original.g < 180 || original.b > 170) continue;
                for (int j = 0; j < 4; j++)
                    colors[v + j] = Color32.Lerp(colors[v + j], new Color32(255, 250, 220, colors[v + j].a), strength);
            }
            item.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
            yield return null;
        }
        if (item != null) item.ForceMeshUpdate();
    }

    private void AddDiamondGiftComment(string username, string message, int price)
    {
        string text =
            "<color=#A9DFFF><b>━━ ◇ DIAMOND ◇ ━━</b></color>\n" +
            $"<color=#D4F2FF><size=130%><b>{price:N0} COIN</b></size></color>\n" +
            "<color=#BCE6FF><size=110%><b>ダイヤの指輪</b></size></color>\n" +
            $"<color=#BCE6FF>{username}から特別な贈り物が届きました！</color>";
        if (!string.IsNullOrEmpty(message)) text += "\n" + message;
        text += "\n<color=#A9DFFF>━━━━━━━━━━━━</color>";
        TMP_Text item = CreateComment(text);
        if (item != null) StartCoroutine(ShimmerDiamondComment(item));
    }

    private void AddDiamondThanksComment()
    {
        string thanks = diamondRingThanks[UnityEngine.Random.Range(0, diamondRingThanks.Length)];
        string text = $"<color=#F7B3C8>{aiCharacterName}</color>：\n" +
            "<color=#E1F4FF><size=115%><b>♡ 素敵な指輪をありがとう！ ♡</b></size></color>\n" +
            thanks + "\n<color=#BCE6FF><b>◇ DIAMOND THANKS ◇</b></color>";
        TMP_Text item = CreateComment(text);
        if (item != null) StartCoroutine(RevealDiamondThanks(item));
    }

    private IEnumerator RevealDiamondThanks(TMP_Text item)
    {
        item.ForceMeshUpdate();
        int total = item.textInfo.characterCount;
        item.maxVisibleCharacters = 0;
        float elapsed = 0f;
        while (item != null && item.maxVisibleCharacters < total)
        {
            elapsed += Time.unscaledDeltaTime;
            item.maxVisibleCharacters = Mathf.Min(total, Mathf.FloorToInt(elapsed * 50f));
            yield return null;
        }
        if (item != null)
        {
            item.maxVisibleCharacters = int.MaxValue;
            yield return ShimmerDiamondComment(item);
        }
    }

    private IEnumerator ShimmerDiamondComment(TMP_Text item)
    {
        float elapsed = 0f;
        while (item != null && elapsed < 1.8f)
        {
            elapsed += Time.unscaledDeltaTime;
            item.ForceMeshUpdate();
            float strength = (0.5f + 0.5f * Mathf.Sin(elapsed * 6f)) * 0.45f;
            TMP_TextInfo info = item.textInfo;
            for (int i = 0; i < info.characterCount; i++)
            {
                TMP_CharacterInfo ch = info.characterInfo[i];
                if (!ch.isVisible) continue;
                Color32[] colors = info.meshInfo[ch.materialReferenceIndex].colors32;
                int v = ch.vertexIndex;
                Color32 original = colors[v];
                if (original.b < 235 || original.g < 200 || original.b - original.r < 20) continue;
                for (int j = 0; j < 4; j++)
                    colors[v + j] = Color32.Lerp(colors[v + j], new Color32(245, 250, 255, colors[v + j].a), strength);
            }
            item.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
            yield return null;
        }
        if (item != null) item.ForceMeshUpdate();
    }

    private void AddHeroSwordGiftComment(string username, string message, int price)
    {
        string text = "<color=#8CE8C0><b>━━ HERO SWORD ━━</b></color>\n" +
            $"<color=#FFE49A><size=120%><b>{price:N0} COIN</b></size></color>\n" +
            "<color=#8CE8C0><size=108%><b>勇者の剣</b></size></color>\n" +
            $"<color=#8CE8C0>{username}から勇者の剣が届きました！</color>";
        if (!string.IsNullOrEmpty(message)) text += "\n" + message;
        text += "\n<color=#8CE8C0>━━━━━━━━━━━━</color>";
        CreateComment(text);
    }

    private void AddHeroSwordThanksComment()
    {
        string thanks = heroSwordThanks[UnityEngine.Random.Range(0, heroSwordThanks.Length)];
        string text = $"<color=#F7B3C8>{aiCharacterName}</color>：\n" +
            "<color=#B9F5D8><size=110%><b>勇者の剣をありがとう！</b></size></color>\n" +
            thanks + "\n<color=#8CE8C0><b>HERO THANKS</b></color>";
        TMP_Text item = CreateComment(text);
        if (item != null) StartCoroutine(RevealHeroSwordThanks(item));
    }

    private IEnumerator RevealHeroSwordThanks(TMP_Text item)
    {
        item.ForceMeshUpdate();
        int total = item.textInfo.characterCount;
        item.maxVisibleCharacters = 0;
        float elapsed = 0f;
        while (item != null && item.maxVisibleCharacters < total)
        {
            elapsed += Time.unscaledDeltaTime;
            item.maxVisibleCharacters = Mathf.Min(total, Mathf.FloorToInt(elapsed * 55f));
            yield return null;
        }
        if (item != null) item.maxVisibleCharacters = int.MaxValue;
    }

    private void AddInvestmentCrownGiftComment(string username, string message, int price)
    {
        string text = "<color=#DFFF65><b>━━ ★ CROWN ★ ━━</b></color>\n" +
            $"<color=#FFE49A><size=115%><b>{price:N0} COIN</b></size></color>\n" +
            "<color=#E5FF65><size=105%><b>投資の王冠</b></size></color>\n" +
            $"<color=#FFE49A>{username}から投資の王冠が届きました！</color>";
        if (!string.IsNullOrEmpty(message)) text += "\n" + message;
        text += "\n<color=#DFFF65>━━━━━━━━━━</color>";
        CreateComment(text);
    }

    private void AddInvestmentCrownThanksComment()
    {
        string thanks = investmentCrownThanks[UnityEngine.Random.Range(0, investmentCrownThanks.Length)];
        string text = $"<color=#F7B3C8>{aiCharacterName}</color>：\n" +
            "<color=#FFF4BC><b>素敵な王冠をありがとう！</b></color>\n" + thanks;
        TMP_Text item = CreateComment(text);
        if (item != null) StartCoroutine(RevealHeroSwordThanks(item));
    }

    private void AddInvestmentPCGiftComment(string username, string message, int price)
    {
        string text = "<color=#FF6565><b>━━ ↗ </b></color><color=#6BFF9C><b>INVESTMENT PC</b></color><color=#FF6565><b> ↗ ━━</b></color>\n" +
            $"<color=#FFE49A><size=115%><b>{price:N0} COIN</b></size></color>\n" +
            "<color=#6BFF9C><size=105%><b>投資PCセット</b></size></color>\n" +
            $"<color=#A0FFC1>{username}から投資PCセットが届きました！</color>";
        if (!string.IsNullOrEmpty(message)) text += "\n" + message;
        text += "\n<color=#6BFF9C>━━━━━━━━━━</color>";
        CreateComment(text);
    }

    private void AddInvestmentPCThanksComment()
    {
        string thanks = investmentPCThanks[UnityEngine.Random.Range(0, investmentPCThanks.Length)];
        string text = $"<color=#F7B3C8>{aiCharacterName}</color>：\n" +
            "<color=#A0FFC1><b>投資PCセットをありがとう！</b></color>\n" + thanks;
        TMP_Text item = CreateComment(text);
        if (item != null) StartCoroutine(RevealHeroSwordThanks(item));
    }

    private void AddFlowerBouquetGiftComment(string username, string message, int price)
    {
        string text = "<color=#FF9EC8><b>━━ ✿ FLOWER BOUQUET ✿ ━━</b></color>\n" +
            $"<color=#FFE49A><size=115%><b>{price:N0} COIN</b></size></color>\n" +
            "<color=#FF9EC8><size=105%><b>花束</b></size></color>\n" +
            $"<color=#FFC5DD>{username}から花束が届きました！</color>";
        if (!string.IsNullOrEmpty(message)) text += "\n" + message;
        text += "\n<color=#FF9EC8>━━━━━━━━━━</color>";
        CreateComment(text);
    }

    private void AddFlowerBouquetThanksComment()
    {
        string thanks = flowerBouquetThanks[UnityEngine.Random.Range(0, flowerBouquetThanks.Length)];
        string text = $"<color=#F7B3C8>{aiCharacterName}</color>：\n" +
            "<color=#FFD6E8><b>素敵な花束をありがとう！</b></color>\n" + thanks;
        TMP_Text item = CreateComment(text);
        if (item != null) StartCoroutine(RevealHeroSwordThanks(item));
    }

    private void AddHeartMouseGiftComment(string username, string message, int price)
    {
        string text = "<color=#FF85B5><b>♡ HEART MOUSE ♡</b></color>\n" +
            $"<color=#FFE49A><size=110%><b>{price:N0} COIN</b></size></color>\n" +
            $"<color=#FFB7D5>{username}からハートマウスが届きました！</color>";
        if (!string.IsNullOrEmpty(message)) text += "\n" + message;
        text += "\n<color=#FF85B5>━━━━━━━━</color>";
        CreateComment(text);
    }

    private void AddHeartMouseThanksComment()
    {
        string thanks = heartMouseThanks[UnityEngine.Random.Range(0, heartMouseThanks.Length)];
        TMP_Text item = CreateComment($"<color=#F7B3C8>{aiCharacterName}</color>：\n" + thanks);
        if (item != null) StartCoroutine(RevealHeroSwordThanks(item));
    }

    private void AddMoneyRainGiftComment(string username, string message, int price)
    {
        string text = "<color=#FFD36B><b>¥ MONEY RAIN ¥</b></color>\n" +
            $"<color=#FFE49A><size=110%><b>{price:N0} COIN</b></size></color>\n" +
            $"<color=#FFF0B5>{username}からお札の束が届きました！</color>";
        if (!string.IsNullOrEmpty(message)) text += "\n" + message;
        text += "\n<color=#FFD36B>━━━━━━━━</color>";
        CreateComment(text);
    }

    private void AddMoneyRainThanksComment()
    {
        string thanks = moneyRainThanks[UnityEngine.Random.Range(0, moneyRainThanks.Length)];
        TMP_Text item = CreateComment($"<color=#F7B3C8>{aiCharacterName}</color>：\n" + thanks);
        if (item != null) StartCoroutine(RevealHeroSwordThanks(item));
    }

    private void AddStockIconGiftComment(string username, string message, int price)
    {
        string text = "<color=#6BFF9C><b>↗ STOCK ICON ↗</b></color>\n" +
            $"<color=#FFE49A><size=110%><b>{price:N0} COIN</b></size></color>\n" +
            $"<color=#A0FFC1>{username}から株価アイコンが届きました！</color>";
        if (!string.IsNullOrEmpty(message)) text += "\n" + message;
        text += "\n<color=#6BFF9C>━━━━━━━━</color>";
        CreateComment(text);
    }

    private void AddStockIconThanksComment()
    {
        string thanks = stockIconThanks[UnityEngine.Random.Range(0, stockIconThanks.Length)];
        TMP_Text item = CreateComment($"<color=#F7B3C8>{aiCharacterName}</color>：\n" + thanks);
        if (item != null) StartCoroutine(RevealHeroSwordThanks(item));
    }

    private TMP_Text CreateComment(string text)
    {
        if (commentPrefab == null ||
            commentContent == null)
            return null;

        TMP_Text item =
            Instantiate(commentPrefab, commentContent);

        item.gameObject.SetActive(true);
        item.richText = true;
        item.text = text;

        comments.Enqueue(item.gameObject);

        while (comments.Count > Mathf.Max(1, maxComments))
        {
            Destroy(comments.Dequeue());
        }

        Canvas.ForceUpdateCanvases();
        return item;
    }

    private void OnDestroy()
    {
        if (sendButton != null)
            sendButton.onClick.RemoveListener(SendComment);

        if (commentInput != null)
            commentInput.onSubmit.RemoveListener(OnSubmit);
    }
}
