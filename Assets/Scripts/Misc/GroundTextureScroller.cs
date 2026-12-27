using UnityEngine;

/// <summary>
/// Scrolls the ground texture toward -Z at WorldScroller.Speed so the ground
/// looks like it is moving under the player. The mesh and its collider stay
/// still, which avoids moving a MeshCollider every frame.
/// </summary>
[RequireComponent(typeof(Renderer))]
public class GroundTextureScroller : MonoBehaviour
{
    [Tooltip("How many world units one full repeat of the texture covers.")]
    [SerializeField] private float worldUnitsPerRepeat = 10f;

    [Tooltip("Set the material tiling from the ground's size so the texture is not stretched.")]
    [SerializeField] private bool autoTiling = true;

    private static readonly int BaseMapId = Shader.PropertyToID("_BaseMap");
    private static readonly int MainTexId = Shader.PropertyToID("_MainTex");

    private Material material;
    private int textureId;
    private float repeatLengthZ;
    private float offsetY;

    private void Awake()
    {
        var groundRenderer = GetComponent<Renderer>();

        // .material creates a per-renderer instance, so the shared asset is not modified.
        material = groundRenderer.material;
        textureId = material.HasProperty(BaseMapId) ? BaseMapId : MainTexId;

        Vector2 tiling = material.GetTextureScale(textureId);
        if (autoTiling && worldUnitsPerRepeat > 0f)
        {
            Vector3 size = groundRenderer.bounds.size; // world space, includes scale
            tiling = new Vector2(size.x / worldUnitsPerRepeat, size.z / worldUnitsPerRepeat);
            material.SetTextureScale(textureId, tiling);
        }

        // World length (Z) covered by one repeat of the texture.
        Vector3 worldSize = groundRenderer.bounds.size;
        repeatLengthZ = tiling.y > 0f ? worldSize.z / tiling.y : worldUnitsPerRepeat;
    }

    private void Update()
    {
        if (repeatLengthZ <= 0f)
        {
            return;
        }

        // On a Unity Plane, V grows toward -Z, so lowering the offset moves the pattern toward -Z.
        offsetY = Mathf.Repeat(offsetY - WorldScroller.FrameDelta / repeatLengthZ, 1f);

        Vector2 offset = material.GetTextureOffset(textureId);
        offset.y = offsetY;
        material.SetTextureOffset(textureId, offset);
    }

    private void OnDestroy()
    {
        if (material != null)
        {
            Destroy(material);
        }
    }
}
