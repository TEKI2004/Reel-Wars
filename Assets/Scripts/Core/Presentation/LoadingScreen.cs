using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class LoadingScreen : MonoBehaviour
{
    [SerializeField] private const int MinimumDurationMs = 2000;
    [SerializeField] private const int FadeDurationMs = 700;

    private Task minimumDuration;
    private VisualElement overlay;
    private VisualElement logo;

    private void Awake()
    {
        minimumDuration = Task.Delay(MinimumDurationMs);
    }

    public async Task ShowAsync()
    {
        await Task.Yield();

        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        overlay = root.Q<VisualElement>("LoadingOverlay");
        logo = root.Q<VisualElement>("ReelWarsLogo");

        await Task.Yield();

        logo.AddToClassList("visible");
        await Task.Delay(700);
    }

    public async Task HideAsync()
    { 
        await minimumDuration;

        logo.RemoveFromClassList("visible");
        await Task.Delay(FadeDurationMs);

        overlay.AddToClassList("hidden");
        await Task.Delay(FadeDurationMs);

        gameObject.SetActive(false);
    }
}