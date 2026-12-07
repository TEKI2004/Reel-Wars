using UnityEngine;
using UnityEngine.UIElements;

[UxmlElement]
public partial class SimonSegment : VisualElement
{
    private static readonly Color InactiveColor = new Color32(100, 100, 100, 255);

    private readonly VisualElement wideGlow;
    private readonly VisualElement glow;
    private readonly VisualElement face;

    private Color activeColor = Color.white;
    private bool isLit;

    [UxmlAttribute]
    public Color ActiveColor
    {
        get => activeColor;
        set
        {
            if (activeColor == value)
                return;

            activeColor = value;
            RefreshColors();
        }
    }

    [UxmlAttribute]
    public bool IsLit
    {
        get => isLit;
        set => SetLit(value);
    }

    public SimonSegment()
    {
        pickingMode = PickingMode.Position;

        VisualElement inactiveFace = new() { pickingMode = PickingMode.Ignore };
        inactiveFace.AddToClassList("simon-segment-base");
        inactiveFace.generateVisualContent += context => Draw(context, inactiveFace.contentRect, InactiveColor);

        VisualElement lightRoot = new() { pickingMode = PickingMode.Ignore };
        lightRoot.AddToClassList("simon-segment-light");

        wideGlow = CreateLayer("simon-segment-wide-glow", 0f);
        glow = CreateLayer("simon-segment-glow", 0.5f);
        face = CreateLayer("simon-segment-face", 0.7f);

        lightRoot.Add(wideGlow);
        lightRoot.Add(glow);
        lightRoot.Add(face);

        Add(inactiveFace);
        Add(lightRoot);
    }

    public void SetLit(bool active)
    {
        if (isLit == active)
            return;

        isLit = active;
        EnableInClassList("simon-lit", active);
    }

    public override bool ContainsPoint(Vector2 localPoint)
    {
        Rect rect = contentRect;
        float size = Mathf.Min(rect.width, rect.height);

        if (size <= 0f)
            return false;

        Vector2 offset = localPoint - rect.center;
        float radius = offset.magnitude;

        float innerRadius = size * 0.27f;
        float outerRadius = size * 0.47f;

        if (radius < innerRadius || radius > outerRadius)
            return false;

        float sideInset = size * 0.03f;
        float angle = Mathf.Atan2(Mathf.Abs(offset.y), offset.x) * Mathf.Rad2Deg;
        float maxAngle = 45f - Mathf.Asin(sideInset / radius) * Mathf.Rad2Deg;

        return angle <= maxAngle;
    }

    private VisualElement CreateLayer(string className, float whiteness)
    {
        VisualElement layer = new() { pickingMode = PickingMode.Ignore };

        layer.AddToClassList(className);
        layer.generateVisualContent += context => Draw(context, layer.contentRect, Color.Lerp(activeColor, Color.white, whiteness));

        return layer;
    }

    private void RefreshColors()
    {
        wideGlow.MarkDirtyRepaint();
        glow.MarkDirtyRepaint();
        face.MarkDirtyRepaint();
    }

    private static void Draw(MeshGenerationContext context, Rect rect, Color color)
    {
        float size = Mathf.Min(rect.width, rect.height);

        if (size <= 0f)
            return;

        Vector2 center = rect.center;

        float gap = size * 0.03f;
        float cornerRadius = size * 0.015f;

        float outerRadius = size * 0.47f - cornerRadius;
        float innerRadius = size * 0.27f + cornerRadius;

        float sideInset = gap * 0.5f + cornerRadius;
        float outerAngle = 45f - Mathf.Asin(sideInset / outerRadius) * Mathf.Rad2Deg;
        float innerAngle = 45f - Mathf.Asin(sideInset / innerRadius) * Mathf.Rad2Deg;

        Vector2 outerBottom = GetCirclePoint(center, outerRadius, outerAngle);
        Vector2 innerBottom = GetCirclePoint(center, innerRadius, innerAngle);
        Vector2 innerTop = GetCirclePoint(center, innerRadius, -innerAngle);
        Vector2 outerTop = GetCirclePoint(center, outerRadius, -outerAngle);

        Painter2D painter = context.painter2D;
        painter.fillColor = color;

        painter.BeginPath();

        DrawArc(painter, center, outerRadius + cornerRadius, -outerAngle, outerAngle);
        DrawArc(painter, outerBottom, cornerRadius, outerAngle, 135f);

        painter.LineTo(GetCirclePoint(innerBottom, cornerRadius, 135f));
        DrawArc(painter, innerBottom, cornerRadius, 135f, 180f + innerAngle);

        DrawArc(painter, center, innerRadius - cornerRadius, innerAngle, -innerAngle, ArcDirection.CounterClockwise);
        DrawArc(painter, innerTop, cornerRadius, 180f - innerAngle, 225f);

        painter.LineTo(GetCirclePoint(outerTop, cornerRadius, 225f));
        DrawArc(painter, outerTop, cornerRadius, 225f, 360f - outerAngle);

        painter.ClosePath();
        painter.Fill();
    }

    private static void DrawArc(Painter2D painter, Vector2 center, float radius, float startAngle, float endAngle, ArcDirection direction = ArcDirection.Clockwise)
    {
        painter.Arc(center, radius, Angle.Degrees(startAngle), Angle.Degrees(endAngle), direction);
    }

    private static Vector2 GetCirclePoint(Vector2 center, float radius, float angle)
    {
        float radians = angle * Mathf.Deg2Rad;
        return center + new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * radius;
    }
}