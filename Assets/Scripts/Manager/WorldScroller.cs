using UnityEngine;

/// <summary>
/// Single source of truth for how fast the world rushes past the player.
/// Everything that "moves toward the player" should read WorldScroller.Speed
/// (units per second, along -Z) instead of keeping its own speed.
/// </summary>
public class WorldScroller : MonoBehaviour
{
    /// <summary>Current world speed in units per second. 0 while stopped.</summary>
    public static float Speed { get; private set; }

    /// <summary>Distance the world should move this frame.</summary>
    public static float FrameDelta => Speed * Time.deltaTime;

    [SerializeField] private float baseSpeed = 5f;

    [Tooltip("Temporary scaling, e.g. 1.5 during a speed boost.")]
    [SerializeField] private float speedMultiplier = 1f;

    [SerializeField] private bool isStopped;

    private void OnEnable()
    {
        ApplySpeed();
    }

    private void OnDisable()
    {
        Speed = 0f;
    }

    private void OnValidate()
    {
        // Lets you tweak values in the inspector while playing.
        if (Application.isPlaying && isActiveAndEnabled)
        {
            ApplySpeed();
        }
    }

    public void SetMultiplier(float multiplier)
    {
        speedMultiplier = Mathf.Max(0f, multiplier);
        ApplySpeed();
    }

    public void Stop()
    {
        isStopped = true;
        ApplySpeed();
    }

    public void Resume()
    {
        isStopped = false;
        ApplySpeed();
    }

    private void ApplySpeed()
    {
        Speed = isStopped ? 0f : baseSpeed * speedMultiplier;
    }
}
