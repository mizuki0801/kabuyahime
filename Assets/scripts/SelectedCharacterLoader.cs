
using UnityEngine;
using System.IO;

public class SelectedCharacterLoader : MonoBehaviour
{
    [Header("キャラクター一覧")]
    [SerializeField] private CustomizeCharacterData[] characters;

    [System.Serializable]
    private class CustomizeSaveData
    {
        public string selectedCharacter = "character_000";
    }

    private string savePath => Path.Combine(
        Application.streamingAssetsPath,
        "customize.json"
    );

    private void Start()
    {
        LoadCharacter();
    }

    public void LoadCharacter()
    {
        string selectedCharacterId = "character_000";

        try
        {
            if (File.Exists(savePath))
            {
                string json = File.ReadAllText(savePath);

                CustomizeSaveData data =
                    JsonUtility.FromJson<CustomizeSaveData>(json);

                if (data != null &&
                    !string.IsNullOrEmpty(data.selectedCharacter))
                {
                    selectedCharacterId = data.selectedCharacter;
                }
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("[キャラクター読込失敗] " + e.Message);
        }

        // 登録されているキャラクターを検索
        CustomizeCharacterData selected = System.Array.Find(
            characters,
            character =>
                character != null &&
                character.characterId == selectedCharacterId &&
                character.live2DModel != null
        );

        // 見つからない場合は最初の有効なモデル
        if (selected == null)
        {
            selected = System.Array.Find(
                characters,
                character =>
                    character != null &&
                    character.live2DModel != null
            );
        }

        if (selected == null)
        {
            Debug.LogError("Live2Dモデルが登録されていません");
            return;
        }

        // 選択されたキャラクターだけ表示
        foreach (CustomizeCharacterData character in characters)
        {
            if (character != null &&
                character.live2DModel != null)
            {
                character.live2DModel.SetActive(
                    character.live2DModel == selected.live2DModel
                );
            }
        }

        Debug.Log(
            "[表示キャラクター] " + selected.characterId
        );
    }
}
