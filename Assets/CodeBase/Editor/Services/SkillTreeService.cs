using System.Collections.Generic;
using CodeBase.Editor.Constants;
using CodeBase.Editor.Models;
using CodeBase.Runtime.Data;
using UnityEditor;
using UnityEngine;

namespace CodeBase.Editor.Services
{
  public class SkillTreeService
  {
    private readonly SkillTreeModel _skillTreeModel;
    private readonly EditorStateModel _editorStateModel;
    private SkillTreeAsset _skillTreeAsset;

    private readonly List<SkillEdge> _tmpIncomingEdges = new(5);
    private readonly List<SkillEdge> _tmpOutgoingEdges = new(5);

    public SkillTreeService(SkillTreeModel skillTreeModel, EditorStateModel editorStateModel)
    {
      _skillTreeModel = skillTreeModel;
      _editorStateModel = editorStateModel;
    }

    public void Initialize() =>
      Undo.undoRedoPerformed += RebuildSkillTree;

    public void Dispose() =>
      Undo.undoRedoPerformed -= RebuildSkillTree;

    public void CreateGraph()
    {
      string path = EditorUtility.SaveFilePanelInProject("Create SkillTree", "SkillTree", "asset", "");

      if (string.IsNullOrEmpty(path))
        return;

      SkillTreeAsset asset = ScriptableObject.CreateInstance<SkillTreeAsset>();
      AssetDatabase.CreateAsset(asset, path);
      AssetDatabase.SaveAssets();

      SetAsset(asset);
      EditorGUIUtility.PingObject(asset);
    }

    public void SetAsset(SkillTreeAsset asset)
    {
      _skillTreeAsset = asset;
      _skillTreeModel.Clear();
      RebuildSkillTree();
      _editorStateModel.SkillTreeMode = SkillTreeMode.Editing;

      string path = AssetDatabase.GetAssetPath(_skillTreeAsset);
      string guid = AssetDatabase.AssetPathToGUID(path);
      EditorPrefs.SetString(AssetKey.LastOpenedSkillTree, guid);
    }

    public void CreateNode()
    {
      SkillNodeAsset node = ScriptableObject.CreateInstance<SkillNodeAsset>();
      node.EnsureId();

      Undo.RegisterCreatedObjectUndo(node, "Add node");
      AssetDatabase.AddObjectToAsset(node, _skillTreeAsset);

      Undo.RecordObject(_skillTreeAsset, "Add node");

      _skillTreeAsset.Nodes.Add(node);
      _skillTreeModel.AddNode(node);

      EditorUtility.SetDirty(_skillTreeAsset);
    }

    public void CreateEdge(SkillNodeAsset from, SkillNodeAsset to)
    {
      SkillEdge edge = new SkillEdge(from.Id, to.Id);
      Undo.RecordObject(_skillTreeAsset, "Add Edge");

      _skillTreeAsset.Edges.Add(edge);
      _skillTreeModel.AddEdge(edge);

      EditorUtility.SetDirty(_skillTreeAsset);
    }

    public void DeleteNode(string id)
    {
      SkillNodeAsset node = _skillTreeModel.GetNode(id);

      int group = Undo.GetCurrentGroup();
      Undo.SetCurrentGroupName("Delete Node");

      Undo.RecordObject(_skillTreeAsset, "Delete Node");

      _tmpIncomingEdges.AddRange(_skillTreeModel.IncomingEdges(id));
      _tmpOutgoingEdges.AddRange(_skillTreeModel.OutgoingEdges(id));

      foreach (SkillEdge edge in _tmpIncomingEdges)
        DeleteEdge(edge);

      foreach (SkillEdge edge in _tmpOutgoingEdges)
        DeleteEdge(edge);

      _tmpIncomingEdges.Clear();
      _tmpOutgoingEdges.Clear();

      _skillTreeAsset.Nodes.Remove(node);
      _skillTreeModel.RemoveNode(node);


      EditorUtility.SetDirty(_skillTreeAsset);

      Undo.DestroyObjectImmediate(node);
      Undo.CollapseUndoOperations(group);
    }


    public void DeleteEdge(SkillEdge edge)
    {
      _skillTreeAsset.Edges.Remove(edge);
      _skillTreeModel.RemoveEdge(edge);

      EditorUtility.SetDirty(_skillTreeAsset);
    }

    public void ChangeNodeCanvasPosition(NodePosition nodePosition)
    {
      SkillNodeAsset node = _skillTreeModel.GetNode(nodePosition.Id);
      Undo.RecordObject(node, "Move node");
      node.CanvasPosition = nodePosition.Position;
      EditorUtility.SetDirty(node);
    }

    private void RebuildSkillTree()
    {
      _skillTreeModel.Clear();
      _skillTreeModel.Build(_skillTreeAsset);
    }
  }
}