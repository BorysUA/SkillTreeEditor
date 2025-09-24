using UnityEngine;

namespace CodeBase.Editor.StaticData
{
  public static class EditorConstants
  {
    public static readonly Vector2 NodeSize = new(115f, 115f);
    public static readonly Vector2 CanvasSize = new(4000, 4000);

    public const float IconSize = 48f;
    
    public const float EdgeWidth = 3f;
    public const float ArrowSize = 10f;

    public const float GridSpacing = 18f;

    public const float ToolbarHeight = 22f;
    public const float PanelsOffset = 10f;
    public const float RightPanelWidth = 400f;
    public const float SplitRatioTop = 0.40f;
  }
}