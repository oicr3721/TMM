
using UnityEngine;
using UnityEngine.UI;

public class ArcGraphic : MaskableGraphic
{
    [Range(0f, 360f)]
    public float startAngle = 0f;

    [Range(0f, 360f)]
    public float sweepAngle = 90f;

    [Range(1f, 30f)]
    public float thickness = 12f;

    [Range(10, 100)]
    public int segments = 40;

    protected override void OnEnable()
    {
        base.OnEnable();
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        float radius = Mathf.Min(
            rectTransform.rect.width,
            rectTransform.rect.height
        ) * 0.5f;

        float innerRadius = Mathf.Max(0f, radius - thickness);

        int count = Mathf.Max(1, segments);

        for (int i = 0; i < count; i++)
        {
            float angle1 = startAngle + sweepAngle * i / count;
            float angle2 = startAngle + sweepAngle * (i + 1) / count;

            float rad1 = angle1 * Mathf.Deg2Rad;
            float rad2 = angle2 * Mathf.Deg2Rad;

            Vector2 outer1 = new Vector2(
                Mathf.Sin(rad1), Mathf.Cos(rad1)
            ) * radius;

            Vector2 outer2 = new Vector2(
                Mathf.Sin(rad2), Mathf.Cos(rad2)
            ) * radius;

            Vector2 inner1 = new Vector2(
                Mathf.Sin(rad1), Mathf.Cos(rad1)
            ) * innerRadius;

            Vector2 inner2 = new Vector2(
                Mathf.Sin(rad2), Mathf.Cos(rad2)
            ) * innerRadius;

            int index = vh.currentVertCount;

            UIVertex v = UIVertex.simpleVert;
            v.color = color;

            v.position = outer1;
            vh.AddVert(v);

            v.position = outer2;
            vh.AddVert(v);

            v.position = inner2;
            vh.AddVert(v);

            v.position = inner1;
            vh.AddVert(v);

            vh.AddTriangle(index, index + 1, index + 2);
            vh.AddTriangle(index, index + 2, index + 3);
        }
    }

    public void SetArc(float start, float sweep)
    {
        startAngle = start;
        sweepAngle = sweep;

        SetVerticesDirty();
    }

    private void OnValidate()
    {
        SetVerticesDirty();
    }
}
