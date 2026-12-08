using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

[DisallowMultipleComponent]
[RequireComponent(typeof(UIDocument))]
public class SimonQTEController : MonoBehaviour
{
    private sealed class PlayerSide
    {
        public BaseBehaviour Base;
        public Player Player;
        public Player Opponent;
        public BasePresentation Presentation;
        public SimonQTESession Session;
        public InputAction[] Actions;

        public float RemainingDelay;

        public SimonDirection PendingDirection;
        public int PendingInputCount;

        public Action<InputAction.CallbackContext> InputCallback;
        public Action<SimonDirection> PointerPressedCallback;
        public Action PauseAction;
        public Action<GenreNode> GenreChangedAction;
        public Action<int> SuccessAction;
        public Action FinishedAction;
    }

    private SimonQTEConfig Config => GameManager.Instance.Config.SimonQTE;

    private static readonly SimonDirection[] Directions = { SimonDirection.Up, SimonDirection.Right, SimonDirection.Down, SimonDirection.Left };

    private GameInputActions inputActions;

    private PlayerSide left;
    private PlayerSide right;

    private bool HasDestroyedBase => left.Base == null || right.Base == null || left.Base.IsDestroyed || right.Base.IsDestroyed;

    private void Awake()
    {
        inputActions = new GameInputActions();
    }

    private void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        GameManager game = GameManager.Instance;
        var gameplay = inputActions.Gameplay;

        InputAction[] leftActions = { gameplay.SimonLeftUp, gameplay.SimonLeftRight, gameplay.SimonLeftDown, gameplay.SimonLeftLeft };
        InputAction[] rightActions = { gameplay.SimonRightUp, gameplay.SimonRightRight, gameplay.SimonRightDown, gameplay.SimonRightLeft };

        left = CreateSide(root, "Left", game.LeftBase, game.RightBase.Player, leftActions);
        right = CreateSide(root, "Right", game.RightBase, game.LeftBase.Player, rightActions);

        BindInputs(left);
        BindInputs(right);

        gameplay.Enable();
    }

    private void LateUpdate()
    {
        if (left == null || right == null)
            return;

        if (HasDestroyedBase)
        {
            enabled = false;
            return;
        }

        float deltaTime = Time.deltaTime;

        UpdateSide(left, deltaTime);

        if (isActiveAndEnabled)
            UpdateSide(right, deltaTime);
    }

    private void OnDisable()
    {
        ReleaseSide(left);
        ReleaseSide(right);

        inputActions?.Gameplay.Disable();

        left = null;
        right = null;
    }

    private void OnDestroy()
    {
        inputActions?.Dispose();
    }

    private PlayerSide CreateSide(VisualElement root, string sideName, BaseBehaviour playerBase, Player opponent, InputAction[] actions)
    {
        PlayerSide side = new()
        {
            Base = playerBase,
            Player = playerBase.Player,
            Opponent = opponent,
            Presentation = playerBase.GetComponent<BasePresentation>(),
            Session = new SimonQTESession(new SimonQTEView(root, sideName), Config.InputTimeout),
            Actions = actions,
            RemainingDelay = Random.Range(Config.MinInterval, Config.MaxInterval)
        };

        side.PauseAction = () =>
        {
            side.PendingInputCount = 0;
            side.Session.SetPaused(true);
        };

        side.GenreChangedAction = _ => side.Session.SetPaused(side.Player.IsGenreChoiceActive);
        side.SuccessAction = sequenceLength => HandleSuccess(side, sequenceLength);
        side.FinishedAction = () => side.RemainingDelay = CalculateNextDelay(side.Player, side.Opponent);

        side.Player.OnGenreChoiceAvailable += side.PauseAction;
        side.Player.OnGenreChanged += side.GenreChangedAction;
        side.Session.OnSucceeded += side.SuccessAction;
        side.Session.OnFinished += side.FinishedAction;

        side.Session.SetPaused(side.Player.IsGenreChoiceActive);

        side.PointerPressedCallback = direction => CaptureInput(side, direction);
        side.Session.OnDirectionPressed += side.PointerPressedCallback;

        return side;
    }

    private void BindInputs(PlayerSide side)
    {
        side.InputCallback = context =>
        {
            int index = Array.IndexOf(side.Actions, context.action);
            CaptureInput(side, Directions[index]);
        };

        foreach (InputAction action in side.Actions)
            action.performed += side.InputCallback;
    }

    private void CaptureInput(PlayerSide side, SimonDirection direction)
    {
        if (!isActiveAndEnabled || side.Player.IsGenreChoiceActive || !side.Session.IsAwaitingInput)
            return;

        side.Session.RegisterInputPress(direction);

        if (side.PendingInputCount == 0)
        {
            side.PendingDirection = direction;
            side.PendingInputCount = 1;
        }
        else if (side.PendingDirection != direction)
        {
            side.PendingInputCount = 2;
        }
    }

    private void UpdateSide(PlayerSide side, float deltaTime)
    {
        int inputCount = side.PendingInputCount;
        SimonDirection direction = side.PendingDirection;

        side.PendingInputCount = 0;

        if (side.Player.IsGenreChoiceActive || deltaTime <= 0f)
            return;

        if (!side.Session.IsActive)
        {
            side.RemainingDelay -= deltaTime * (side.Base.NoUnitsLeft ? Config.NoUnitsTimeMultiplier : 1f);

            if (side.RemainingDelay <= 0f)
                side.Session.Begin(Config.BaseSequenceLength + side.Player.Popularity.CurrentTier);

            return;
        }

        bool wasAwaitingInput = side.Session.IsAwaitingInput;

        side.Session.Tick(deltaTime);

        if (wasAwaitingInput && side.Session.IsAwaitingInput)
        {
            if (inputCount > 1)
                side.Session.RejectInput();
            else if (inputCount == 1)
                side.Session.SubmitInput(direction);
        }

        if (!side.Session.IsAwaitingInput)
            return;

        for (int i = 0; i < side.Actions.Length; i++)
            side.Session.UpdateInputLight(Directions[i], side.Actions[i].IsPressed());
    }

    private void HandleSuccess(PlayerSide side, int sequenceLength)
    {
        if (!isActiveAndEnabled || HasDestroyedBase)
        {
            enabled = false;
            return;
        }

        int money = sequenceLength * Config.MoneyPerStep;
        side.Player.BoxOffice.Add(money);

        int popularity = side.Player.Popularity.Add(sequenceLength * Config.PopularityPerStep);

        RewardResult reward = new(popularity, money);
        side.Presentation.ShowReward(reward, Vector3.zero, side.Presentation.NeonMaterial);
    }

    private float CalculateNextDelay(Player player, Player opponent)
    {
        float moneyScale = Mathf.Max(1f, Mathf.Max(player.BoxOffice.Money, opponent.BoxOffice.Money));
        float moneyDisadvantage = Mathf.Clamp01(((float)opponent.BoxOffice.Money - player.BoxOffice.Money) / moneyScale);

        float popularityScale = Mathf.Max(1f, GameManager.Instance.Config.Popularity.MaxPoints);
        float popularityDisadvantage = Mathf.Clamp01(((float)opponent.Popularity.CurrentPoints - player.Popularity.CurrentPoints) / popularityScale);

        float disadvantage = (moneyDisadvantage + popularityDisadvantage) * 0.5f;
        float nextDelay = Random.Range(Config.MinInterval, Config.MaxInterval) * (1f - Config.MaxIntervalReduction * disadvantage);
        Debug.Log($"Next delay is {nextDelay}. The disatvantage was {disadvantage}.");
        return nextDelay;
    }

    private static void ReleaseSide(PlayerSide side)
    {
        if (side == null)
            return;

        foreach (InputAction action in side.Actions)
            action.performed -= side.InputCallback;

        side.Player.OnGenreChoiceAvailable -= side.PauseAction;
        side.Player.OnGenreChanged -= side.GenreChangedAction;
        side.Session.OnSucceeded -= side.SuccessAction;
        side.Session.OnFinished -= side.FinishedAction;
        side.Session.OnDirectionPressed -= side.PointerPressedCallback;

        side.Session.Cancel();
    }
}