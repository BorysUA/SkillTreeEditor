using System;

namespace CodeBase.Runtime.Data
{
  [Serializable]
  public struct SkillEdge : IEquatable<SkillEdge>
  {
    public string FromId;
    public string ToId;

    public SkillEdge(string fromId, string toId)
    {
      FromId = fromId;
      ToId = toId;
    }

    public bool Equals(SkillEdge other) =>
      FromId == other.FromId && ToId == other.ToId;

    public override bool Equals(object obj) =>
      obj is SkillEdge other && Equals(other);

    public override int GetHashCode() =>
      HashCode.Combine(FromId, ToId);
  }
}