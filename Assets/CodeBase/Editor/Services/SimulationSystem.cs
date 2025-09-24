using System;
using System.Collections.Generic;
using CodeBase.Editor.Constants;
using CodeBase.Editor.Models;
using CodeBase.Runtime.Constants;
using CodeBase.Runtime.Data;

namespace CodeBase.Editor.Services
{
  public class SimulationSystem
  {
    private readonly SkillTreeModel _skillTreeModel;
    private readonly EditorStateModel _editorStateModel;
    private readonly SimulationModel _simulationModel;

    public SimulationSystem(EditorStateModel editorStateModel,
      SkillTreeModel skillTreeModel, SimulationModel simulationModel)
    {
      _editorStateModel = editorStateModel;
      _skillTreeModel = skillTreeModel;
      _simulationModel = simulationModel;
    }

    public void Start(int points)
    {
      _editorStateModel.SkillTreeMode = SkillTreeMode.Simulation;
      _simulationModel.AvailablePoints = points;

      _simulationModel.SetAvailable(GetAvailableNodes());
    }

    public void Stop()
    {
      Clear();
      _editorStateModel.SkillTreeMode = SkillTreeMode.Editing;
    }

    public void ProcessSkill(SkillNodeAsset node)
    {
      if (_simulationModel.IsUnlocked(node.Id))
      {
        if (!CanRemove(node))
          return;

        _simulationModel.Lock(node.Id, node.Cost);
      }
      else
      {
        if (_simulationModel.AvailablePoints < node.Cost)
          return;

        if (!CanUnlock(node))
          return;

        _simulationModel.Unlock(node.Id, node.Cost);
      }

      UpdateStat();

      IEnumerable<string> availableNodes = GetAvailableNodes();
      _simulationModel.SetAvailable(availableNodes);
    }

    private void Clear()
    {
      _simulationModel.Clear();
    }

    private bool CanUnlock(SkillNodeAsset node) =>
      _simulationModel.IsAvailable(node.Id);

    private bool CanRemove(SkillNodeAsset node)
    {
      IReadOnlyList<SkillEdge> outgoingEdges = _skillTreeModel.OutgoingEdges(node.Id);

      foreach (SkillEdge skillEdge in outgoingEdges)
      {
        SkillNodeAsset outgoingNode = _skillTreeModel.GetNode(skillEdge.ToId);

        if (_simulationModel.IsUnlocked(outgoingNode.Id))
          return false;
      }

      return true;
    }

    private void UpdateStat()
    {
      _simulationModel.ClearStat();

      foreach (string nodeId in _simulationModel.UnlockedNodeIds)
      {
        SkillNodeAsset node = _skillTreeModel.GetNode(nodeId);
        foreach (SkillBonus bonus in node.Bonuses)
        {
          SkillBonus skillBonus = NormalizeStat(bonus);

          if (!_simulationModel.AggregatedStats.TryGetValue(skillBonus.StatKind, out StatModifiers statModifiers))
            statModifiers = StatModifiers.Default;

          switch (skillBonus.Kind)
          {
            case BonusKind.Flat:
              statModifiers.Flat += skillBonus.Value; break;
            case BonusKind.PercentAdd:
              statModifiers.Additive += skillBonus.Value; break;
            case BonusKind.PercentMult:
              statModifiers.Multiplicative *= skillBonus.Value; break;
          }

          _simulationModel.SetStat(skillBonus.StatKind, statModifiers);
        }
      }
    }

    private IEnumerable<string> GetAvailableNodes()
    {
      foreach (SkillNodeAsset rootNode in _skillTreeModel.Roots())
      {
        if (!_simulationModel.IsUnlocked(rootNode.Id))
          yield return rootNode.Id;
      }

      foreach (string unlockedNodeId in _simulationModel.UnlockedNodeIds)
      {
        IReadOnlyList<SkillEdge> outgoingEdges = _skillTreeModel.OutgoingEdges(unlockedNodeId);

        foreach (SkillEdge skillEdge in outgoingEdges)
        {
          SkillNodeAsset node = _skillTreeModel.GetNode(skillEdge.ToId);

          if (!_simulationModel.IsUnlocked(node.Id))
            yield return node.Id;
        }
      }
    }

    private SkillBonus NormalizeStat(SkillBonus skillBonus)
    {
      switch (skillBonus.Kind)
      {
        case BonusKind.PercentAdd:
          if (Math.Abs(skillBonus.Value) > 1.5f)
            skillBonus.Value /= 100f;

          return new SkillBonus { StatKind = skillBonus.StatKind, Kind = skillBonus.Kind, Value = skillBonus.Value };
        case BonusKind.PercentMult:
          switch (skillBonus.Value)
          {
            case <= 0f:
              skillBonus.Value = 1f;
              break;
            case < 1f:
              skillBonus.Value = 1f + skillBonus.Value;
              break;
          }

          return new SkillBonus { StatKind = skillBonus.StatKind, Kind = skillBonus.Kind, Value = skillBonus.Value };
        default:
          return skillBonus;
      }
    }
  }
}