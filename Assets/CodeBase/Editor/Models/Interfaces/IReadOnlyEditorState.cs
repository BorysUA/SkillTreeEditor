using CodeBase.Editor.Constants;
using CodeBase.Runtime.Data;
using UnityEngine;

namespace CodeBase.Editor.Models.Interfaces
{
  public interface IReadOnlyEditorState
  {
    SkillTreeMode SkillTreeMode { get; }
    SkillNodeAsset SelectedNode { get; }
    Vector2 Scroll { get; }
  }
}