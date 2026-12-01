using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

public enum SimonDirection
{
    Up,
    Right,
    Down,
    Left
}

public enum SimonIconState
{
    Idle,
    Warning,
    Retry,
    Error
}

public sealed class SimonQTEView
{
    private readonly VisualElement board;
    private readonly Dictionary<SimonDirection, SimonSegment> segments;
    private readonly SimonTimerRing timerRing;

    public SimonQTEView(VisualElement root, string side)
    {
        string boardName = $"{side}SimonBoard";
        board = root.Q<VisualElement>(boardName) ?? throw new InvalidOperationException($"Simon board '{boardName}' was not found.");

        segments = new()
        {
            [SimonDirection.Up] = GetSegment($"{side}SimonUp"),
            [SimonDirection.Right] = GetSegment($"{side}SimonRight"),
            [SimonDirection.Down] = GetSegment($"{side}SimonDown"),
            [SimonDirection.Left] = GetSegment($"{side}SimonLeft")
        };

        timerRing = board.Q<SimonTimerRing>($"{side}SimonTimerRing") ?? throw new InvalidOperationException($"Missing UI element: {side}SimonTimerRing.");
        timerRing.Progress = 0f;

        Hide();
    }

    public void Show()
    {
        ResetVisuals();
        board.style.display = DisplayStyle.Flex;
    }

    public void Hide()
    {
        board.style.display = DisplayStyle.None;
        ResetVisuals();
    }

    public void SetDirectionLit(SimonDirection direction, bool active)
    {
        segments[direction].SetLit(active);
    }

    public void SetIconState(SimonIconState state)
    {
        board.EnableInClassList("simon-warning", state == SimonIconState.Warning);
        board.EnableInClassList("simon-retry", state == SimonIconState.Retry);
        board.EnableInClassList("simon-error", state == SimonIconState.Error);
    }

    public void SetTimerProgress(float progress) => timerRing.Progress = progress;

    public void ResetVisuals()
    {
        foreach (SimonSegment segment in segments.Values)
            segment.SetLit(false);

        SetIconState(SimonIconState.Idle);
    }

    private SimonSegment GetSegment(string name)
    {
        return board.Q<SimonSegment>(name) ?? throw new InvalidOperationException($"Simon segment '{name}' was not found.");
    }
}