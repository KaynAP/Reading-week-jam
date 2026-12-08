using UnityEditor;
using UnityEngine;

public class LaserMazeEditorWindow : EditorWindow
{
    private enum Tool { Mirror, Spawner, Goal, Obstacle, Erase }

    [SerializeField] private LaserMazeBuilder builder = new LaserMazeBuilder();
    [SerializeField] private LaserMazeConfig config;
    [SerializeField] private Tool tool = Tool.Mirror;
    [SerializeField] private float cellSize = 40f;
    private Vector2 scroll;

    private static readonly Color GridColor = new Color(1f, 1f, 1f);
    private static readonly Color MirrorColor = new Color(0.20f, 0.45f, 0.65f);
    private static readonly Color SpawnerColor = new Color(0.75f, 0.30f, 0.30f);
    private static readonly Color GoalColor = new Color(0.25f, 0.65f, 0.35f);
    private static readonly Color ObstacleColor = new Color(0.9f, 0.2f, 0.2f);

    [MenuItem("Tools/Laser Maze Editor")]
    public static void Open() => GetWindow<LaserMazeEditorWindow>("Laser Maze Editor");

    private void OnGUI()
    {
        DrawConfigSection();
        EditorGUILayout.Space();
        DrawSettings();
        EditorGUILayout.Space();
        DrawGrid();
        EditorGUILayout.Space();
        DrawSaveSection();
    }


    private void DrawConfigSection()
    {
        EditorGUILayout.LabelField("Config", EditorStyles.boldLabel);
        config = (LaserMazeConfig)EditorGUILayout.ObjectField("Maze Config", config, typeof(LaserMazeConfig), false);

        using (new EditorGUILayout.HorizontalScope())
        {
            using (new EditorGUI.DisabledScope(config == null))
            {
                if (GUILayout.Button("Load From Config"))
                {
                    Undo.RecordObject(this, "Load Laser Maze");
                    builder.LoadFrom(config);
                }
            }
            if (GUILayout.Button("Clear All"))
            {
                Undo.RecordObject(this, "Clear Laser Maze");
                builder.Clear();
            }
        }
    }

    private void DrawSettings()
    {
        EditorGUILayout.LabelField("Settings", EditorStyles.boldLabel);

        EditorGUI.BeginChangeCheck();
        Vector2Int newSize = EditorGUILayout.Vector2IntField("Grid Size", builder.gridSize);
        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(this, "Resize Laser Maze");
            builder.SetGridSize(new Vector2Int(Mathf.Clamp(newSize.x, 1, 40), Mathf.Clamp(newSize.y, 1, 40)));
        }

        cellSize = EditorGUILayout.Slider("Cell Size", cellSize, 24f, 64f);

        tool = (Tool)GUILayout.Toolbar((int)tool, new[] { "Mirror", "Spawner", "Goal", "Obstacle", "Erase" });

    
    }

    private void DrawGrid()
    {
        Vector2Int size = builder.gridSize;
        scroll = EditorGUILayout.BeginScrollView(scroll, GUILayout.MinHeight(cellSize * Mathf.Min(size.y, 10) + 10));


        for (int y = size.y - 1; y >= 0; y--)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                for (int x = 0; x < size.x; x++)
                    DrawCell(new Vector2Int(x, y));
                GUILayout.FlexibleSpace();
            }
        }

        EditorGUILayout.EndScrollView();
    }

    private void DrawCell(Vector2Int cell)
    {
        Rect r = GUILayoutUtility.GetRect(cellSize, cellSize, GUILayout.Width(cellSize), GUILayout.Height(cellSize));
        Rect inner = new Rect(r.x + 1, r.y + 1, r.width - 2, r.height - 2);

        int spawnerIdx = builder.SpawnerIndexAt(cell);
        int mirrorIdx = builder.MirrorIndexAt(cell);
        bool goal = builder.HasGoalAt(cell);
        bool obstacle = builder.HasObstacleAt(cell);
        Color bg = spawnerIdx >= 0 ? SpawnerColor
                 : mirrorIdx >= 0 ? MirrorColor
                 : goal ? GoalColor
                 : obstacle ? ObstacleColor
                 : GridColor;

        if (Event.current.type == EventType.Repaint)
        {
            EditorGUI.DrawRect(inner, bg);

            if (mirrorIdx >= 0)
                DrawMirrorLine(inner, builder.mirrorData[mirrorIdx].direction);
        }

        string label = "";
        if (spawnerIdx >= 0) label = Arrow(builder.spawnerData[spawnerIdx].startingDirection);
        else if (goal) label = "G";
        else if (obstacle) label = "O";

        if (label.Length > 0)
        {
            var style = new GUIStyle(EditorStyles.boldLabel)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.RoundToInt(cellSize * 0.45f),
                normal = { textColor = Color.white }
            };
            GUI.Label(inner, label, style);
        }

        if (mirrorIdx >= 0)
        {
            var small = new GUIStyle(EditorStyles.miniLabel)
            {
                alignment = TextAnchor.UpperLeft,
                normal = { textColor = new Color(1f, 1f, 1f, 0.8f) }
            };
            GUI.Label(inner, $"{LaserMazeMirror.Angles[builder.mirrorData[mirrorIdx].direction]:0}\u00B0", small);
        }

        Event e = Event.current;
        if (e.type == EventType.MouseDown && r.Contains(e.mousePosition))
        {
            Undo.RecordObject(this, "Edit Laser Maze");
            HandleClick(cell, e.button == 1);
            e.Use();
            Repaint();
        }
    }


    private void DrawMirrorLine(Rect cellRect, int angleIndex)
    {
        float rad = LaserMazeMirror.Angles[angleIndex] * Mathf.Deg2Rad;
        Vector2 dir = new Vector2(Mathf.Cos(rad), -Mathf.Sin(rad));
        Vector2 center = cellRect.center;
        float half = cellRect.width * 0.4f;

        Handles.color = Color.white;
        Handles.DrawAAPolyLine(4f, center - dir * half, center + dir * half);
    }

    private void HandleClick(Vector2Int cell, bool rightClick)
    {
        if (rightClick || tool == Tool.Erase)
        {
            builder.RemoveAt(cell);
            return;
        }

        int spawnerIdx = builder.SpawnerIndexAt(cell);
        int mirrorIdx = builder.MirrorIndexAt(cell);
        bool goal = builder.HasGoalAt(cell);
        bool obstacle = builder.HasObstacleAt(cell);
        switch (tool)
        {
            case Tool.Mirror:
                if (mirrorIdx >= 0) builder.RotateMirror(mirrorIdx);
                else builder.AddMirror(cell, 0);       
                break;

            case Tool.Spawner:
                if (spawnerIdx >= 0) builder.RotateSpawner(spawnerIdx);
                else builder.AddSpawner(cell, LaserDirection.Up);
                break;

            case Tool.Goal:
                if (goal) builder.RemoveAt(cell);
                else builder.AddGoal(cell);
                break;
            case Tool.Obstacle:
                if (obstacle) builder.RemoveAt(cell);
                else builder.AddObstacle(cell);
                break;
        }
    }

    private void DrawSaveSection()
    {



        using (new EditorGUILayout.HorizontalScope())
        {
            using (new EditorGUI.DisabledScope(config == null))
            {
                if (GUILayout.Button("Save To Config", GUILayout.Height(28)))
                    SaveToConfig(config);
            }
            if (GUILayout.Button("Save As New...", GUILayout.Height(28)))
                SaveAsNew();
        }
    }


    private void SaveToConfig(LaserMazeConfig target)
    {
        Undo.RecordObject(target, "Save Laser Maze");
        builder.ApplyTo(target);
        EditorUtility.SetDirty(target);
        AssetDatabase.SaveAssets();
        ShowNotification(new GUIContent("Saved"));
    }

    private void SaveAsNew()
    {
        string path = EditorUtility.SaveFilePanelInProject(
            "Save Laser Maze Config", "LaserMazeConfig", "asset", "Choose where to save the config");
        if (string.IsNullOrEmpty(path)) return;

        var asset = CreateInstance<LaserMazeConfig>();
        AssetDatabase.CreateAsset(asset, path);
        config = asset;
        SaveToConfig(asset);
    }


    private static string Arrow(LaserDirection d)
    {
        switch (d)
        {
            case LaserDirection.Up: return "\u2191";
            case LaserDirection.Down: return "\u2193";
            case LaserDirection.Left: return "\u2190";
            case LaserDirection.Right: return "\u2192";
            default: return "?";
        }
    }
}