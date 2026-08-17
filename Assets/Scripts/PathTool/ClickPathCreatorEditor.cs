#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ClickPathCreator))]
public class ClickPathCreatorEditor : Editor
{
    private ClickPathCreator creator;

    private void OnEnable()
    {
        creator = (ClickPathCreator)target;
        SceneView.duringSceneGui += OnSceneGUI;
    }

    private void OnDisable()
    {
        SceneView.duringSceneGui -= OnSceneGUI;
    }

    private void OnSceneGUI(SceneView sceneView)
    {
        if (creator == null) return;

        Event e = Event.current;

        // Ctrl + Left Click to add a point on the plane
        if (e.type == EventType.MouseDown && e.button == 0 && e.control)
        {
            Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                creator.points.Add(hit.point);
                EditorUtility.SetDirty(creator);
                e.Use();
            }
        }

        // Press Backspace to remove last point
        if (e.type == EventType.KeyDown && e.keyCode == KeyCode.Backspace)
        {
            if (creator.points.Count > 0)
            {
                creator.points.RemoveAt(creator.points.Count - 1);
                EditorUtility.SetDirty(creator);
                e.Use();
            }
        }
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        if (GUILayout.Button("Clear Points"))
        {
            Undo.RecordObject(creator, "Clear Points");
            creator.points.Clear();
        }
    }
}
#endif
