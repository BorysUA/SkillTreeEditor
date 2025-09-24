using System;
using CodeBase.Editor.Models.Interfaces;
using CodeBase.Runtime.Data;
using UnityEditor;
using UnityEngine;

namespace CodeBase.Editor.Views
{
  public class NodeInspectorView
  {
    private readonly IReadOnlyEditorState _editorState;
    private readonly Color _background = new(0.12f, 0.12f, 0.12f, 1f);

    private Vector2 _scroll;
    private UnityEditor.Editor _cachedEditor;

    public event Action<string> DeleteNodeRequested;

    public NodeInspectorView(IReadOnlyEditorState editorState) =>
      _editorState = editorState;

    public void Draw(Rect rect)
    {
      EditorGUI.DrawRect(rect, _background);
      GUILayout.BeginArea(rect);

      _scroll = EditorGUILayout.BeginScrollView(_scroll);

      SkillNodeAsset node = _editorState.SelectedNode;

      if (node == null)
        EditorGUILayout.HelpBox("Select node at canvas", MessageType.Info);
      else
      {
        UnityEditor.Editor.CreateCachedEditor(node, null, ref _cachedEditor);
        _cachedEditor?.OnInspectorGUI();

        if (GUILayout.Button("Delete"))
          DeleteNodeRequested?.Invoke(node.Id);
      }

      EditorGUILayout.EndScrollView();
      GUILayout.EndArea();
    }
  }
}