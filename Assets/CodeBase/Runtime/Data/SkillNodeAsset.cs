using System.Collections.Generic;
using CodeBase.Runtime.Attribute;
using UnityEngine;

namespace CodeBase.Runtime.Data
{
  [CreateAssetMenu(fileName = "SkillNode", menuName = "ScriptableObjects/SkillTree/Node", order = 1)]
  public class SkillNodeAsset : ScriptableObject
  {
    [field: SerializeField, ReadOnly] public string Id { get; private set; }
    public string Name = "Skill Node";
    public int Cost;
    public Sprite Icon;
    public List<SkillBonus> Bonuses = new();

#if UNITY_EDITOR
    [ReadOnly] public Vector2 CanvasPosition;

    public void EnsureId()
    {
      if (string.IsNullOrEmpty(Id))
        Id = System.Guid.NewGuid().ToString("N");
    }
#endif
  }
}