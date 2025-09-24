using System;
using CodeBase.Runtime.Constants;
using UnityEngine.Serialization;

namespace CodeBase.Runtime.Data
{
  [Serializable]
  public struct SkillBonus
  {
    [FormerlySerializedAs("Stat")] public StatKind StatKind;
    public BonusKind Kind;
    public float Value;
  }
}