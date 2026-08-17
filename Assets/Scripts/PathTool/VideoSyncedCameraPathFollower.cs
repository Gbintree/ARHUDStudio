using UnityEngine;
using UnityEngine.Video;

public class VideoSyncedCameraPathFollower : MonoBehaviour
{
    public bool followEnabled = true;

    [Header("References")]
    public ClickPathCreator path;     // your path object
    public VideoPlayer videoPlayer;   // your VideoPlayer

    [Header("Camera Offset")]
    public float heightOffset = 2f;   // lift camera above plane
    public Vector3 extraOffset;       // optional local offset

    [Header("Look Direction")]
    public bool lookForward = true;
    public float lookAheadSeconds = 0.2f; // how far ahead along video time

    void Update()
    {
        if (!followEnabled)
        return;

        if (path == null || path.points == null || path.points.Count < 2)
            return;

        if (videoPlayer == null || !videoPlayer.isPrepared || videoPlayer.length <= 0.01)
            return;

        // 0..1 progress based on video playback
        float progress = Mathf.Clamp01((float)(videoPlayer.time / videoPlayer.length));

        // Map 0..1 to path parameter range
        // For open path: 0..(points.Count - 1)
        // For closed path: 0..points.Count (wraps around inside GetPointOnPath if you want)
        float maxT = path.closed ? path.points.Count : (path.points.Count - 1);
        float t = progress * maxT;

        // Position from path
        Vector3 basePos = path.GetPointOnPath(t);
        Vector3 worldPos = basePos + Vector3.up * heightOffset + extraOffset;

        transform.position = worldPos;

        if (lookForward)
        {
            // Look slightly ahead along the video timeline
            double futureTime = videoPlayer.time + lookAheadSeconds;
            futureTime = Mathf.Clamp01((float)(futureTime / videoPlayer.length)) * videoPlayer.length;

            float futureProgress = Mathf.Clamp01((float)(futureTime / videoPlayer.length));
            float futureT = futureProgress * maxT;

            Vector3 futurePos = path.GetPointOnPath(futureT) + Vector3.up * heightOffset + extraOffset;
            Vector3 dir = (futurePos - worldPos);

            if (dir.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.LookRotation(dir.normalized, Vector3.up);
        }
    }
}
