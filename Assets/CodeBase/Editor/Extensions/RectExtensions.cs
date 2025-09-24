using UnityEngine;

namespace CodeBase.Editor.Extensions
{
  public static class RectExtensions
  {
    public static Rect Shrink(this Rect rect, float left, float top, float right, float bottom)
    {
      return new Rect(
        rect.x + left,
        rect.y + top,
        rect.width - left - right,
        rect.height - top - bottom
      );
    }

    public static Rect SliceRight(this Rect rect, float width, float gap, out Rect left)
    {
      Rect right = new Rect(rect.xMax - width, rect.y, width, rect.height);
      left = new Rect(rect.x, rect.y, Mathf.Max(0, rect.width - width - gap), rect.height);
      return right;
    }

    public static void SplitVertical(this Rect rect, float topRatio, float gap, out Rect top, out Rect bottom)
    {
      float topHeight = Mathf.Floor(rect.height * Mathf.Clamp01(topRatio));
      top = new Rect(rect.x, rect.y, rect.width, topHeight);
      bottom = new Rect(rect.x, rect.y + topHeight + gap, rect.width, Mathf.Max(0, rect.height - topHeight - gap));
    }
  }
}