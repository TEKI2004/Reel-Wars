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
            RefreshVisuals();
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
        pickingMode = PickingMode.Ignore;

        wideGlow = CreateLayer("simon-segment-wide-glow", 0f);
        glow = CreateLayer("simon-segment-glow", 0.5f);
        face = CreateLayer("simon-segment-face", 0.7f);

        Add(wideGlow);
        Add(glow);
        Add(face);

        RefreshVisuals();
    }

    public void SetLit(bool active)
    {
        if (isLit == active)
            return;

        isLit = active;
        RefreshVisuals();
    }

    private VisualElement CreateLayer(string className, float whiteness)
    {
        VisualElement layer = new() { pickingMode = PickingMode.Ignore };

        layer.AddToClassList(className);
        layer.generateVisualContent += context => Draw(context, layer.contentRect, isLit ? Color.Lerp(activeColor, Color.white, whiteness) : InactiveColor);

        return layer;
    }

    private void RefreshVisuals()
    {
        DisplayStyle display = isLit ? DisplayStyle.Flex : DisplayStyle.None;

        wideGlow.style.display = display;
        glow.style.display = display;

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
        float outerInset = Mathf.Asin(sideInset / outerRadius) * Mathf.Rad2Deg;
        float innerInset = Mathf.Asin(sideInset / innerRadius) * Mathf.Rad2Deg;

        Painter2D painter = context.painter2D;

        painter.fillColor = color;
        painter.strokeColor = color;
        painter.lineWidth = cornerRadius * 2f;
        painter.lineJoin = LineJoin.Round;

        painter.BeginPath();
        painter.Arc(center, outerRadius, Angle.Degrees(-45f + outerInset), Angle.Degrees(45f - outerInset), ArcDirection.Clockwise);
        painter.LineTo(GetCirclePoint(center, innerRadius, 45f - innerInset));
        painter.Arc(center, innerRadius, Angle.Degrees(45f - innerInset), Angle.Degrees(-45f + innerInset), ArcDirection.CounterClockwise);
        painter.ClosePath();

        painter.Fill();
        painter.Stroke();
    }

    private static Vector2 GetCirclePoint(Vector2 center, float radius, float angle)
    {
        float radians = angle * Mathf.Deg2Rad;
        return center + new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * radius;
    }
}