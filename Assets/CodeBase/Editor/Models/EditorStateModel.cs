using CodeBase.Editor.Constants;
using CodeBase.Editor.Models.Interfaces;
using CodeBase.Runtime.Data;
using UnityEngine;

namespace CodeBase.Editor.Models
{
  public class EditorStateModel : IReadOnlyEditorState
  {
    public SkillTreeMode SkillTreeMode { get; set; } = SkillTreeMode.None;
    public SkillNodeAsset SelectedNode { get; set; }
    public Vector2 Scroll { get; set; }
  }
}