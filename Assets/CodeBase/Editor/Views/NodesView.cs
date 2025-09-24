using System;
using CodeBase.Editor.Models.Interfaces;
using CodeBase.Editor.Services;
using CodeBase.Editor.Styles;
using CodeBase.Editor.Utility;
using CodeBase.Runtime.Data;
using UnityEngine;
using static CodeBase.Editor.StaticData.EditorConstants;

namespace CodeBase.Editor.Views
{
  public class NodesView
  {
    private readonly IReadOnlySkillTree _skillTreeService;
    private readonly IReadOnlySimulation _simulationSystem;
    private readonly IReadOnlyEditorState _editorState;

    private Vector2 _mousePosition;

    public event Action<NodePosition> NodePositionChanged;

    public NodesView(IReadOnlySkillTree skillTreeService,
      IReadOnlySimulation simulationSystem, IReadOnlyEditorState editorState)
    {
      _skillTreeService = skillTreeService;
      _simulationSystem = simulationSystem;
      _editorState = editorState;
    }

    public void DrawNode()
    {
      _mousePosition = Event.current.mousePosition;

      for (int i = 0; i < _skillTreeService.Nodes.Count; i++)
      {
        SkillNodeAsset node = _skillTreeService.Nodes[i];
        Rect nodeRect = new Rect(node.CanvasPosition, NodeSize);

        Color color = GetColorForNode(node);
        using (ScopeGUI.ApplyColor(color))
          nodeRect = GUI.Window(i, nodeRect, id => DrawNodeContent(id, node), GUIContent.none, NodeStyles.Background);

        if (nodeRect.position != node.CanvasPosition)
          NodePositionChanged?.Invoke(new NodePosition(node.Id, nodeRect.position));
      }
    }

    public SkillNodeAsset HitTestNode()
    {
      foreach (SkillNodeAsset node in _skillTreeService.Nodes)
      {
        Rect rect = new Rect(node.CanvasPosition, NodeSize);

        if (rect.Contains(_mousePosition))
          return node;
      }

      return null;
    }

    private void DrawNodeContent(int id, SkillNodeAsset node)
    {
      GUILayout.BeginVertical(GUILayout.ExpandWidth(true));
      GUILayout.FlexibleSpace();

      GUILayout.Label(node.Name, NodeStyles.NodeTitle, GUILayout.Width(NodeSize.x));

      if (node.Icon != null)
        DrawIcon(node.Icon);

      GUILayout.Label($"Cost: {node.Cost}", NodeStyles.CostBadge, GUILayout.Width(NodeSize.x));

      GUILayout.FlexibleSpace();
      GUILayout.EndVertical();

      GUI.DragWindow();
    }


    private void DrawIcon(Sprite nodeIcon)
    {
      Rect holder = GUILayoutUtility.GetRect(NodeSize.x, IconSize, GUILayout.ExpandWidth(true));
      Rect iconRect = new Rect(holder.x + (holder.width - IconSize) * 0.5f, holder.y, IconSize, IconSize);

      GUI.DrawTexture(iconRect, nodeIcon.texture, ScaleMode.ScaleToFit, true);
    }

    private Color GetColorForNode(SkillNodeAsset node)
    {
      if (_simulationSystem.IsAvailable(node.Id))
        return NodeStyles.ColorAvailable;

      if (_simulationSystem.IsUnlocked(node.Id))
        return NodeStyles.ColorUnlocked;

      if (_editorState.SelectedNode?.Id == node.Id)
        return NodeStyles.ColorSelected;

      return NodeStyles.ColorNormal;
    }
  }
}