using CodeBase.Runtime.Data;
using UnityEditor;
using UnityEngine;

namespace CodeBase.Editor.Inspectors
{
  [CustomEditor(typeof(SkillNodeAsset))]
  public class SkillNodeAssetEditor : UnityEditor.Editor
  {
    public override void OnInspectorGUI()
    {
      serializedObject.Update();

      EditorGUILayout.PropertyField(serializedObject.FindProperty("Name"));
      EditorGUILayout.PropertyField(serializedObject.FindProperty("Cost"));
      EditorGUILayout.PropertyField(serializedObject.FindProperty("CanvasPosition"));
      DrawIconField(serializedObject.FindProperty("Icon"));
      EditorGUILayout.PropertyField(serializedObject.FindProperty("Bonuses"), includeChildren: true);

      serializedObject.ApplyModifiedProperties();
    }

    private void DrawIconField(SerializedProperty iconProp)
    {
      Sprite current = (Sprite)iconProp.objectReferenceValue;

      EditorGUI.BeginChangeCheck();
      Sprite next = (Sprite)EditorGUILayout.ObjectField("Icon", current, typeof(Sprite), false);

      if (EditorGUI.EndChangeCheck())
        iconProp.objectReferenceValue = next;
    }
  }
}