using UnityEngine;

namespace CodeBase.Editor.Services
{
  public struct NodePosition
  {
    public readonly string Id;
    public readonly Vector2 Position;

    public NodePosition(string id, Vector2 position)
    {
      Id = id;
      Position = position;
    }
  }
}