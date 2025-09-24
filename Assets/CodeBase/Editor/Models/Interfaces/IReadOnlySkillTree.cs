using System.Collections.Generic;
using CodeBase.Runtime.Data;

namespace CodeBase.Editor.Models.Interfaces
{
  public interface IReadOnlySkillTree
  {
    IReadOnlyList<SkillNodeAsset> Nodes { get; }
    IReadOnlyList<SkillEdge> Edges { get; }
  }
}