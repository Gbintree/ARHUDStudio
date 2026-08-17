using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class HUDUIController : MonoBehaviour
{
    [Header("Scene References")]
    public GameObject shadowCatcherPlane;          // plane with ShadowCatcher material
    public Light hudLight;                         // light that casts HUD shadows
    public VideoPlayer videoPlayer;                // your VideoPlayer
    public VideoSyncedCameraPathFollower follower; // camera/path follower

    [Header("Optional UI Elements (for initial sync)")]
    public Toggle shadowToggle;
    public Toggle lightToggle;

    void Start()
    {
        // Initialize UI state from scene state (optional)
        if (shadowToggle != null && shadowCatcherPlane != null)
            shadowToggle.isOn = shadowCatcherPlane.activeSelf;

        if (lightToggle != null && hudLight != null)
            lightToggle.isOn = hudLight.enabled;
    }

    // 1. Toggle ShadowCatcherPlane (on/off => shadow on/off)
    public void OnShadowToggleChanged(bool isOn)
    {
        if (shadowCatcherPlane != null)
            shadowCatcherPlane.SetActive(isOn);
    }

    // 2. Toggle Light (on/off)
    public void OnLightToggleChanged(bool isOn)
    {
        if (hudLight != null)
            hudLight.enabled = isOn;
    }

    // 3. Play from start (video + follower)
    public void OnPlayFromStart()
    {
        if (videoPlayer != null)
        {
            videoPlayer.time = 0;
            videoPlayer.Play();
        }

        if (follower != null)
            follower.followEnabled = true;
    }

    // 4. Pause (freeze video + follower)
    public void OnPause()
    {
        if (videoPlayer != null)
            videoPlayer.Pause();

        if (follower != null)
            follower.followEnabled = false;
    }

    // 5. Resume (continue from current position)
    public void OnResume()
    {
        if (videoPlayer != null)
            videoPlayer.Play();

        if (follower != null)
            follower.followEnabled = true;
    }
}
