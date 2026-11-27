using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A circle outline drawn by code (no sprite needed), centered on this object's pivot.
/// Used for the accuracy circles around the crosshair.
/// </summary>
[RequireComponent(typeof(CanvasRenderer))]
public class ReticleRing : MaskableGraphic
{
    [SerializeField] float radius = 50f;
    [SerializeField] float thickness = 2f;
    [SerializeField, Range(8, 256)] int segments = 96;

    [Tooltip("0 = solid line. Otherwise the ring is split into this many dashes.")]
    [SerializeField, Min(0)] int dashes = 0;
    [SerializeField, Range(0.1f, 0.9f)] float dashFill = 0.6f;

    public void SetRadius(float newRadius)
    {
        if (Mathf.Approximately(radius, newRadius)) return;

        radius = newRadius;
        SetVerticesDirty();
    }

    protected override void Awake()
    {
        base.Awake();
        raycastTarget = false; // the rings must never block clicks
    }

#if UNITY_EDITOR
    protected override void OnValidate()
    {
        base.OnValidate();
        SetVerticesDirty();
    }
#endif

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        if (radius <= 0.01f) return;

        float half = thickness * 0.5f;
        float inner = Mathf.Max(0f, radius - half);
        float outer = radius + half;

        int total = Mathf.Max(8, segments);
        int perDash = dashes > 0 ? Mathf.Max(2, total / dashes) : 0;
        int drawn = perDash > 0 ? Mathf.Max(1, Mathf.RoundToInt(perDash * dashFill)) : 0;

        for (int i = 0; i < total; i++)
        {
            if (perDash > 0 && (i % perDash) >= drawn) continue;

            float a0 = (float)i / total * Mathf.PI * 2f;
            float a1 = (float)(i + 1) / total * Mathf.PI * 2f;

            Vector2 d0 = new Vector2(Mathf.Cos(a0), Mathf.Sin(a0));
            Vector2 d1 = new Vector2(Mathf.Cos(a1), Mathf.Sin(a1));

            int v = vh.currentVertCount;

            AddVertex(vh, d0 * inner);
            AddVertex(vh, d0 * outer);
            AddVertex(vh, d1 * outer);
            AddVertex(vh, d1 * inner);

            vh.AddTriangle(v, v + 1, v + 2);
            vh.AddTriangle(v, v + 2, v + 3);
        }
    }

    private void AddVertex(VertexHelper vh, Vector2 position)
    {
        UIVertex vertex = UIVertex.simpleVert;
        vertex.color = color;
        vertex.position = position;
        vh.AddVert(vertex);
    }
}
