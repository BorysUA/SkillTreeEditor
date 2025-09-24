using System;
using System.Collections.Generic;
using CodeBase.Editor.Models.Interfaces;
using CodeBase.Runtime.Data;

namespace CodeBase.Editor.Models
{
  public class SkillTreeModel : IReadOnlySkillTree
  {
    private readonly List<SkillNodeAsset> _nodes = new();
    private readonly List<SkillEdge> _edges = new();

    private readonly Dictionary<string, SkillNodeAsset> _byId = new();
    private readonly Dictionary<string, List<SkillEdge>> _outEdges = new();
    private readonly Dictionary<string, List<SkillEdge>> _inEdges = new();

    public IReadOnlyList<SkillNodeAsset> Nodes => _nodes;
    public IReadOnlyList<SkillEdge> Edges => _edges;

    public void Build(SkillTreeAsset asset)
    {
      foreach (SkillNodeAsset node in asset.Nodes)
        AddNode(node);

      foreach (SkillEdge edge in asset.Edges)
        AddEdge(edge);
    }

    public SkillNodeAsset GetNode(string id) =>
      _byId.GetValueOrDefault(id);

    public IReadOnlyList<SkillEdge> OutgoingEdges(string nodeId) =>
      _outEdges.TryGetValue(nodeId, out List<SkillEdge> edges)
        ? edges
        : Array.Empty<SkillEdge>();

    public IReadOnlyList<SkillEdge> IncomingEdges(string nodeId) =>
      _inEdges.TryGetValue(nodeId, out List<SkillEdge> edges)
        ? edges
        : Array.Empty<SkillEdge>();

    public IEnumerable<SkillNodeAsset> Roots()
    {
      foreach (SkillNodeAsset node in _nodes)
      {
        if (!_inEdges.TryGetValue(node.Id, out List<SkillEdge> inEdges) || inEdges.Count == 0)
          yield return node;
      }
    }

    public void AddNode(SkillNodeAsset node)
    {
      _nodes.Add(node);
      _byId[node.Id] = node;
    }

    public void RemoveNode(SkillNodeAsset node)
    {
      _byId.Remove(node.Id);
      _nodes.Remove(node);

      _outEdges.Remove(node.Id);
      _inEdges.Remove(node.Id);
    }

    public void AddEdge(SkillEdge edge)
    {
      if (!IsValidEdge(edge))
        return;

      _edges.Add(edge);
      AddToBuckets(edge);
    }

    public void RemoveEdge(SkillEdge edge)
    {
      _edges.Remove(edge);
      RemoveFromBuckets(edge);
    }

    public void Clear()
    {
      _nodes.Clear();
      _edges.Clear();
      _byId.Clear();
      _outEdges.Clear();
      _inEdges.Clear();
    }

    private void AddToBuckets(SkillEdge edge)
    {
      if (!_outEdges.TryGetValue(edge.FromId, out List<SkillEdge> outEdges))
        _outEdges[edge.FromId] = outEdges = new List<SkillEdge>(4);

      if (!_inEdges.TryGetValue(edge.ToId, out List<SkillEdge> inEdges))
        _inEdges[edge.ToId] = inEdges = new List<SkillEdge>(4);

      outEdges.Add(edge);
      inEdges.Add(edge);
    }

    private bool IsValidEdge(SkillEdge edge) =>
      !string.IsNullOrEmpty(edge.FromId)
      && !string.IsNullOrEmpty(edge.ToId)
      && _byId.ContainsKey(edge.FromId)
      && _byId.ContainsKey(edge.ToId)
      && edge.FromId != edge.ToId;

    private void RemoveFromBuckets(SkillEdge edge)
    {
      if (_outEdges.TryGetValue(edge.FromId, out List<SkillEdge> outEdge))
        outEdge.Remove(edge);

      if (_inEdges.TryGetValue(edge.ToId, out List<SkillEdge> inEdge))
        inEdge.Remove(edge);
    }
  }
}