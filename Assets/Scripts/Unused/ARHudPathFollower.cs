using System.Collections.Generic;
using UnityEngine;

public class ARHudPathFollower : MonoBehaviour
{
    [Header("Path Data (normalized CSV)")]
    [Tooltip("CSV with columns: x_norm,y_norm (0~1)")]
    public TextAsset csvFile;

    [Header("Scene Objects")]
    [Tooltip("The object that moves along the path (HUD marker, icon, etc.)")]
    public Transform marker;

    [Header("Path Scale (in Unity units)")]
    public float mapWidth = 10f;   // X range in world/local space
    public float mapHeight = 10f;  // Z range in world/local space

    [Header("Animation Settings")]
    public float speed = 2f;       // Units per second along the path
    public bool loop = true;

    private List<Vector3> _points = new List<Vector3>();
    private int _currentIndex = 0;
    private float _segmentT = 0f;

    void Start()
    {
        if (csvFile == null)
        {
            Debug.LogError("ARHudPathFollower: csvFile not assigned.");
            enabled = false;
            return;
        }

        if (marker == null)
        {
            Debug.LogError("ARHudPathFollower: marker not assigned.");
            enabled = false;
            return;
        }

        LoadPathFromCsv();
        if (_points.Count < 2)
        {
            Debug.LogError("ARHudPathFollower: Not enough points in CSV.");
            enabled = false;
            return;
        }

        // Start marker at first point
        marker.position = transform.TransformPoint(_points[0]);
    }

    void Update()
    {
        if (_points.Count < 2) return;

        Vector3 p0 = _points[_currentIndex];
        Vector3 p1 = _points[_currentIndex + 1];

        float segmentLength = Vector3.Distance(p0, p1);
        if (segmentLength < 0.0001f)
        {
            AdvanceSegment();
            return;
        }

        // Move along current segment
        _segmentT += (speed * Time.deltaTime) / segmentLength;
        _segmentT = Mathf.Clamp01(_segmentT);

        Vector3 pos = Vector3.Lerp(p0, p1, _segmentT);
        marker.position = transform.TransformPoint(pos);

        // When segment finished, go to next
        if (_segmentT >= 1f)
        {
            AdvanceSegment();
        }
    }

    private void AdvanceSegment()
    {
        _segmentT = 0f;
        _currentIndex++;

        if (_currentIndex >= _points.Count - 1)
        {
            if (loop)
            {
                _currentIndex = 0;
            }
            else
            {
                enabled = false; // stop at end
            }
        }
    }

    private void LoadPathFromCsv()
    {
        _points.Clear();

        string[] lines = csvFile.text.Split('\n');
        foreach (string line in lines)
        {
            var trimmed = line.Trim();
            if (string.IsNullOrEmpty(trimmed)) continue;
            if (trimmed.StartsWith("x")) continue; // skip header

            string[] parts = trimmed.Split(',');
            if (parts.Length < 2) continue;

            if (float.TryParse(parts[0], out float xNorm) &&
                float.TryParse(parts[1], out float yNorm))
            {
                // Map normalized (0~1) to Unity coordinates
                float x = (xNorm - 0.5f) * mapWidth;   // center around 0
                float z = (yNorm - 0.5f) * mapHeight;  // use Z for forward axis
                _points.Add(new Vector3(x, 0f, z));
            }
        }

        Debug.Log($"ARHudPathFollower: Loaded {_points.Count} points from CSV.");
    }

    // Optional: visualize path in editor
    void OnDrawGizmosSelected()
    {
        if (_points == null || _points.Count < 2) return;

        Gizmos.color = Color.yellow;
        for (int i = 0; i < _points.Count - 1; i++)
        {
            Vector3 a = transform.TransformPoint(_points[i]);
            Vector3 b = transform.TransformPoint(_points[i + 1]);
            Gizmos.DrawLine(a, b);
        }
    }
}
