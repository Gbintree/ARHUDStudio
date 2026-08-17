using UnityEngine;

public class CameraPathFollower : MonoBehaviour
{
    public ClickPathCreator path;
    public float duration = 11.17f;  // seconds for full lap
    public bool loop = true;
    public bool lookForward = true;
    public float lookAhead = 0.1f; // how far ahead to look

    private float t = 0f;

    void Update()
    {
        if (path == null || path.points.Count < 2) return;

        float pathLength = path.points.Count - 1;
        float speed = pathLength / duration;

        t += speed * Time.deltaTime;

        if (loop)
        {
            t = Mathf.Repeat(t, pathLength);
        }
        else
        {
            t = Mathf.Clamp(t, 0f, pathLength);
        }

        Vector3 pos = path.GetPointOnPath(t);
        transform.position = pos + Vector3.up * 2f; // raise camera slightly

        if (lookForward)
        {
            float t2 = t + lookAhead;
            if (loop)
                t2 = Mathf.Repeat(t2, pathLength);
            else
                t2 = Mathf.Clamp(t2, 0f, pathLength);

            Vector3 forwardPos = path.GetPointOnPath(t2);
            Vector3 dir = (forwardPos - pos);
            if (dir.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.LookRotation(dir.normalized, Vector3.up);
        }
    }
}
