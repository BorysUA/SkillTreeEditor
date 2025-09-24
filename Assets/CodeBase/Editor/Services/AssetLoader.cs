using CodeBase.Runtime.Data;
using UnityEditor;
using UnityEngine;

namespace CodeBase.Editor.Services
{
  public class AssetLoader
  {
    public T LoadAsset<T>(string path) where T : Object =>
      !string.IsNullOrEmpty(path)
        ? AssetDatabase.LoadAssetAtPath<T>(path)
        : null;

    public SkillTreeAsset LoadLastOpenedAsset(string key)
    {
      string guid = EditorPrefs.GetString(key);

      if (string.IsNullOrEmpty(guid))
        return null;

      string path = AssetDatabase.GUIDToAssetPath(guid);

      return LoadAsset<SkillTreeAsset>(path);
    }
  }
}