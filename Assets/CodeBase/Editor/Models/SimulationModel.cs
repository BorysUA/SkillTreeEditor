using System.Collections.Generic;
using CodeBase.Editor.Models.Interfaces;
using CodeBase.Runtime.Constants;

namespace CodeBase.Editor.Models
{
  public class SimulationModel : IReadOnlySimulation
  {
    private readonly HashSet<string> _unlocked = new();
    private readonly HashSet<string> _available = new();
    private readonly Dictionary<StatKind, StatModifiers> _stats = new();

    public int AvailablePoints { get; set; }
    public IReadOnlyCollection<string> UnlockedNodeIds => _unlocked;
    public IReadOnlyCollection<string> AvailableNodeIds => _available;
    public IReadOnlyDictionary<StatKind, StatModifiers> AggregatedStats => _stats;

    public bool IsUnlocked(string nodeId) =>
      _unlocked.Contains(nodeId);

    public bool IsAvailable(string nodeId) =>
      _available.Contains(nodeId);

    public void SetAvailable(IEnumerable<string> nodesId)
    {
      _available.Clear();

      foreach (string id in nodesId)
        _available.Add(id);
    }

    public void Unlock(string nodeId, int cost)
    {
      if (_unlocked.Add(nodeId))
        AvailablePoints -= cost;
    }

    public void Lock(string nodeId, int refund)
    {
      if (_unlocked.Remove(nodeId))
        AvailablePoints += refund;
    }

    public void SetStat(StatKind statKind, StatModifiers statModifiers) =>
      _stats[statKind] = statModifiers;

    public void ClearStat() =>
      _stats.Clear();

    public void Clear()
    {
      AvailablePoints = 0;
      _unlocked.Clear();
      _available.Clear();
      _stats.Clear();
    }
  }
}