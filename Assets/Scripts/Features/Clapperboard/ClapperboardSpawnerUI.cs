using GLTFast.Schema;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class ClapperboardSpawnerUI : MonoBehaviour
{
    private GameInputActions inputActions;
    private readonly Dictionary<InputAction, Action<InputAction.CallbackContext>> callbacks = new();
    private readonly Dictionary<Button, Action> buttonFlashCallbacks = new();

    private Button leftButton1;
    private Button leftButton2;
    private Button leftButton3;

    private Button rightButton1;
    private Button rightButton2;
    private Button rightButton3;

    private UnitType leftMeleeType;
    private UnitType leftRangedType;
    private UnitType leftHeavyType;

    private UnitType rightMeleeType;
    private UnitType rightRangedType;
    private UnitType rightHeavyType;

    private Player leftPlayer;
    private Player rightPlayer;

    private void Awake()
    {
        inputActions = new GameInputActions();
    }

    // ==== SETUP ====
    private void OnEnable()
    {
        GetUIComponents();

        inputActions.Gameplay.Enable();

        BindSpawn(leftButton1, inputActions.Gameplay.SpawnLeftMelee, SpawnLeftMelee);
        BindSpawn(leftButton2, inputActions.Gameplay.SpawnLeftRanged, SpawnLeftRanged);
        BindSpawn(leftButton3, inputActions.Gameplay.SpawnLeftHeavy, SpawnLeftHeavy);

        BindSpawn(rightButton1, inputActions.Gameplay.SpawnRightMelee, SpawnRightMelee);
        BindSpawn(rightButton2, inputActions.Gameplay.SpawnRightRanged, SpawnRightRanged);
        BindSpawn(rightButton3, inputActions.Gameplay.SpawnRightHeavy, SpawnRightHeavy);

        leftPlayer = GameManager.Instance.LeftBase.Player;
        rightPlayer = GameManager.Instance.RightBase.Player;

        leftPlayer.OnGenreChanged += UpdateLeftUnitTypes;
        rightPlayer.OnGenreChanged += UpdateRightUnitTypes;

        UpdateLeftUnitTypes(leftPlayer.CurrentGenre);
        UpdateRightUnitTypes(rightPlayer.CurrentGenre);

        GameManager.Instance.OnMatchEnded += StopInput;
        GameManager.Instance.OnPauseChanged += HandlePauseChanged;
    }

    private void OnDisable()
    {
        UnbindSpawn(leftButton1, inputActions.Gameplay.SpawnLeftMelee, SpawnLeftMelee);
        UnbindSpawn(leftButton2, inputActions.Gameplay.SpawnLeftRanged, SpawnLeftRanged);
        UnbindSpawn(leftButton3, inputActions.Gameplay.SpawnLeftHeavy, SpawnLeftHeavy);

        UnbindSpawn(rightButton1, inputActions.Gameplay.SpawnRightMelee, SpawnRightMelee);
        UnbindSpawn(rightButton2, inputActions.Gameplay.SpawnRightRanged, SpawnRightRanged);
        UnbindSpawn(rightButton3, inputActions.Gameplay.SpawnRightHeavy, SpawnRightHeavy);

        leftPlayer.OnGenreChanged -= UpdateLeftUnitTypes;
        rightPlayer.OnGenreChanged -= UpdateRightUnitTypes;

        inputActions?.Gameplay.Disable();

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnMatchEnded -= StopInput;
            GameManager.Instance.OnPauseChanged -= HandlePauseChanged;
        }
    }

    private void StopInput() => enabled = false;

    private void HandlePauseChanged(bool paused)
    {
        if (paused)
            inputActions.Gameplay.Disable();
        else
            inputActions.Gameplay.Enable();

        leftButton1.SetEnabled(!paused);
        leftButton2.SetEnabled(!paused);
        leftButton3.SetEnabled(!paused);

        rightButton1.SetEnabled(!paused);
        rightButton2.SetEnabled(!paused);
        rightButton3.SetEnabled(!paused);
    }

    private void GetUIComponents()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;

        leftButton1 = root.Q<Button>("LeftButton1");
        leftButton2 = root.Q<Button>("LeftButton2");
        leftButton3 = root.Q<Button>("LeftButton3");

        rightButton1 = root.Q<Button>("RightButton1");
        rightButton2 = root.Q<Button>("RightButton2");
        rightButton3 = root.Q<Button>("RightButton3");
    }

    private IEnumerator FlashRoutine(Button button)
    {
        button.AddToClassList("spawn-flash");

        yield return new WaitForSeconds(0.09f);

        button.RemoveFromClassList("spawn-flash");
    }

    private void BindSpawn(Button button, InputAction action, Action spawnAction)
    {
        button.clicked += spawnAction;

        Action flashCallback = () => StartCoroutine(FlashRoutine(button));

        buttonFlashCallbacks[button] = flashCallback;
        button.clicked += flashCallback;

        Action<InputAction.CallbackContext> inputCallback = _ =>
        {
            spawnAction();
            flashCallback();
        };

        callbacks[action] = inputCallback;
        action.performed += inputCallback;
    }

    private void UnbindSpawn(Button button, InputAction action, Action spawnAction)
    {
        button.clicked -= spawnAction;

        if (buttonFlashCallbacks.TryGetValue(button, out var flashCallback))
        {
            button.clicked -= flashCallback;
            buttonFlashCallbacks.Remove(button);
        }

        if (callbacks.TryGetValue(action, out var callback))
        {
            action.performed -= callback;
            callbacks.Remove(action);
        }
    }

    private void UpdateLeftUnitTypes(GenreNode genre)
    {
        leftMeleeType = genre.MeleeUnit;
        leftRangedType = genre.RangedUnit;
        leftHeavyType = genre.HeavyUnit;
    }

    private void UpdateRightUnitTypes(GenreNode genre)
    {
        rightMeleeType = genre.MeleeUnit;
        rightRangedType = genre.RangedUnit;
        rightHeavyType = genre.HeavyUnit;
    }

    // ==== CALLBACKS ====
    private void SpawnLeftMelee() => SpawnLeft(leftMeleeType);
    private void SpawnLeftRanged() => SpawnLeft(leftRangedType);
    private void SpawnLeftHeavy() => SpawnLeft(leftHeavyType);

    private void SpawnRightMelee() => SpawnRight(rightMeleeType);
    private void SpawnRightRanged() => SpawnRight(rightRangedType);
    private void SpawnRightHeavy() => SpawnRight(rightHeavyType);

    private void SpawnLeft(UnitType unitType) => GameManager.Instance.LeftBase.SpawnUnit(unitType);
    private void SpawnRight(UnitType unitType) => GameManager.Instance.RightBase.SpawnUnit(unitType);

    private void OnDestroy()
    {
        inputActions?.Dispose();
    }
}
