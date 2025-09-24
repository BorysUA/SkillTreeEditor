using System.Collections.Generic;
using CodeBase.Runtime.Constants;

namespace CodeBase.Editor.Models.Interfaces
{
  public interface IReadOnlySimulation
  {
    int AvailablePoints { get; }
    IReadOnlyCollection<string> UnlockedNodeIds { get; }
    IReadOnlyCollection<string> AvailableNodeIds { get; }
    IReadOnlyDictionary<StatKind, StatModifiers> AggregatedStats { get; }
    bool IsUnlocked(string nodeId);
    bool IsAvailable(string nodeId);
  }
}