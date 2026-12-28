using UnityEngine;

/// <summary>
/// Runtime quality, frame-cap and FPS overlay settings for ChickenGun Plus.
/// Preferences are persisted locally and applied before the first scene loads.
/// </summary>
public sealed class ChickenGunPlusRuntime : MonoBehaviour
{
    private const string GraphicsKey = "CGP_GraphicsPreset";
    private const string FrameCapKey = "CGP_FrameCapIndex";
    private const string FpsCounterKey = "CGP_ShowFpsCounter";

    private static readonly int[] QualityLevels = { 0, 2, 4, 5 };
    private static readonly int[] FrameCaps = { 30, 45, 60, 90, 120 };

    private static ChickenGunPlusRuntime instance;
    private float fpsElapsed;
    private int fpsFrames;
    private float currentFps;
    private GUIStyle fpsStyle;

    public static readonly string[] GraphicsLabels =
    {
        "ECONOMY", "BALANCED", "HIGH", "ULTRA"
    };

    public static readonly string[] FrameCapLabels =
    {
        "30 FPS", "45 FPS", "60 FPS", "90 FPS", "120 FPS"
    };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (instance != null)
        {
            return;
        }

        GameObject root = new GameObject("ChickenGunPlusRuntime");
        DontDestroyOnLoad(root);
        root.AddComponent<ChickenGunPlusRuntime>();
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        ApplySavedSettings();
    }

    private void Update()
    {
        if (!IsFpsCounterEnabled())
        {
            return;
        }

        fpsFrames++;
        fpsElapsed += Time.unscaledDeltaTime;
        if (fpsElapsed >= 0.5f)
        {
            currentFps = fpsElapsed > 0f ? fpsFrames / fpsElapsed : 0f;
            fpsFrames = 0;
            fpsElapsed = 0f;
        }
    }

    private void OnGUI()
    {
        if (!IsFpsCounterEnabled())
        {
            return;
        }

        if (fpsStyle == null)
        {
            fpsStyle = new GUIStyle(GUI.skin.label);
            fpsStyle.fontSize = Mathf.Max(14, Screen.height / 55);
            fpsStyle.fontStyle = FontStyle.Bold;
            fpsStyle.normal.textColor = Color.white;
            fpsStyle.padding = new RectOffset(8, 8, 4, 4);
        }

        GUI.Box(new Rect(10f, 10f, 112f, 30f), GUIContent.none);
        GUI.Label(new Rect(16f, 12f, 104f, 26f), "FPS: " + Mathf.RoundToInt(currentFps), fpsStyle);
    }

    public static void ApplySavedSettings()
    {
        int defaultPreset = SystemInfo.systemMemorySize < 1800 ? 0 : 1;
        int preset = Mathf.Clamp(PlayerPrefs.GetInt(GraphicsKey, defaultPreset), 0, GraphicsLabels.Length - 1);
        int frameCapIndex = Mathf.Clamp(PlayerPrefs.GetInt(FrameCapKey, 2), 0, FrameCaps.Length - 1);

        ApplyGraphicsPreset(preset, false);
        ApplyFrameCap(frameCapIndex, false);
    }

    public static int GetGraphicsPreset()
    {
        int defaultPreset = SystemInfo.systemMemorySize < 1800 ? 0 : 1;
        return Mathf.Clamp(PlayerPrefs.GetInt(GraphicsKey, defaultPreset), 0, GraphicsLabels.Length - 1);
    }

    public static int GetFrameCapIndex()
    {
        return Mathf.Clamp(PlayerPrefs.GetInt(FrameCapKey, 2), 0, FrameCaps.Length - 1);
    }

    public static bool IsFpsCounterEnabled()
    {
        return PlayerPrefs.GetInt(FpsCounterKey, 0) == 1;
    }

    public static void SetGraphicsPreset(int preset)
    {
        ApplyGraphicsPreset(preset, true);
    }

    public static void SetFrameCapIndex(int index)
    {
        ApplyFrameCap(index, true);
    }

    public static void SetFpsCounterEnabled(bool enabled)
    {
        PlayerPrefs.SetInt(FpsCounterKey, enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    private static void ApplyGraphicsPreset(int preset, bool save)
    {
        preset = Mathf.Clamp(preset, 0, QualityLevels.Length - 1);
        int qualityLevel = Mathf.Clamp(QualityLevels[preset], 0, QualitySettings.names.Length - 1);

        QualitySettings.SetQualityLevel(qualityLevel, true);
        QualitySettings.vSyncCount = 0;

        if (save)
        {
            PlayerPrefs.SetInt(GraphicsKey, preset);
            PlayerPrefs.Save();
        }
    }

    private static void ApplyFrameCap(int index, bool save)
    {
        index = Mathf.Clamp(index, 0, FrameCaps.Length - 1);
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = FrameCaps[index];

        if (save)
        {
            PlayerPrefs.SetInt(FrameCapKey, index);
            PlayerPrefs.Save();
        }
    }
}
