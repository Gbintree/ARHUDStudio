using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class ClickPathCreator : MonoBehaviour
{
    [Tooltip("World-space points on the plane (click to add in Scene view).")]
    public List<Vector3> points = new List<Vector3>();

    [Tooltip("Draws the path in the Scene view.")]
    public bool drawGizmos = true;

    [Tooltip("Close the path (loop).")]
    public bool closed = false;

    [Range(2, 200)]
    public int gizmoSubdivisions = 50;

    // Catmull-Rom spline evaluation (0..pointsCount)
    public Vector3 GetPointOnPath(float t)
    {
        if (points == null || points.Count < 2)
            return transform.position;

        int count = points.Count;
        if (closed) t = Mathf.Repeat(t, count);
        else t = Mathf.Clamp(t, 0f, count - 1);

        int i0 = Mathf.FloorToInt(t);             // segment index
        float u = t - i0;                          // local 0..1

        int i1 = i0 + 1;
        int iMinus = i0 - 1;
        int iPlus = i1 + 1;

        if (closed)
        {
            iMinus = (iMinus + count) % count;
            i0     = (i0     + count) % count;
            i1     = (i1     + count) % count;
            iPlus  = (iPlus  + count) % count;
        }
        else
        {
            iMinus = Mathf.Clamp(iMinus, 0, count - 1);
            i0     = Mathf.Clamp(i0,     0, count - 1);
            i1     = Mathf.Clamp(i1,     0, count - 1);
            iPlus  = Mathf.Clamp(iPlus,  0, count - 1);
        }

        Vector3 p0 = points[iMinus];
        Vector3 p1 = points[i0];
        Vector3 p2 = points[i1];
        Vector3 p3 = points[iPlus];

        return CatmullRom(p0, p1, p2, p3, u);
    }

    private Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float t2 = t * t;
        float t3 = t2 * t;

        return 0.5f * ((2f * p1) +
                       (-p0 + p2) * t +
                       (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 +
                       (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
    }

    private void OnDrawGizmos()
    {
        if (!drawGizmos || points == null || points.Count < 2)
            return;

        Gizmos.color = Color.red;

        Vector3 prev = GetPointOnPath(0f);
        int steps = gizmoSubdivisions * points.Count;

        for (int i = 1; i <= steps; i++)
        {
            float t = (float)i / steps * (closed ? points.Count : (points.Count - 1));
            Vector3 curr = GetPointOnPath(t);
            Gizmos.DrawLine(prev, curr);
            prev = curr;
        }

        // draw control points
        Gizmos.color = Color.yellow;
        foreach (var p in points)
        {
            Gizmos.DrawSphere(p, 0.2f);
        }
    }
}
