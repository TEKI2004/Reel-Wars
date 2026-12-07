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
    private readonly bool[] activeHolds = new bool[4];
    private readonly SimonTimerRing timerRing;

    private IVisualElementScheduledItem scaleAnimation;
    private bool pointerEventsBound;
    private SimonSegment pressedSegment;
    private int pressedPointerId = -1;

    public event Action<SimonDirection> OnPressed;

    public bool IsMousePressed(SimonDirection direction) =>
        pressedSegment != null && pressedSegment.userData is SimonDirection heldDirection && heldDirection == direction;

    public void RegisterInputPress(SimonDirection direction)
    {
        activeHolds[(int)direction] = true;
    }

    public void UpdateInputLight(SimonDirection direction, bool keyboardHeld)
    {
        bool isHeld = keyboardHeld || IsMousePressed(direction);
        SetDirectionLit(direction, activeHolds[(int)direction] && isHeld);
    }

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
        BindPointerEvents();
        ResetVisuals();
        board.style.display = DisplayStyle.Flex;

        AnimateScale(0f, BounceScale, IntroGrowDuration, () => AnimateScale(BounceScale, 1f, IntroSettleDuration, onCompleted));
    }

    public void Hide(Action onCompleted)
    {
        UnbindPointerEvents();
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
        Array.Clear(activeHolds, 0, activeHolds.Length);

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

    private void BindPointerEvents()
    {
        if (pointerEventsBound)
            return;

        foreach (var (direction, segment) in segments)
        {
            segment.userData = direction;
            segment.RegisterCallback<PointerDownEvent>(HandlePointerDown);
            segment.RegisterCallback<PointerUpEvent>(HandlePointerUp);
            segment.RegisterCallback<PointerCancelEvent>(HandlePointerCancel);
            segment.RegisterCallback<PointerCaptureOutEvent>(HandlePointerCaptureOut);
        }

        pointerEventsBound = true;
    }

    private void UnbindPointerEvents()
    {
        ReleaseMousePress();

        if (!pointerEventsBound)
            return;

        foreach (SimonSegment segment in segments.Values)
        {
            segment.UnregisterCallback<PointerDownEvent>(HandlePointerDown);
            segment.UnregisterCallback<PointerUpEvent>(HandlePointerUp);
            segment.UnregisterCallback<PointerCancelEvent>(HandlePointerCancel);
            segment.UnregisterCallback<PointerCaptureOutEvent>(HandlePointerCaptureOut);
        }

        pointerEventsBound = false;
    }

    private void HandlePointerDown(PointerDownEvent evt)
    {
        if (evt.button != 0 || pressedSegment != null || evt.currentTarget is not SimonSegment segment)
            return;

        pressedSegment = segment;
        pressedPointerId = evt.pointerId;

        segment.CapturePointer(evt.pointerId);

        OnPressed?.Invoke((SimonDirection)segment.userData);
        evt.StopPropagation();
    }

    private void HandlePointerUp(PointerUpEvent evt)
    {
        if (evt.pointerId != pressedPointerId || evt.button != 0)
            return;

        ReleaseMousePress();
        evt.StopPropagation();
    }

    private void HandlePointerCancel(PointerCancelEvent evt)
    {
        if (evt.pointerId == pressedPointerId)
            ReleaseMousePress();
    }

    private void HandlePointerCaptureOut(PointerCaptureOutEvent evt)
    {
        if (evt.pointerId != pressedPointerId || evt.currentTarget != pressedSegment)
            return;

        pressedSegment = null;
        pressedPointerId = -1;
    }

    private void ReleaseMousePress()
    {
        SimonSegment segment = pressedSegment;
        int pointerId = pressedPointerId;

        pressedSegment = null;
        pressedPointerId = -1;

        if (segment != null && segment.HasPointerCapture(pointerId))
            segment.ReleasePointer(pointerId);
    }
}