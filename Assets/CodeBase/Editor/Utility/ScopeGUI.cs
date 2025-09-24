using System;
using UnityEngine;

namespace CodeBase.Editor.Utility
{
  public static class ScopeGUI
  {
    public static IDisposable ApplyColor(Color color) =>
      new GuiColorScope(color);

    private readonly struct GuiColorScope : IDisposable
    {
      private readonly Color _preview;

      public GuiColorScope(Color next)
      {
        _preview = GUI.color;
        GUI.color = next;
      }

      public void Dispose() =>
        GUI.color = _preview;
    }
  }
}