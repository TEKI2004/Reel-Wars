using System;
using System.Collections.Generic;
using UnityEngine;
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
    private const float BounceScale = 1.1f;

    private const float IntroGrowDuration = 0.36f;
    private const float IntroSettleDuration = 0.1f;
    private const float OutroBounceDuration = 0.1f;
    private const float OutroShrinkDuration = 0.18f;

    private readonly VisualElement board;
    private readonly Dictionary<SimonDirection, SimonSegment> segments;
    private readonly SimonTimerRing timerRing;

    private IVisualElementScheduledItem scaleAnimation;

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

        HideImmediately();
    }

    public void Show(Action onCompleted)
    {
        ResetVisuals();
        board.style.display = DisplayStyle.Flex;

        AnimateScale(0f, BounceScale, IntroGrowDuration, () => AnimateScale(BounceScale, 1f, IntroSettleDuration, onCompleted));
    }

    public void Hide(Action onCompleted)
    {
        AnimateScale(1f, BounceScale, OutroBounceDuration, () =>
        {
            AnimateScale(BounceScale, 0f, OutroShrinkDuration, () =>
            {
                board.style.display = DisplayStyle.None;
                onCompleted?.Invoke();
            });
        });
    }

    public void HideImmediately()
    {
        scaleAnimation?.Pause();
        scaleAnimation = null;

        board.style.display = DisplayStyle.None;
        SetScale(1f);

        timerRing.Progress = 0f;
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

    private void AnimateScale(float from, float to, float duration, Action onCompleted)
    {
        float startTime = Time.unscaledTime;

        SetScale(from);

        scaleAnimation = board.schedule.Execute(() =>
        {
            float t = Mathf.Clamp01((Time.unscaledTime - startTime) / duration);
            float scale = Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t));

            SetScale(scale);

            if (t < 1f)
                return;

            scaleAnimation.Pause();
            scaleAnimation = null;

            onCompleted?.Invoke();
        }).Every(16);
    }

    private void SetScale(float scale)
    {
        board.style.scale = new Scale(new Vector2(scale, scale));
    }

    private SimonSegment GetSegment(string name)
    {
        return board.Q<SimonSegment>(name) ?? throw new InvalidOperationException($"Simon segment '{name}' was not found.");
    }
}