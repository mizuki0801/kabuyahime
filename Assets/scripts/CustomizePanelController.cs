
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;

public class CustomizePanelController : MonoBehaviour
{
    [Header("カスタマイズ画面")]
    [SerializeField] private GameObject customizePanel;

    [Header("一覧表示")]
    [SerializeField] private Transform content;
    [SerializeField] private GameObject customizeSlotPrefab;

    [Header("キャラクター一覧")]
    [SerializeField] private CustomizeCharacterData[] characters;

    public enum Category
    {
        Character,
        Background,
        Item
    }

    private Category currentCategory;

    private string selectedCharacterId = "character_000";

    // JSON保存用データ
    [System.Serializable]
    public class CustomizeSaveData
    {
        public string selectedCharacter = "character_000";
    }

    private CustomizeSaveData saveData = new CustomizeSaveData();

    // 保存先を参照するたびに取得
    private string savePath => Path.Combine(
        Application.streamingAssetsPath,
        "customize.json"
    );

    private void Start()
    {
        LoadCustomizeData();
        ApplyCharacter();
        ClosePanel();
    }

    // パネルを開く
    public void OpenPanel()
    {
        LoadCustomizeData();
        ApplyCharacter();

        customizePanel.SetActive(true);
        ShowCharacter();
    }

    // パネルを閉じる
    public void ClosePanel()
    {
        customizePanel.SetActive(false);
    }

    // キャラクター一覧
    public void ShowCharacter()
    {
        currentCategory = Category.Character;

        ClearSlots();

        foreach (CustomizeCharacterData character in characters)
        {
            if (character == null)
                continue;

            GameObject slot = Instantiate(
                customizeSlotPrefab, content
            );

            slot.transform.Find("Thumbnail")
                .GetComponent<Image>().sprite = character.thumbnail;

            slot.transform.Find("NameText")
                .GetComponent<TMP_Text>().text = character.characterName;

            slot.transform.Find("SelectedText")
                .GetComponent<TMP_Text>().text =
                    character.characterId == selectedCharacterId
                    ? "選択中" : "";

            Button button = slot.GetComponent<Button>();

            button.onClick.RemoveAllListeners();

            button.onClick.AddListener(() =>
            {
                SelectCharacter(character);
            });
        }
    }

    // キャラクター選択
    private void SelectCharacter(CustomizeCharacterData selected)
    {
        if (selected == null || selected.live2DModel == null)
        {
            Debug.LogWarning("Live2Dモデルが登録されていません");
            return;
        }

        selectedCharacterId = selected.characterId;

        ApplyCharacter();
        SaveCustomizeData();
        ShowCharacter();
    }

    // 選択したLive2Dモデルを反映
    private void ApplyCharacter()
    {
        foreach (CustomizeCharacterData character in characters)
        {
            if (character != null &&
                character.live2DModel != null)
            {
                character.live2DModel.SetActive(
                    character.characterId == selectedCharacterId
                );
            }
        }
    }

    // JSONへの保存
    private void SaveCustomizeData()
    {
        saveData.selectedCharacter = selectedCharacterId;

        try
        {
            Directory.CreateDirectory(
                Application.streamingAssetsPath
            );

            string json = JsonUtility.ToJson(saveData, true);

            File.WriteAllText(savePath, json);

            Debug.Log(
                "[カスタマイズ保存成功] " + selectedCharacterId
            );

            Debug.Log(
                "[カスタマイズ保存先] " + savePath
            );
        }
        catch (System.Exception e)
        {
            Debug.LogError(
                "[カスタマイズ保存失敗] " + e
            );
        }
    }

    // JSONからの読み込み
    private void LoadCustomizeData()
    {
        try
        {
            if (File.Exists(savePath))
            {
                string json = File.ReadAllText(savePath);

                saveData =
                    JsonUtility.FromJson<CustomizeSaveData>(json)
                    ?? new CustomizeSaveData();
            }
            else
            {
                saveData = new CustomizeSaveData();
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError(
                "[カスタマイズ読込失敗] " + e
            );

            saveData = new CustomizeSaveData();
        }

        selectedCharacterId = saveData.selectedCharacter;

        // 保存されたキャラクターが存在するか確認
        bool characterExists = System.Array.Exists(
            characters,
            character =>
                character != null &&
                character.characterId == selectedCharacterId &&
                character.live2DModel != null
        );

        // 存在しない場合は最初の有効なキャラクターを選択
        if (!characterExists)
        {
            foreach (CustomizeCharacterData character in characters)
            {
                if (character != null &&
                    character.live2DModel != null)
                {
                    selectedCharacterId = character.characterId;
                    break;
                }
            }
        }

        // JSONが存在しない場合は新規作成
        if (!File.Exists(savePath))
        {
            SaveCustomizeData();
        }

        Debug.Log(
            "[カスタマイズ読込] " + selectedCharacterId
        );
    }

    // 背景一覧
    public void ShowBackground()
    {
        currentCategory = Category.Background;
        ClearSlots();
    }

    // アイテム一覧
    public void ShowItem()
    {
        currentCategory = Category.Item;
        ClearSlots();
    }

    // 一覧の初期化
    private void ClearSlots()
    {
        foreach (Transform child in content)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }
    }
}
