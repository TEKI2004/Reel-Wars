using System;
using UnityEngine;
using Random = UnityEngine.Random;

public sealed class SimonQTESession
{
    private enum SessionState
    {
        Idle,
        Showing,
        PlaybackDelay,
        PlaybackFlash,
        PlaybackGap,
        AwaitingInput,
        ShowingSuccess,
        ShowingFailure,
        Hiding
    }

    private const int MaxAttempts = 2;

    private const float PlaybackDelayDuration = 0.5f;
    private const float StepFlashDuration = 0.45f;
    private const float StepGapDuration = 0.15f;
    private const float ResultDisplayDuration = 0.8f;
    private const float WarningFlashDuration = 0.2f;

    private static readonly SimonDirection[] Directions = { SimonDirection.Up, SimonDirection.Right, SimonDirection.Down, SimonDirection.Left };

    private readonly SimonQTEView view;
    private readonly float inputTimeout;

    private SimonDirection[] sequence = Array.Empty<SimonDirection>();

    private SessionState state;
    private float stateTime;

    private int playbackIndex;
    private int inputIndex;
    private int failedAttempts;

    private bool isPaused;

    public bool IsActive => state != SessionState.Idle;
    public bool IsAwaitingInput => !isPaused && state == SessionState.AwaitingInput;

    public event Action<SimonDirection> OnDirectionPressed;

    public event Action<int> OnSucceeded;
    public event Action OnFinished;

    public SimonQTESession(SimonQTEView view, float inputTimeout = 3f)
    {
        if (inputTimeout <= 0f)
            throw new ArgumentOutOfRangeException(nameof(inputTimeout));

        this.view = view;
        this.inputTimeout = inputTimeout;
        view.OnPressed += HandlePointerPressed;
    }

    private void HandlePointerPressed(SimonDirection direction)
    {
        if (IsAwaitingInput)
            OnDirectionPressed?.Invoke(direction);
    }

    public void RegisterInputPress(SimonDirection direction)
    {
        if (IsAwaitingInput)
            view.RegisterInputPress(direction);
    }
    public void UpdateInputLight(SimonDirection direction, bool keyboardHeld)
    {
        if (IsAwaitingInput)
            view.UpdateInputLight(direction, keyboardHeld);
    }

    public void Begin(int sequenceLength)
    {
        if (IsActive || isPaused)
            return;

        if (sequenceLength <= 0)
            throw new ArgumentOutOfRangeException(nameof(sequenceLength));

        sequence = new SimonDirection[sequenceLength];

        for (int i = 0; i < sequence.Length; i++)
            sequence[i] = Directions[Random.Range(0, Directions.Length)];

        failedAttempts = 0;

        state = SessionState.Showing;
        stateTime = 0f;

        view.Show(StartPlayback);
    }

    public void Tick(float deltaTime)
    {
        if (!IsActive || isPaused || deltaTime <= 0f || state == SessionState.Showing || state == SessionState.Hiding)
            return;

        stateTime += deltaTime;

        switch (state)
        {
            case SessionState.PlaybackDelay:
                if (stateTime < PlaybackDelayDuration)
                    return;

                StartPlaybackFlash();
                break;

            case SessionState.PlaybackFlash:
                if (stateTime < StepFlashDuration)
                    return;

                view.SetDirectionLit(sequence[playbackIndex], false);

                state = SessionState.PlaybackGap;
                stateTime = 0f;
                break;

            case SessionState.PlaybackGap:
                UpdatePlaybackGap();
                break;

            case SessionState.AwaitingInput:
                UpdateInput();
                break;

            case SessionState.ShowingSuccess:
            case SessionState.ShowingFailure:
                if (stateTime < ResultDisplayDuration)
                    return;

                bool success = state == SessionState.ShowingSuccess;

                if (!success && failedAttempts < MaxAttempts)
                {
                    StartPlayback();
                }
                else
                {
                    state = SessionState.Hiding;
                    stateTime = 0f;

                    view.Hide(() => Complete(success));
                }

                break;
        }
    }

    public void SubmitInput(SimonDirection direction)
    {
        if (!IsAwaitingInput)
            return;

        if (direction != sequence[inputIndex])
        {
            FailAttempt(direction);
            return;
        }

        view.SetIconState(SimonIconState.Idle);
        inputIndex++;

        if (inputIndex >= sequence.Length)
        {
            StartResult(true);
            return;
        }

        stateTime = 0f;
        view.SetTimerProgress(1f);
    }

    public void RejectInput() => FailAttempt();

    public void SetPaused(bool paused)
    {
        if (isPaused == paused)
            return;

        isPaused = paused;

        if (paused)
        {
            if (state == SessionState.AwaitingInput)
            {
                view.ResetVisuals();
            }

            return;
        }

        switch (state)
        {
            case SessionState.PlaybackDelay:
            case SessionState.PlaybackFlash:
            case SessionState.PlaybackGap:
            case SessionState.AwaitingInput:
                StartPlayback();
                break;
        }
    }

    public void Cancel()
    {
        state = SessionState.Idle;
        stateTime = 0f;

        sequence = Array.Empty<SimonDirection>();

        view.HideImmediately();
    }

    private void StartPlayback()
    {
        state = SessionState.PlaybackDelay;
        stateTime = 0f;

        playbackIndex = 0;
        inputIndex = 0;

        view.SetTimerProgress(0f);
        view.ResetVisuals();
    }

    private void StartPlaybackFlash()
    {
        state = SessionState.PlaybackFlash;
        stateTime = 0f;

        view.SetDirectionLit(sequence[playbackIndex], true);
    }

    private void UpdatePlaybackGap()
    {
        bool isLastStep = playbackIndex == sequence.Length - 1;
        float gapDuration = StepGapDuration + (isLastStep ? PlaybackDelayDuration : 0f);

        if (isLastStep)
            view.SetTimerProgress((stateTime - StepGapDuration) / PlaybackDelayDuration);

        if (stateTime < gapDuration)
            return;

        if (isLastStep)
        {
            state = SessionState.AwaitingInput;
            stateTime = 0f;

            view.SetTimerProgress(1f);
            return;
        }

        playbackIndex++;
        StartPlaybackFlash();
    }

    private void UpdateInput()
    {
        view.SetTimerProgress(1f - stateTime / inputTimeout);

        if (stateTime >= inputTimeout)
        {
            FailAttempt();
            return;
        }

        float warningInterval = inputTimeout / 3f;
        float warningDuration = Mathf.Min(WarningFlashDuration, warningInterval * 0.5f);

        bool firstWarning = stateTime >= warningInterval && stateTime < warningInterval + warningDuration;
        bool secondWarning = stateTime >= warningInterval * 2f && stateTime < warningInterval * 2f + warningDuration;

        view.SetIconState(firstWarning || secondWarning ? SimonIconState.Warning : SimonIconState.Idle);
    }

    private void FailAttempt(SimonDirection? direction = null)
    {
        failedAttempts++;
        StartResult(false, direction);
    }

    private void StartResult(bool success, SimonDirection? failedDirection = null)
    {
        state = success ? SessionState.ShowingSuccess : SessionState.ShowingFailure;
        stateTime = 0f;

        view.ResetVisuals();
        ShowResult(failedDirection);
    }

    private void ShowResult(SimonDirection? failedDirection)
    {
        if (state == SessionState.ShowingFailure)
        {
            view.SetIconState(failedAttempts < MaxAttempts ? SimonIconState.Retry : SimonIconState.Error);

            if (failedDirection.HasValue)
                view.SetDirectionLit(failedDirection.Value, true);

            return;
        }

        foreach (SimonDirection direction in Directions)
            view.SetDirectionLit(direction, true);
    }

    private void Complete(bool success)
    {
        int sequenceLength = sequence.Length;

        Cancel();

        if (success)
            OnSucceeded?.Invoke(sequenceLength);

        OnFinished?.Invoke();
    }
}