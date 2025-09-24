using System.Collections.Generic;
using UnityEngine;

namespace CodeBase.Runtime.Data
{
  [CreateAssetMenu(fileName = "SkillTree", menuName = "ScriptableObjects/SkillTree/Tree", order = 0)]
  public class SkillTreeAsset : ScriptableObject
  {
    public List<SkillNodeAsset> Nodes = new();
    public List<SkillEdge> Edges = new();
  }
}