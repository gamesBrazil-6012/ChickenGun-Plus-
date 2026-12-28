using UnityEngine;
using UnityEngine.UI;

public class SettingsScreen : BaseScreen
{
    public Toggle vibroToggle;

    public InputField nameInput;

    public GameObject[] controlTypeButtons;

    public Sprite ActiveControlButtonSprite;

    public Sprite[] controlButtonsImages;

    private bool graphicsControlsCreated;
    private Text graphicsValueText;
    private Text frameCapValueText;
    private Text fpsCounterValueText;

    private void Start()
    {
        BuildGraphicsControls();
    }

    public void SetCarControlType(int i)
    {
    }

    public void handleVibroChange()
    {
        StorageController.instance.IsVibroAllowed = (vibroToggle.isOn ? 1 : 0);
    }

    public void handlePlayerNameInput()
    {
        if (!string.IsNullOrEmpty(nameInput.text))
        {
            MonoBehaviour.print("handlePlayerNameInput = " + nameInput.text);
            StorageController.instance.PlayerName = nameInput.text;
        }
    }

    public override void MoveToPreviousScreen()
    {
        base.MoveToPreviousScreen();
        StorageController.instance.PlayerName = nameInput.text;
    }

    private void BuildGraphicsControls()
    {
        if (graphicsControlsCreated)
        {
            return;
        }

        Transform content = transform.childCount > 0 ? transform.GetChild(0) : transform;
        Font font = Resources.GetBuiltinResource<Font>("Arial.ttf");

        Text sectionTitle = CreateText("GraphicsPlusTitle", content, font, 19, FontStyle.Bold,
            TextAnchor.MiddleCenter, new Vector2(0f, 77f), new Vector2(470f, 30f));
        sectionTitle.text = "GRAPHICS & PERFORMANCE";
        sectionTitle.color = Color.white;

        CreateSettingRow(content, font, "GRAPHICS QUALITY", 34f, out graphicsValueText, OnGraphicsButtonClick);
        CreateSettingRow(content, font, "FRAME RATE LIMIT", -14f, out frameCapValueText, OnFrameCapButtonClick);
        CreateSettingRow(content, font, "FPS COUNTER", -62f, out fpsCounterValueText, OnFpsCounterButtonClick);

        RefreshGraphicsLabels();
        graphicsControlsCreated = true;
    }

    private void CreateSettingRow(Transform parent, Font font, string label, float y,
        out Text valueText, UnityEngine.Events.UnityAction onClick)
    {
        GameObject row = new GameObject("PlusSetting_" + label.Replace(" ", ""), typeof(RectTransform), typeof(Image));
        row.transform.SetParent(parent, false);
        RectTransform rowRect = row.GetComponent<RectTransform>();
        rowRect.anchorMin = new Vector2(0.5f, 0.5f);
        rowRect.anchorMax = new Vector2(0.5f, 0.5f);
        rowRect.pivot = new Vector2(0.5f, 0.5f);
        rowRect.anchoredPosition = new Vector2(0f, y);
        rowRect.sizeDelta = new Vector2(450f, 38f);
        row.GetComponent<Image>().color = new Color(0.035f, 0.055f, 0.075f, 0.88f);

        Text labelText = CreateText(label + "Label", row.transform, font, 15, FontStyle.Bold,
            TextAnchor.MiddleLeft, new Vector2(-91f, 0f), new Vector2(245f, 34f));
        labelText.text = label;
        labelText.color = new Color(0.88f, 0.93f, 0.98f, 1f);

        GameObject buttonObject = new GameObject("ValueButton", typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(row.transform, false);
        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(1f, 0.5f);
        buttonRect.anchorMax = new Vector2(1f, 0.5f);
        buttonRect.pivot = new Vector2(1f, 0.5f);
        buttonRect.anchoredPosition = new Vector2(-8f, 0f);
        buttonRect.sizeDelta = new Vector2(128f, 30f);

        Image buttonImage = buttonObject.GetComponent<Image>();
        buttonImage.color = new Color(0.055f, 0.36f, 0.55f, 1f);
        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = buttonImage;
        button.onClick.AddListener(onClick);

        valueText = CreateText("Value", buttonObject.transform, font, 14, FontStyle.Bold,
            TextAnchor.MiddleCenter, Vector2.zero, new Vector2(122f, 28f));
        valueText.color = Color.white;
        valueText.text = "...";
    }

    private Text CreateText(string objectName, Transform parent, Font font, int fontSize,
        FontStyle fontStyle, TextAnchor alignment, Vector2 position, Vector2 size)
    {
        GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Text text = textObject.GetComponent<Text>();
        text.font = font;
        text.fontSize = fontSize;
        text.fontStyle = fontStyle;
        text.alignment = alignment;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Truncate;
        text.color = Color.white;
        return text;
    }

    private void OnGraphicsButtonClick()
    {
        ChickenGunPlusRuntime.SetGraphicsPreset((ChickenGunPlusRuntime.GetGraphicsPreset() + 1) % ChickenGunPlusRuntime.GraphicsLabels.Length);
        RefreshGraphicsLabels();
    }

    private void OnFrameCapButtonClick()
    {
        ChickenGunPlusRuntime.SetFrameCapIndex((ChickenGunPlusRuntime.GetFrameCapIndex() + 1) % ChickenGunPlusRuntime.FrameCapLabels.Length);
        RefreshGraphicsLabels();
    }

    private void OnFpsCounterButtonClick()
    {
        ChickenGunPlusRuntime.SetFpsCounterEnabled(!ChickenGunPlusRuntime.IsFpsCounterEnabled());
        RefreshGraphicsLabels();
    }

    private void RefreshGraphicsLabels()
    {
        if (graphicsValueText != null)
        {
            graphicsValueText.text = ChickenGunPlusRuntime.GraphicsLabels[ChickenGunPlusRuntime.GetGraphicsPreset()];
        }
        if (frameCapValueText != null)
        {
            frameCapValueText.text = ChickenGunPlusRuntime.FrameCapLabels[ChickenGunPlusRuntime.GetFrameCapIndex()];
        }
        if (fpsCounterValueText != null)
        {
            fpsCounterValueText.text = ChickenGunPlusRuntime.IsFpsCounterEnabled() ? "ON" : "OFF";
        }
    }
}
