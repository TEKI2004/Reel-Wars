using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(UIDocument))]
public class EndScreen : MonoBehaviour
{
    private VisualElement overlay;

    private Label leftPlayerName;
    private Label rightPlayerName;

    private Label leftWinner;
    private Label rightWinner;

    private Label runningTime;
    private Button rematchButton;

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        root.pickingMode = PickingMode.Ignore;

        overlay = root.Q<VisualElement>("EndScreenOverlay");

        leftPlayerName = root.Q<Label>("LeftPlayerName");
        rightPlayerName = root.Q<Label>("RightPlayerName");

        leftWinner = root.Q<Label>("LeftWinner");
        rightWinner = root.Q<Label>("RightWinner");

        runningTime = root.Q<Label>("RunningTime");
        rematchButton = root.Q<Button>("RematchButton");

        GameManager.Instance.OnMatchResultAvailable += Show;
        rematchButton.clicked += Rematch;
    }

    private void OnDisable()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnMatchResultAvailable -= Show;

        rematchButton.clicked -= Rematch;

        StopAllCoroutines();
    }

    private void Show((string WinnerId, float MatchDuration) result)
    {
        var game = GameManager.Instance;

        leftPlayerName.text = game.LeftBase.OwnerId.ToUpperInvariant();
        rightPlayerName.text = game.RightBase.OwnerId.ToUpperInvariant();

        int seconds = Mathf.FloorToInt(result.MatchDuration);
        runningTime.text = $"{seconds / 60:00}:{seconds % 60:00}";

        Label winner = result.WinnerId == game.LeftBase.OwnerId
            ? leftWinner
            : rightWinner;

        StartCoroutine(ShowRoutine(winner));
    }

    private IEnumerator ShowRoutine(Label winner)
    {
        overlay.AddToClassList("shown");

        yield return null;

        overlay.AddToClassList("visible");

        yield return new WaitForSecondsRealtime(1f);

        winner.AddToClassList("visible");
    }

    private void Rematch()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}