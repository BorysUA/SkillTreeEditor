using System;
using CodeBase.Editor.Constants;
using CodeBase.Editor.Models;
using CodeBase.Editor.Models.Interfaces;
using CodeBase.Editor.Styles;
using CodeBase.Editor.Utility;
using CodeBase.Runtime.Constants;
using UnityEditor;
using UnityEngine;

namespace CodeBase.Editor.Views
{
  public class SimulationView
  {
    private readonly IReadOnlySimulation _simulationSystem;
    private readonly IReadOnlyEditorState _editorState;

    private Vector2 _scroll;
    private int _points;

    public event Action<int> SimulationStarted;
    public event Action SimulationStopped;

    public SimulationView(IReadOnlySimulation simulationSystem, IReadOnlyEditorState editorState)
    {
      _simulationSystem = simulationSystem;
      _editorState = editorState;
      _points = _simulationSystem.AvailablePoints;
    }

    public void Draw(Rect rect)
    {
      EditorGUI.DrawRect(rect, SimulationStyles.Background);

      GUILayout.BeginArea(rect, SimulationStyles.Panel);
      _scroll = EditorGUILayout.BeginScrollView(_scroll);

      DrawHeader();
      DrawPointsBlock();
      DrawStatsSection();
      GUILayout.Space(6);
      DrawButtons();

      EditorGUILayout.EndScrollView();
      GUILayout.EndArea();
    }

    private void DrawHeader() =>
      EditorGUILayout.LabelField("Simulation", SimulationStyles.SectionTitle);

    private void DrawPointsBlock()
    {
      using (new EditorGUI.DisabledScope(_editorState.SkillTreeMode == SkillTreeMode.Simulation))
      {
        if (_editorState.SkillTreeMode == SkillTreeMode.Simulation)
          _points = _simulationSystem.AvailablePoints;

        EditorGUILayout.LabelField("Points", SimulationStyles.Subtitle);
        _points = Mathf.Max(0, EditorGUILayout.IntField(_points, SimulationStyles.Points));
      }
    }

    private void DrawStatsSection()
    {
      EditorGUILayout.LabelField("Final Stats", SimulationStyles.Subtitle);

      DrawStatRow("Health", StatKind.Health);
      DrawStatRow("Armor", StatKind.Armor);
      DrawStatRow("Damage", StatKind.Damage);
      DrawStatRow("Energy Regen", StatKind.EnergyRegen);
    }

    private void DrawButtons()
    {
      using (new EditorGUILayout.HorizontalScope())
      {
        using (new EditorGUI.DisabledScope(_points <= 0 || _editorState.SkillTreeMode == SkillTreeMode.Simulation))
        {
          if (GUILayout.Button("Start Simulation", GUILayout.Height(22)))
            SimulationStarted?.Invoke(_points);
        }

        if (GUILayout.Button("Stop Simulation", GUILayout.Height(22)))
          SimulationStopped?.Invoke();
      }
    }

    private void DrawStatRow(string label, StatKind statKind, float baseValue = 0f)
    {
      StatModifiers statModifiers = GetStatModifiersOrDefault(statKind);
      if (Mathf.Approximately(statModifiers.Multiplicative, 0f))
        statModifiers.Multiplicative = 1f;

      float final = CalculateFinal(baseValue, statModifiers);

      GUILayout.BeginVertical(SimulationStyles.RowBox);
      DrawFinalLine(label, final);
      DrawBreakdownLine(baseValue, statModifiers);
      GUILayout.EndVertical();
    }

    private void DrawFinalLine(string label, float final)
    {
      using (new EditorGUILayout.HorizontalScope())
      {
        EditorGUILayout.LabelField(label, SimulationStyles.RowTitle);
        GUILayout.FlexibleSpace();

        using (ScopeGUI.ApplyColor(SimulationStyles.GetFinalColor(final)))
          EditorGUILayout.LabelField(final.ToString("0.##"), SimulationStyles.RowValue, GUILayout.Width(80));
      }
    }

    private void DrawBreakdownLine(float baseValue, StatModifiers m)
    {
      EditorGUILayout.LabelField(
        $"base {baseValue:0.##}   |   +{m.Flat:0.##}   |   +{m.Additive:P0}   |   ×{m.Multiplicative:0.##}",
        SimulationStyles.RowSub);
    }

    private StatModifiers GetStatModifiersOrDefault(StatKind statKind)
    {
      return _simulationSystem.AggregatedStats.TryGetValue(statKind, out StatModifiers statModifiers)
        ? statModifiers
        : StatModifiers.Default;
    }

    private float CalculateFinal(float baseValue, StatModifiers statModifiers) =>
      (baseValue + statModifiers.Flat) * (1f + statModifiers.Additive) * statModifiers.Multiplicative;
  }
}