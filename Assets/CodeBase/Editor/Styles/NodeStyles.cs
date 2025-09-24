using UnityEditor;
using UnityEngine;

namespace CodeBase.Editor.Styles
{
  public static class NodeStyles
  {
    public static GUIStyle Background { get; private set; }
    public static GUIStyle NodeTitle { get; private set; }
    public static GUIStyle CostBadge { get; private set; }

    public static readonly Color ColorNormal = new(0.60f, 0.62f, 0.68f, 1f);
    public static readonly Color ColorUnlocked = new(0.40f, 0.85f, 0.35f, 1f);
    public static readonly Color ColorAvailable = new(1.1f, 1.0f, 0.2f, 1f);
    public static readonly Color ColorSelected = new(0.9f, 0.9f, 1.1f, 1f);

    public static void Rebuild(Texture2D texture)
    {
      Background = new GUIStyle
      {
        normal = { background = texture },
        border = new RectOffset(8, 8, 8, 8),
        margin = new RectOffset(12, 12, 12, 12),
        wordWrap = false,
      };

      NodeTitle = new GUIStyle(EditorStyles.boldLabel)
      {
        alignment = TextAnchor.MiddleCenter,
        wordWrap = true,
        fontSize = 12,
        padding = new RectOffset(4, 4, 4, 4)
      };

      CostBadge = new GUIStyle(EditorStyles.miniLabel)
      {
        alignment = TextAnchor.MiddleCenter,
        wordWrap = true,
        fontStyle = FontStyle.Bold,
        fontSize = 12,
      };
    }
  }
}