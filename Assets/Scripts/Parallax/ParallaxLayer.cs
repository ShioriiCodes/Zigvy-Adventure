using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ParallaxLayer : MonoBehaviour
{
    [Range(0f, 1f)]
    public float parallaxFactor = 0.1f;

    [Tooltip("If true, the layer will loop horizontally by shifting by sprite width when the camera moves far enough.")]
    public bool infiniteHorizontal = true;

    private SpriteRenderer sr;
    private float spriteWidthLocal;
    private float spriteWidthWorld;
    private float relCamX; // camera movement relative to this layer (world units)

    private Transform tileLeft;
    private Transform tileRight;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        CacheSpriteWidths();

        if (infiniteHorizontal)
            EnsureHorizontalTiles();
    }

    void OnValidate()
    {
        if (parallaxFactor < 0f) parallaxFactor = 0f;
        if (parallaxFactor > 1f) parallaxFactor = 1f;
    }

    void CacheSpriteWidths()
    {
        spriteWidthLocal = 0f;
        spriteWidthWorld = 0f;

        if (sr == null) return;
        if (sr.sprite == null) return;

        spriteWidthLocal = sr.sprite.bounds.size.x;
        spriteWidthWorld = spriteWidthLocal * Mathf.Abs(transform.lossyScale.x);
    }

    void EnsureHorizontalTiles()
    {
        if (sr == null || sr.sprite == null) return;
        if (spriteWidthLocal <= 0.0001f) return;

        // Create two child tiles so the layer can loop seamlessly (if art is tileable).
        if (tileLeft == null)
            tileLeft = CreateTileChild("Tile_L", -spriteWidthLocal);
        if (tileRight == null)
            tileRight = CreateTileChild("Tile_R", spriteWidthLocal);
    }

    Transform CreateTileChild(string name, float localX)
    {
        // If it already exists (e.g. prefab), reuse it.
        Transform existing = transform.Find(name);
        if (existing != null)
            return existing;

        GameObject go = new GameObject(name);
        go.transform.SetParent(transform, false);
        go.transform.localPosition = new Vector3(localX, 0f, 0f);
        go.transform.localRotation = Quaternion.identity;
        go.transform.localScale = Vector3.one;

        SpriteRenderer childSr = go.AddComponent<SpriteRenderer>();
        childSr.sprite = sr.sprite;
        childSr.color = sr.color;
        childSr.flipX = sr.flipX;
        childSr.flipY = sr.flipY;
        childSr.sortingLayerID = sr.sortingLayerID;
        childSr.sortingOrder = sr.sortingOrder;
        childSr.material = sr.sharedMaterial;

        return go.transform;
    }

    public void ApplyParallax(Vector3 cameraDelta)
    {
        float f = parallaxFactor;

        // Delta-based parallax = no drifting.
        Vector3 move = new Vector3(cameraDelta.x * f, cameraDelta.y * f, 0f);
        transform.position += move;

        if (!infiniteHorizontal) return;
        if (spriteWidthWorld <= 0.0001f) return;

        // Camera movement relative to this layer after parallax is applied.
        // (Camera moved full delta, layer moved delta*f, so relative is delta*(1-f).)
        relCamX += cameraDelta.x * (1f - f);

        // Loop when the camera has moved beyond one sprite width relative to this layer.
        int guard = 0;
        while (Mathf.Abs(relCamX) >= spriteWidthWorld && guard < 5)
        {
            float dir = Mathf.Sign(relCamX);
            transform.position += new Vector3(spriteWidthWorld * dir, 0f, 0f);
            relCamX -= spriteWidthWorld * dir;
            guard++;
        }
    }
}

