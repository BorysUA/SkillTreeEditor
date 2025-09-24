using System;
using UnityEditor;
using UnityEngine;

namespace CodeBase.Editor.Utility
{
  public static class ScopeHandles
  {
    public static IDisposable ApplyColor(Color color) =>
      new HandlesColorScope(color);

    private readonly struct HandlesColorScope : IDisposable
    {
      private readonly Color _preview;

      public HandlesColorScope(Color next)
      {
        _preview = Handles.color;
        Handles.color = next;
      }

      public void Dispose() =>
        Handles.color = _preview;
    }
  }
}