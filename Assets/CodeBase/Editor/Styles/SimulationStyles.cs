using UnityEditor;
using UnityEngine;

namespace CodeBase.Editor.Styles
{
  public static class SimulationStyles
  {
    public static readonly Color Background = new(0.12f, 0.12f, 0.12f, 1f);

    public static GUIStyle Panel { get; private set; }
    public static GUIStyle SectionTitle { get; private set; }
    public static GUIStyle Subtitle { get; private set; }
    public static GUIStyle RowBox { get; private set; }
    public static GUIStyle RowTitle { get; private set; }
    public static GUIStyle RowValue { get; private set; }
    public static GUIStyle RowSub { get; private set; }
    public static GUIStyle Points { get; private set; }


    static SimulationStyles()
    {
      Rebuild();
    }

    public static void Rebuild()
    {
      Points = new GUIStyle(EditorStyles.textField)
      {
        alignment = TextAnchor.MiddleLeft,
        fixedWidth = 60f
      };

      SectionTitle = new GUIStyle(EditorStyles.boldLabel)
      {
        fontSize = 14,
        alignment = TextAnchor.MiddleCenter,
        margin = new RectOffset(0, 0, 4, 6)
      };

      Subtitle = new GUIStyle(EditorStyles.boldLabel)
      {
        fontSize = 13,
        alignment = TextAnchor.MiddleLeft,
        margin = new RectOffset(0, 0, 4, 6)
      };

      Panel = new GUIStyle(EditorStyles.helpBox)
      {
        padding = new RectOffset(10, 10, 10, 10),
        margin = new RectOffset(0, 0, 0, 0)
      };

      RowBox = new GUIStyle(EditorStyles.helpBox)
      {
        padding = new RectOffset(10, 10, 8, 8),
        margin = new RectOffset(0, 0, 6, 6)
      };

      RowTitle = new GUIStyle(EditorStyles.label)
      {
        fontStyle = FontStyle.Bold
      };

      RowValue = new GUIStyle(EditorStyles.label)
      {
        fontSize = 16,
        fontStyle = FontStyle.Bold,
        alignment = TextAnchor.MiddleRight
      };

      RowSub = new GUIStyle(EditorStyles.miniLabel)
      {
        normal = { textColor = new Color(1f, 1f, 1f, 0.75f) }
      };
    }

    public static Color GetFinalColor(float value)
    {
      if (value > 0.01f)
        return new Color(0.2f, 1f, 0.2f);
      if (value < -0.01f)
        return new Color(1f, 0.4f, 0.4f);

      return new Color(1f, 1f, 1f, 0.8f);
    }
  }
}