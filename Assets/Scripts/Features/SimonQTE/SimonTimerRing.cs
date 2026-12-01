using UnityEngine;
using UnityEngine.UIElements;

[UxmlElement]
public partial class SimonTimerRing : VisualElement
{
    private const float LineWidth = 3f;

    private float progress;

    [UxmlAttribute]
    public float Progress
    {
        get => progress;
        set
        {
            value = Mathf.Clamp01(value);

            if (progress == value)
                return;

            progress = value;
            MarkDirtyRepaint();
        }
    }

    public SimonTimerRing()
    {
        pickingMode = PickingMode.Ignore;
        generateVisualContent += Draw;
    }

    private void Draw(MeshGenerationContext context)
    {
        Rect rect = contentRect;
        float radius = (Mathf.Min(rect.width, rect.height) - LineWidth) * 0.5f;

        if (progress <= 0f || radius <= 0f)
            return;

        Painter2D painter = context.painter2D;

        painter.strokeColor = Color.white;
        painter.lineWidth = LineWidth;
        painter.lineCap = LineCap.Round;

        painter.BeginPath();

        if (progress < 1f)
        {
            painter.Arc(rect.center, radius, new Angle(-90f), new Angle(-90f + 360f * progress), ArcDirection.Clockwise);
        }
        else
        {
            painter.Arc(rect.center, radius, new Angle(-90f), new Angle(90f), ArcDirection.Clockwise);
            painter.Arc(rect.center, radius, new Angle(90f), new Angle(270f), ArcDirection.Clockwise);
            painter.ClosePath();
        }

        painter.Stroke();
    }
}