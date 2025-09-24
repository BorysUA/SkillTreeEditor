using System;
using CodeBase.Editor.Constants;
using CodeBase.Editor.Models.Interfaces;
using CodeBase.Runtime.Data;
using UnityEditor;
using UnityEngine;

namespace CodeBase.Editor.Views
{
  public class ToolbarView
  {
    private readonly IReadOnlyEditorState _readOnlyEditorState;

    public event Action CreateGraphRequested;
    public event Action<SkillTreeAsset> LoadGraphRequested;
    public event Action AddNodeRequested;

    public ToolbarView(IReadOnlyEditorState readOnlyEditorState) =>
      _readOnlyEditorState = readOnlyEditorState;

    public void Draw()
    {
      using (new GUILayout.HorizontalScope(EditorStyles.toolbar))
      {
        if (GUILayout.Button("Create asset", EditorStyles.toolbarButton))
          CreateGraphRequested?.Invoke();

        if (GUILayout.Button("Load selected", EditorStyles.toolbarButton))
          if (Selection.activeObject is SkillTreeAsset st)
            LoadGraphRequested?.Invoke(st);

        using (new EditorGUI.DisabledScope(_readOnlyEditorState.SkillTreeMode != SkillTreeMode.Editing))
        {
          if (GUILayout.Button("Add node", EditorStyles.toolbarButton))
            AddNodeRequested?.Invoke();
        }
      }
    }
  }
}