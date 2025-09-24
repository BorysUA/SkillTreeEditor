### Skill Tree Editor & Simulation Tool

A visual node-based editor for designing and testing skill trees inside Unity.
Designed to be intuitive for game designers and cleanly structured for developers.
Built with Undo support, stat aggregation, and a live simulation mode.


### 🎯 Features
- **Node-based editor** — visually connect skills via directional edges.
- **Undo/Redo friendly** — changes tracked via Unity's `Undo` system.
- **Modular stat system** — supports flat, additive, and multiplicative modifiers.

<p align="center">
  <img src="./media/skill_tree_1.gif" alt="Gameplay Part 1" width="800" style="margin-right:10px;">
</p>

### 🧪 Simulation Mode

-  **Point-based unlocking** — spend points to activate nodes.
-  **Stat preview** — see aggregated stats for unlocked nodes.
-  **Unlock rules** — unlock nodes based on rules (e.g. roots, unlocked parents, cost)  
  
<p align="center">
  <img src="./media/skill_tree_2.gif" alt="Gameplay Part 1" width="800" style="margin-right:10px;">
</p>


### 🛠 Architecture Highlights

- **EditorWindow**: main entry point with modular subviews (Canvas, Toolbar, Inspector, Simulation)
- **SkillTreeController**: handles all input, manages selection, modes, and delegates to services
- **Views**: encapsulate UI layout, styles, and per-feature drawing logic (Nodes, Edges, Simulation, etc.)
- **SkillTreeService**: manages graph structure (nodes, edges), uses Undo API and AssetDatabase
- **SkillTreeModel**: cached graph state for fast queries (nodes by ID, roots, edges, etc.)
- **SkillTreeAsset**: serialized ScriptableObject storing the node graph for runtime export
- **SimulationSystem**: controls unlock/lock logic, points spending, and available node detection
- **SimulationModel**: stores simulation state (available points, unlocked nodes, aggregated stats)




