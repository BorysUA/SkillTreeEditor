using System.Linq;
using CodeBase.Editor.Constants;
using CodeBase.Editor.Models.Interfaces;
using CodeBase.Runtime.Data;
using UnityEditor;
using UnityEngine;
using static CodeBase.Editor.StaticData.EditorConstants;

namespace CodeBase.Editor.Views
{
  public class EdgesView
  {
    private readonly IReadOnlySkillTree _skillTreeService;
    private readonly IReadOnlyEditorState _editorEditorStateModel;

    private Vector2 _mousePosition;

    public EdgesView(IReadOnlySkillTree skillTreeService, IReadOnlyEditorState editorEditorStateModel)
    {
      _skillTreeService = skillTreeService;
      _editorEditorStateModel = editorEditorStateModel;
    }

    public void DrawTransition()
    {
      if (_editorEditorStateModel.SkillTreeMode != SkillTreeMode.Linking)
        return;

      Handles.BeginGUI();
      Handles.color = new Color(1f, 0.4f, 0.1f);
      Handles.DrawAAPolyLine(3f, _editorEditorStateModel.SelectedNode.CanvasPosition + NodeSize / 2,
        Event.current.mousePosition);
      Handles.EndGUI();
    }

    public void DrawEdges()
    {
      _mousePosition = Event.current.mousePosition;

      Handles.BeginGUI();

      foreach (SkillEdge edge in _skillTreeService.Edges)
      {
        SkillNodeAsset from = _skillTreeService.Nodes.First(n => n.Id == edge.FromId);
        SkillNodeAsset to = _skillTreeService.Nodes.First(n => n.Id == edge.ToId);

        Vector2 p0 = from.CanvasPosition + NodeSize / 2;
        Vector2 p1 = to.CanvasPosition + NodeSize / 2;

        Handles.color = new Color(1f, 0.4f, 0.1f);
        Handles.DrawAAPolyLine(EdgeWidth, p0, p1);

        DrawDirection(p0, p1);
      }

      Handles.EndGUI();
    }

    public bool TryHitTestEdge(float distance, out SkillEdge matchedEdge)
    {
      matchedEdge = default;

      foreach (SkillEdge edge in _skillTreeService.Edges)
      {
        SkillNodeAsset from = _skillTreeService.Nodes.First(n => n.Id == edge.FromId);
        SkillNodeAsset to = _skillTreeService.Nodes.First(n => n.Id == edge.ToId);

        Vector2 fromPoint = from.CanvasPosition + NodeSize / 2;
        Vector2 toPoint = to.CanvasPosition + NodeSize / 2;

        if (DistancePointToSegment(_mousePosition, fromPoint, toPoint) < distance)
        {
          matchedEdge = edge;
          return true;
        }
      }

      return false;
    }

    private void DrawDirection(Vector2 p0, Vector2 p1)
    {
      Vector2 middlePoint = (p0 + p1) * 0.5f;
      Vector2 direction = (p1 - p0).normalized;
      Vector2 perpendicular = new Vector2(-direction.y, direction.x);

      Vector2 tip = middlePoint + direction * ArrowSize;
      Vector2 base1 = middlePoint - direction * ArrowSize + perpendicular * (ArrowSize * 0.6f);
      Vector2 base2 = middlePoint - direction * ArrowSize - perpendicular * (ArrowSize * 0.6f);

      Handles.DrawAAConvexPolygon(tip, base1, base2);
    }

    private float DistancePointToSegment(Vector2 point, Vector2 segmentStart, Vector2 segmentEnd)
    {
      Vector2 segmentVector = segmentEnd - segmentStart;
      Vector2 toPointVector = point - segmentStart;

      float projection = Vector2.Dot(toPointVector, segmentVector) / segmentVector.sqrMagnitude;
      projection = Mathf.Clamp01(projection);

      Vector2 closestPoint = segmentStart + segmentVector * projection;
      return Vector2.Distance(point, closestPoint);
    }
  }
}