using System;
using System.Threading.Tasks;
using UnityEngine;

[DefaultExecutionOrder(-2000)]
public class GameManager : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private StatsConfig defaultStatsConfig;
    [SerializeField] private UnitBehaviour unitTemplate;
    [SerializeField] private GameObject gameRuntimeRoot;
    [SerializeField] private LoadingScreen loadingScreen;
    [SerializeField] private bool showLoadingScreen;

    [Header("Names")]
    [SerializeField] private string leftPlayerName = "Player1";
    [SerializeField] private string rightPlayerName = "Player2";

    [Header("Base Behaviours")]
    [SerializeField] private BaseBehaviour leftBase;
    [SerializeField] private BaseBehaviour rightBase;

    [Header("Oscar Season Controllers")]
    [SerializeField] private OscarSeasonController leftOscarSeason;
    [SerializeField] private OscarSeasonController rightOscarSeason;

    private float matchStartTime = -1f;

    public bool IsGameOver { get; private set; }
    public bool IsPaused { get; private set; }
    public bool IsGameplayBlocked => IsGameOver || IsPaused;

    public event Action<bool> OnPauseChanged;
    public event Action OnMatchEnded;
    public event Action<(string WinnerId, float MatchDuration)> OnMatchResultAvailable;

    public BaseBehaviour LeftBase => leftBase;
    public BaseBehaviour RightBase => rightBase;

    private RuntimeConfig runtimeConfig;
    public StatsConfig Config => runtimeConfig?.Stats;

    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (defaultStatsConfig == null)
            defaultStatsConfig = Resources.Load<StatsConfig>("StatsConfig");

        if (defaultStatsConfig == null)
        {
            Debug.LogError("Default StatsConfig could not be found.");
            enabled = false;
            return;
        }

        if (leftPlayerName == rightPlayerName)
        {
            Debug.LogError("Player names must be unique.");
            enabled = false;
            return;
        }

        gameRuntimeRoot.SetActive(false);
    }

    private async void Start()
    {
        try
        {
            if (showLoadingScreen)
                await loadingScreen.ShowAsync();
            else
                loadingScreen.gameObject.SetActive(false);

            var timer = System.Diagnostics.Stopwatch.StartNew();
            runtimeConfig = await BuildRuntimeConfigAsync(); 
            Debug.Log($"[Startup] Config loaded: {timer.ElapsedMilliseconds} ms");

            leftBase.Initialize(leftPlayerName, FacingDirection.Right);
            rightBase.Initialize(rightPlayerName, FacingDirection.Left);

            gameRuntimeRoot.SetActive(true);

            leftBase.Player.Popularity.CheckTierProgression();
            rightBase.Player.Popularity.CheckTierProgression();

            if (showLoadingScreen)
                await loadingScreen.HideAsync();
            Debug.Log($"[Startup] Game ready: {timer.ElapsedMilliseconds} ms");

            matchStartTime = Time.time;
        }
        catch (Exception exception)
        {
            Debug.LogError("Game initialization failed.");
            Debug.LogException(exception);
            enabled = false;
        }
    }

    private async Task<RuntimeConfig> BuildRuntimeConfigAsync()
    {
        var (loadResult, configData, error) = await ConfigLoader.LoadAsync();

        if (loadResult == ConfigLoadResult.Missing)
        {
            Debug.Log($"No external game config found. Using defaults.\nExpected path: \"{ConfigLoader.ConfigPath}\"");
            return await ConfigBuilder.BuildAsync(defaultStatsConfig, null, unitTemplate);
        }

        if (loadResult == ConfigLoadResult.Failed)
        {
            Debug.LogError($"{error}\nFalling back to default configuration.");
            return await ConfigBuilder.BuildAsync(defaultStatsConfig, null, unitTemplate);
        }

        if (!ConfigValidator.Validate(configData, defaultStatsConfig, out var errors))
        {
            Debug.LogError($"Game config validation failed:\n- {string.Join("\n- ", errors)}\nFalling back to default configuration.");
            return await ConfigBuilder.BuildAsync(defaultStatsConfig, null, unitTemplate);
        }

        try
        {
            RuntimeConfig config = await ConfigBuilder.BuildAsync(defaultStatsConfig, configData, unitTemplate);

            Debug.Log($"External game config loaded successfully.\n{ConfigLoader.ConfigPath}");
            return config;
        }
        catch (Exception exception)
        {
            Debug.LogError("Failed to load external PNG/GLB assets. Falling back to default configuration.");
            Debug.LogException(exception);

            ExternalAssetLoader.ReleaseAll();

            return await ConfigBuilder.BuildAsync(defaultStatsConfig, null, unitTemplate);
        }
    }

    public BaseBehaviour GetRewardedBase(string victimOwnerId)
    {
        if (victimOwnerId == leftBase.OwnerId) return rightBase;
        if (victimOwnerId == rightBase.OwnerId) return leftBase;

        Debug.LogError($"Invalid victim owner ID: {victimOwnerId}");
        return null;
    }

    public OscarSeasonController GetOscarSeason(string ownerId)
    {
        if (ownerId == leftBase.OwnerId) return leftOscarSeason;
        if (ownerId == rightBase.OwnerId) return rightOscarSeason;

        Debug.LogError($"Oscar Season controller not found for owner ID: {ownerId}");
        return null;
    }
    public void SetPaused(bool paused)
    {
        if (matchStartTime < 0f || IsGameOver || IsPaused == paused)
            return;

        IsPaused = paused;
        Time.timeScale = paused ? 0f : 1f;

        OnPauseChanged?.Invoke(IsPaused);
    }

    public void TogglePause() => SetPaused(!IsPaused);

    public void EndMatch(BaseBehaviour defeatedBase)
    {
        if (IsGameOver)
            return;

        IsGameOver = true;

        string winnerId = defeatedBase == leftBase ? rightBase.OwnerId : leftBase.OwnerId;
        float matchDuration = Time.time - matchStartTime;

        OnMatchEnded?.Invoke();
        OnMatchResultAvailable?.Invoke((winnerId, matchDuration));
    }

    private void OnDestroy()
    {
        if (Instance != this)
            return;

        Time.timeScale = 1f;

        ExternalAssetLoader.ReleaseAll();
        Instance = null;
    }
}