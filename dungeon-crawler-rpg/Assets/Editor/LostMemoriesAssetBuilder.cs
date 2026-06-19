using System.IO;
using LostMemories.Combat;
using UnityEditor;
using UnityEngine;

namespace LostMemories.Editor
{
    public static class LostMemoriesAssetBuilder
    {
        private const string ResourcesFolder = "Assets/Resources";
        private const string DataFolder = "Assets/Resources/Data";
        private const string PlayerDataPath = "Assets/Resources/Data/PlayerData.asset";
        private const string CharacterDatabasePath = "Assets/Resources/Data/CharacterDatabase.asset";

        [MenuItem("Lost Memories/Data/Create Character Database")]
        public static void CreateCharacterDatabase()
        {
            EnsureFolder(ResourcesFolder);
            EnsureFolder(DataFolder);

            CharacterDatabase characterDatabase = AssetDatabase.LoadAssetAtPath<CharacterDatabase>(CharacterDatabasePath);
            if (characterDatabase == null)
            {
                characterDatabase = ScriptableObject.CreateInstance<CharacterDatabase>();
                AssetDatabase.CreateAsset(characterDatabase, CharacterDatabasePath);
            }
            else
            {
                EditorUtility.SetDirty(characterDatabase);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"CharacterDatabase ready at {CharacterDatabasePath}");
        }

        public static void CreateDefaultPlayerData()
        {
            EnsureFolder(ResourcesFolder);
            EnsureFolder(DataFolder);

            PlayerDataSO playerData = AssetDatabase.LoadAssetAtPath<PlayerDataSO>(PlayerDataPath);
            if (playerData == null)
            {
                playerData = PlayerDataSO.CreatePrototypeDefault();
                AssetDatabase.CreateAsset(playerData, PlayerDataPath);
            }
            else
            {
                EditorUtility.SetDirty(playerData);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"PlayerDataSO ready at {PlayerDataPath}");
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            string parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
            string name = Path.GetFileName(path);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
            {
                EnsureFolder(parent);
            }

            AssetDatabase.CreateFolder(parent, name);
        }
    }
}
