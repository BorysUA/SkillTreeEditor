using System;
using CodeBase.Editor.Constants;
using CodeBase.Editor.Models;
using CodeBase.Editor.Services;
using CodeBase.Editor.Views;
using CodeBase.Runtime.Data;
using UnityEditor;
using UnityEngine;

namespace CodeBase.Editor.Controllers
{
  public class SkillTreeController : IDisposable
  {
    private const float EdgeHitDistance = 10f;

    private readonly SkillTreeService _skillTreeService;
    private readonly EditorStateModel _editorStateModel;
    private readonly SimulationSystem _simulationSystem;

    private readonly ToolbarView _toolbarView;
    private readonly NodesView _nodesView;
    private readonly CanvasView _canvasView;
    private readonly EdgesView _edgesView;
    private readonly NodeInspectorView _inspectorView;
    private readonly SimulationView _simulationView;

    public SkillTreeController(SkillTreeService skillTreeService, EditorStateModel editorStateModel,
      SimulationSystem simulationSystem, ToolbarView toolbarView, NodesView nodesView, CanvasView canvasView,
      EdgesView edgesView, NodeInspectorView inspectorView, SimulationView simulationView)
    {
      _skillTreeService = skillTreeService;
      _editorStateModel = editorStateModel;
      _simulationSystem = simulationSystem;
      _toolbarView = toolbarView;
      _nodesView = nodesView;
      _canvasView = canvasView;
      _edgesView = edgesView;
      _inspectorView = inspectorView;
      _simulationView = simulationView;
    }

    public void Initialize()
    {
      _nodesView.NodePositionChanged += _skillTreeService.ChangeNodeCanvasPosition;
      _inspectorView.DeleteNodeRequested += _skillTreeService.DeleteNode;
      _simulationView.SimulationStarted += _simulationSystem.Start;
      _simulationView.SimulationStopped += _simulationSystem.Stop;
      _toolbarView.CreateGraphRequested += _skillTreeService.CreateGraph;
      _toolbarView.LoadGraphRequested += _skillTreeService.SetAsset;
      _toolbarView.AddNodeRequested += _skillTreeService.CreateNode;
    }

    public void Dispose()
    {
      _nodesView.NodePositionChanged -= _skillTreeService.ChangeNodeCanvasPosition;
      _inspectorView.DeleteNodeRequested -= _skillTreeService.DeleteNode;
      _simulationView.SimulationStarted -= _simulationSystem.Start;
      _simulationView.SimulationStopped -= _simulationSystem.Stop;
      _toolbarView.CreateGraphRequested -= _skillTreeService.CreateGraph;
      _toolbarView.LoadGraphRequested -= _skillTreeService.SetAsset;
      _toolbarView.AddNodeRequested -= _skillTreeService.CreateNode;
    }

    public void ProcessInput()
    {
      ProcessClick();
      ProcessDrag();
    }

    private void ProcessClick()
    {
      if (Event.current.type != EventType.MouseDown && Event.current.type != EventType.ContextClick)
        return;

      GUI.FocusControl(null);

      if (TryHandleNodeClick())
        return;

      if (TryHandleEdgeClick())
        return;

      if (TryHandleCanvasClick())
        return;
    }

    private bool TryHandleCanvasClick()
    {
      bool isHit = _canvasView.HitTestCanvas();
      if (Event.current.button == 0 && isHit)
        OnCanvasLeftClick();

      return isHit;
    }

    private bool TryHandleEdgeClick()
    {
      if (!_edgesView.TryHitTestEdge(EdgeHitDistance, out SkillEdge hitEdge) || Event.current.button != 1)
        return false;

      OnEdgeRightClick(hitEdge);
      return true;
    }

    private bool TryHandleNodeClick()
    {
      SkillNodeAsset hitNode = _nodesView.HitTestNode();

      if (hitNode == null)
        return false;

      if (Event.current.button == 0)
        OnNodeLeftClick(hitNode);
      else if (Event.current.button == 1)
        OnNodeRightClick(hitNode);

      return true;
    }

    private void ProcessDrag()
    {
      if (Event.current.type != EventType.MouseDrag)
        return;

      bool isHit = _canvasView.HitTestCanvas();
      if (Event.current.button == 2 && isHit)
      {
        OnCanvasMiddleDrag(Event.current.delta);
        Event.current.Use();
      }
    }

    private void OnCanvasMiddleDrag(Vector2 currentDelta)
    {
      _editorStateModel.Scroll -= currentDelta;
      _editorStateModel.Scroll = Vector2.Max(_editorStateModel.Scroll, Vector2.zero);
    }

    private void OnCanvasLeftClick()
    {
      _editorStateModel.SelectedNode = null;

      if (_editorStateModel.SkillTreeMode == SkillTreeMode.Linking)
        _editorStateModel.SkillTreeMode = SkillTreeMode.Editing;
    }

    private void OnNodeLeftClick(SkillNodeAsset hitNode)
    {
      switch (_editorStateModel.SkillTreeMode)
      {
        case SkillTreeMode.Editing:
          _editorStateModel.SelectedNode = hitNode;
          break;

        case SkillTreeMode.Linking:
          _skillTreeService.CreateEdge(_editorStateModel.SelectedNode, hitNode);
          _editorStateModel.SkillTreeMode = SkillTreeMode.Editing;
          _editorStateModel.SelectedNode = hitNode;
          break;

        case SkillTreeMode.Simulation:
          _simulationSystem.ProcessSkill(hitNode);
          _editorStateModel.SelectedNode = hitNode;
          break;
      }
    }

    private void OnNodeRightClick(SkillNodeAsset hitNode)
    {
      _editorStateModel.SelectedNode = hitNode;

      if (_editorStateModel.SkillTreeMode == SkillTreeMode.Editing)
      {
        var menu = new GenericMenu();
        menu.AddItem(new GUIContent("Create transition"), false,
          () => { _editorStateModel.SkillTreeMode = SkillTreeMode.Linking; });
        menu.ShowAsContext();
      }
    }

    private void OnEdgeRightClick(SkillEdge hitEdge)
    {
      if (_editorStateModel.SkillTreeMode != SkillTreeMode.Editing)
        return;

      GenericMenu menu = new GenericMenu();
      menu.AddItem(new GUIContent("Delete Transition"), false, () => _skillTreeService.DeleteEdge(hitEdge));
      menu.ShowAsContext();
    }
  }
}