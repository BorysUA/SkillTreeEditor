using CodeBase.Editor.Constants;
using CodeBase.Editor.Controllers;
using CodeBase.Editor.Extensions;
using CodeBase.Editor.Models;
using CodeBase.Editor.Services;
using CodeBase.Editor.Styles;
using CodeBase.Editor.Views;
using CodeBase.Runtime.Data;
using UnityEditor;
using UnityEngine;
using static CodeBase.Editor.StaticData.EditorConstants;

namespace CodeBase.Editor.Windows
{
  public class SkillTreeEditorWindow : EditorWindow
  {
    private EditorStateModel _editorStateModel;
    private SkillTreeModel _skillTreeModel;
    private SimulationModel _simulationModel;
    private SkillTreeController _skillTreeController;

    private SimulationSystem _simulationSystem;
    private SkillTreeService _skillTreeService;
    private AssetLoader _assetLoader;

    private ToolbarView _toolbarView;
    private NodesView _nodesView;
    private CanvasView _canvasView;
    private EdgesView _edgesView;
    private NodeInspectorView _inspectorView;
    private SimulationView _simulationView;

    [MenuItem("Tools/Skill Tree Editor")]
    private static void Open() =>
      GetWindow<SkillTreeEditorWindow>("Skill Tree Editor");

    public void OnEnable()
    {
      InitializeContext();
      InitializeSkillTreeService();
      InitializeSimulationModel();
      InitializeViews();
      InitializeControllers();
      InitializeStyles();
    }

    private void OnDisable()
    {
      _skillTreeController?.Dispose();
      _skillTreeService?.Dispose();
    }

    private void OnGUI()
    {
      _skillTreeController.ProcessInput();
      
      if (Event.current.keyCode == KeyCode.Delete && _editorStateModel.SelectedNode != null)
        _skillTreeService.DeleteNode(_editorStateModel.SelectedNode.Id);

      _toolbarView.Draw();

      if (_editorStateModel.SkillTreeMode == SkillTreeMode.None)
      {
        EditorGUILayout.HelpBox("Select or create a SkillTree asset.", MessageType.Info);
        return;
      }

      DrawSkillTree();
    }

    private void DrawSkillTree()
    {
      ComputeLayout(out Rect canvas, out Rect simulationRect, out Rect inspectorRect);

      _canvasView.Draw(canvas, DrawNodes, DrawEdges);
      _simulationView.Draw(simulationRect);
      _inspectorView.Draw(inspectorRect);
      Repaint();
    }

    private void DrawNodes()
    {
      BeginWindows();
      _nodesView.DrawNode();
      EndWindows();
    }

    private void DrawEdges()
    {
      _edgesView.DrawEdges();
      _edgesView.DrawTransition();
    }

    private void ComputeLayout(out Rect canvasRect, out Rect simulationRect, out Rect inspectorRect)
    {
      Rect full = new Rect(0, 0, position.width, position.height);
      Rect content = full.Shrink(
        left: PanelsOffset,
        top: ToolbarHeight + PanelsOffset,
        right: PanelsOffset,
        bottom: PanelsOffset
      );

      Rect right = content.SliceRight(RightPanelWidth, gap: PanelsOffset, out canvasRect);
      right.SplitVertical(SplitRatioTop, gap: PanelsOffset, out simulationRect, out inspectorRect);
    }

    private void InitializeContext()
    {
      _assetLoader = new AssetLoader();
      _editorStateModel = new EditorStateModel();
    }

    private void InitializeControllers()
    {
      _skillTreeController = new SkillTreeController(_skillTreeService, _editorStateModel, _simulationSystem,
        _toolbarView, _nodesView, _canvasView, _edgesView, _inspectorView, _simulationView);
      _skillTreeController.Initialize();
    }

    private void InitializeStyles()
    {
      Texture2D nodeTexture = _assetLoader.LoadAsset<Texture2D>(AssetKey.BoxTexture);
      NodeStyles.Rebuild(nodeTexture);
      SimulationStyles.Rebuild();
    }

    private void InitializeViews()
    {
      _canvasView = new CanvasView(_editorStateModel);
      _toolbarView = new ToolbarView(_editorStateModel);
      _nodesView = new NodesView(_skillTreeModel, _simulationModel, _editorStateModel);
      _edgesView = new EdgesView(_skillTreeModel, _editorStateModel);
      _inspectorView = new NodeInspectorView(_editorStateModel);
      _simulationView = new SimulationView(_simulationModel, _editorStateModel);
    }

    private void InitializeSimulationModel()
    {
      _simulationModel = new SimulationModel();
      _simulationSystem = new SimulationSystem(_editorStateModel, _skillTreeModel, _simulationModel);
    }

    private void InitializeSkillTreeService()
    {
      _skillTreeModel = new SkillTreeModel();
      _skillTreeService = new SkillTreeService(_skillTreeModel, _editorStateModel);
      SkillTreeAsset skillTreeAsset = _assetLoader.LoadLastOpenedAsset(AssetKey.LastOpenedSkillTree);
      if (skillTreeAsset)
        _skillTreeService.SetAsset(skillTreeAsset);
      _skillTreeService.Initialize();
    }
  }
}