using System;
using CodeBase.Editor.Models.Interfaces;
using CodeBase.Editor.Utility;
using UnityEditor;
using UnityEngine;
using static CodeBase.Editor.StaticData.EditorConstants;

namespace CodeBase.Editor.Views
{
  public class CanvasView
  {
    private readonly IReadOnlyEditorState _editorState;

    private readonly Color _gridColor = new(1f, 1f, 1f, 0.08f);
    private readonly Color _background = new(0.12f, 0.12f, 0.12f, 1f);

    private Rect _viewport;
    private Rect _canvasRect;
    private Vector2 _mousePosition;

    public CanvasView(IReadOnlyEditorState editorState) =>
      _editorState = editorState;

    public void Draw(Rect canvas, Action drawNodes, Action drawEdges)
    {
      UpdateGeometry(canvas);

      using (new GUI.GroupScope(canvas))
      {
        using (new GUI.ScrollViewScope(_viewport, _editorState.Scroll, _canvasRect, GUIStyle.none, GUIStyle.none))
        {
          DrawGrid();
          drawEdges?.Invoke();
          drawNodes?.Invoke();
        }
      }
    }

    public bool HitTestCanvas() =>
      _viewport.Contains(_mousePosition);

    private void UpdateGeometry(Rect hostRect)
    {
      _viewport = new Rect(0, 0, hostRect.width, hostRect.height);
      _canvasRect = new Rect(0, 0, CanvasSize.x, CanvasSize.y);
      _mousePosition = Event.current.mousePosition;
    }

    private void DrawGrid()
    {
      EditorGUI.DrawRect(_canvasRect, _background);

      Handles.BeginGUI();

      using (ScopeHandles.ApplyColor(_gridColor))
      {
        int linesX = Mathf.CeilToInt(CanvasSize.x / GridSpacing);
        int linesY = Mathf.CeilToInt(CanvasSize.y / GridSpacing);

        for (int i = 0; i <= linesX; i++)
        {
          float x = i * GridSpacing;
          Handles.DrawLine(new Vector2(x, 0), new Vector2(x, CanvasSize.y));
        }

        for (int i = 0; i <= linesY; i++)
        {
          float y = i * GridSpacing;
          Handles.DrawLine(new Vector2(0, y), new Vector2(CanvasSize.x, y));
        }
      }

      Handles.EndGUI();
    }
  }
}