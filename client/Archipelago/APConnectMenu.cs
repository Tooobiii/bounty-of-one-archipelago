using HarmonyLib;
using System.Collections;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class APConnectMenu
{
    private static GameObject canvasObject;
    private static GameObject panel;

    private static TMP_InputField serverInput;
    private static TMP_InputField playerInput;
    private static TMP_InputField passwordInput;

    private static TextMeshProUGUI statusText;

    private static APMenuBehaviour behaviour;

    private const string GameFontName =
        "IFC INSANE RODEO BOLD Bold SDF OUTLINED";
    private static TMP_FontAsset gameFont;

    private static TMP_Text originalScoreButtonText;

    private static readonly Vector2 buttonSize =
        new Vector2(455f, 115f);

    public static void RenameOriginalButton()
    {
        if (originalScoreButtonText == null)
        {
            const string scoreButtonPath =
                "MainMenu Canvas/StartMenu/ButtonSelections/Buttons/ScorePanel/Score";

            GameObject scoreButton = GameObject.Find(scoreButtonPath);

            if (scoreButton == null)
                return;

            originalScoreButtonText =
                scoreButton.GetComponentInChildren<TMP_Text>(true);

            if (originalScoreButtonText == null)
                return;
        }

        if (originalScoreButtonText.text != "Archipelago")
            originalScoreButtonText.text = "Archipelago";
    }

    public static void Open()
    {
        if (canvasObject == null)
            CreateMenu();

        canvasObject.SetActive(true);

        // TODO Close Main Menu
        // UnityAtoms.BaseAtoms.VoidEventInstancer CloseStartMenu
    }

    public static void Close()
    {
        if (canvasObject != null)
            canvasObject.SetActive(false);

        // TODO Enable Main Menu again
    }

    private static void CreateMenu()
    {
        if (Object.FindObjectOfType<EventSystem>() == null)
        {
            new GameObject(
                "AP EventSystem",
                typeof(EventSystem),
                typeof(StandaloneInputModule)
            );
        }

        gameFont = FindGameFont();

        if (gameFont == null)
        {
            Client.Log.LogWarning("[AP] Couldn't find game font");
        }

        canvasObject = new GameObject("APMenuCanvas");

        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;

        CanvasScaler scaler =
            canvasObject.AddComponent<CanvasScaler>();

        scaler.uiScaleMode =
            CanvasScaler.ScaleMode.ScaleWithScreenSize;

        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObject.AddComponent<GraphicRaycaster>();

        behaviour = canvasObject.AddComponent<APMenuBehaviour>();

        GameObject background = CreateObject(
            "Background",
            canvasObject.transform
        );

        RectTransform bgRect =
            background.GetComponent<RectTransform>();

        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        Image bgImage = background.AddComponent<Image>();
        bgImage.color = new Color(0f, 0f, 0f, 0.75f);
        bgImage.raycastTarget = false;

        panel = CreateObject(
            "Panel",
            canvasObject.transform
        );

        RectTransform panelRect =
            panel.GetComponent<RectTransform>();

        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(1300, 1000);

        // Recreate Background from "Options" Menu
        GameObject backgroundPanel = CreateObject(
            "Panel Background",
            panel.transform
         );

        RectTransform backgroundRect = backgroundPanel.GetComponent<RectTransform>();

        backgroundRect.anchorMin = Vector2.zero;
        backgroundRect.anchorMax = Vector2.one;
        backgroundRect.offsetMin = new Vector2(35, 35);
        backgroundRect.offsetMax = new Vector2(-35, -35);

        Image backgroundImage = backgroundPanel.AddComponent<Image>();

        Sprite backgroundSprite = FindSprite("BGElement_Tileable");

        if (backgroundSprite != null)
        {
            backgroundImage.sprite = backgroundSprite;
            backgroundImage.type = Image.Type.Tiled;
        }

        backgroundImage.raycastTarget = false;

        // Recreate Frame from "Options" Menu
        GameObject frame = CreateObject(
            "Panel Frame",
            panel.transform
        );

        RectTransform frameRect = frame.GetComponent<RectTransform>();

        frameRect.anchorMin = Vector2.zero;
        frameRect.anchorMax = Vector2.one;
        frameRect.offsetMin = Vector2.zero;
        frameRect.offsetMax = Vector2.zero;

        Image frameImage = frame.AddComponent<Image>();

        Sprite frameSprite = FindSprite("InGameMenu_Frame");

        if (frameSprite != null)
        {
            frameImage.sprite = frameSprite;
            frameImage.type = Image.Type.Sliced;
        }

        frameImage.raycastTarget = false;

        Color gold = new Color(0.85f, 0.62f, 0.27f);
        Color brown = new Color(0.85f, 0.78f, 0.62f, 1f);

        CreateText(
            "ARCHIPELAGO",
            panel.transform,
            new Vector2(0, -65),
            new Vector2(1100, 150),
            120,
            gold,
            TextAlignmentOptions.Center
        );

        serverInput = CreateInput(
            "Server Address",
            panel.transform,
            -220
        );

        playerInput = CreateInput(
            "Player Name",
            panel.transform,
            -360
        );

        passwordInput = CreateInput(
            "Password (optional)",
            panel.transform,
            -500,
            true
        );

        statusText = CreateText(
            "Not connected",
            panel.transform,
            new Vector2(0, -620),
            new Vector2(580, 55),
            40,
            Color.white,
            TextAlignmentOptions.Center
        );

        CreateButton(
            "CONNECT",
            panel.transform,
            new Vector2(0, -705),
            buttonSize,
            brown,
            () => behaviour.StartConnection()
        );

        CreateButton(
            "BACK",
            panel.transform,
            new Vector2(0, -810),
            buttonSize,
            brown,
            Close
        );

        canvasObject.SetActive(false);
    }

    private static GameObject CreateObject(
        string name,
        Transform parent)
    {
        GameObject obj = new GameObject(
            name,
            typeof(RectTransform)
        );

        obj.transform.SetParent(parent, false);

        return obj;
    }

    private static TextMeshProUGUI CreateText(
        string value,
        Transform parent,
        Vector2 position,
        Vector2 size,
        int fontSize,
        Color color,
        TextAlignmentOptions alignment)
    {
        GameObject obj = CreateObject(
            "Text (TMP)",
            parent
        );

        RectTransform rect = obj.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        TextMeshProUGUI text = obj.AddComponent<TextMeshProUGUI>();

        text.text = value;
        text.font = gameFont != null
            ? gameFont
            : TMP_Settings.defaultFontAsset;

        text.fontSize = fontSize;
        text.color = new Color(1f, 0.949f, 0.839f, 1f);
        text.alignment = alignment;
        text.enableAutoSizing = false;
        text.enableWordWrapping = false;
        text.overflowMode = TextOverflowModes.Overflow;
        text.raycastTarget = false;

        return text;
    }

    private static TMP_InputField CreateInput(
        string label,
        Transform parent,
        float y,
        bool password = false)
    {
        CreateText(
            label,
            parent,
            new Vector2(0, y),
            new Vector2(560, 40),
            29,
            Color.white,
            TextAlignmentOptions.MidlineLeft
        );

        GameObject obj = CreateObject(
            label + " Input",
            parent
        );

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(0, y - 48);
        rect.sizeDelta = new Vector2(560, 50);

        Image image = obj.AddComponent<Image>();
        image.color = new Color(0.9f, 0.85f, 0.75f);

        GameObject viewport = CreateObject(
            "Text Area",
            obj.transform
        );

        RectTransform viewportRect = viewport.GetComponent<RectTransform>();

        viewportRect.anchorMin = Vector2.zero;
        viewportRect.anchorMax = Vector2.one;
        viewportRect.offsetMin = new Vector2(10, 2);
        viewportRect.offsetMax = new Vector2(-10, -2);

        viewport.AddComponent<RectMask2D>();

        GameObject textObject = CreateObject(
            "Text",
            viewport.transform
        );

        RectTransform textRect = textObject.GetComponent<RectTransform>();

        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();

        text.font = TMP_Settings.defaultFontAsset;
        text.fontSize = 23;
        text.color = Color.black;
        text.alignment = TextAlignmentOptions.MidlineLeft;
        text.enableAutoSizing = false;
        text.enableWordWrapping = false;
        text.raycastTarget = false;
        text.text = string.Empty;

        TMP_InputField input = obj.AddComponent<TMP_InputField>();

        input.targetGraphic = image;
        input.textViewport = viewportRect;
        input.textComponent = text;
        input.lineType = TMP_InputField.LineType.SingleLine;

        if (password)
        {
            input.contentType =
                TMP_InputField.ContentType.Password;
        }

        input.text = string.Empty;
        input.placeholder = null;

        return input;
    }

    // Recreate Buttons from game
    private static void CreateButton(
        string label,
        Transform parent,
        Vector2 position,
        Vector2 size,
        Color color,
        UnityEngine.Events.UnityAction action)
    {
        GameObject obj = CreateObject(
            label + " Button",
            parent
        );

        RectTransform rect = obj.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        rect.localScale = Vector3.one;
        rect.localPosition = new Vector3(
            rect.localPosition.x,
            rect.localPosition.y,
            0f
        );

        Image image = obj.AddComponent<Image>();

        Sprite unlit = FindSprite("Button_Unlit");
        Sprite hover = FindSprite("Button_Hover");
        Sprite pushed = FindSprite("Button_Pushed");
        Sprite lit = FindSprite("Button_Lit");

        image.sprite = unlit;
        image.type = Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = 2.5f;
        image.preserveAspect = false;
        image.color = Color.white;

        Button button = obj.AddComponent<Button>();

        button.targetGraphic = image;
        button.transition = Selectable.Transition.SpriteSwap;

        SpriteState states = button.spriteState;
        states.highlightedSprite = hover;
        states.pressedSprite = pushed;
        states.selectedSprite = lit;
        states.disabledSprite = unlit;

        button.spriteState = states;
        button.onClick.AddListener(action);

        GameObject textObject = CreateObject(
            "Text (TMP)",
            obj.transform
        );

        RectTransform textRect =
            textObject.GetComponent<RectTransform>();

        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.pivot = new Vector2(0.5f, 0.5f);
        textRect.anchoredPosition = new Vector2(0f, -2.37f);
        textRect.sizeDelta = new Vector2(-100f, -36.76f);

        TextMeshProUGUI text =
            textObject.AddComponent<TextMeshProUGUI>();

        text.text = label;
        text.font = gameFont != null
            ? gameFont
            : TMP_Settings.defaultFontAsset;

        text.fontSize = 35;
        text.alignment = TextAlignmentOptions.Center;
        text.color = color;
        text.enableAutoSizing = false;
        text.enableWordWrapping = false;
        text.overflowMode = TextOverflowModes.Overflow;
        text.raycastTarget = false;
    }

    private static Sprite FindSprite(string name)
    {
        Sprite[] sprites = Resources.FindObjectsOfTypeAll<Sprite>();

        foreach (Sprite sprite in sprites)
        {
            if (sprite != null && sprite.name == name)
                return sprite;
        }

        return null;
    }

    private static TMP_FontAsset FindGameFont()
    {
        TMP_FontAsset[] fonts = Resources.FindObjectsOfTypeAll<TMP_FontAsset>();

        foreach (TMP_FontAsset font in fonts)
        {
            if (font != null && font.name == GameFontName)
                return font;
        }

        return null;
    }

    internal static IEnumerator ConnectRoutine()
    {
        statusText.text = "Connecting...";

        yield return null;

        // Use background thread
        Task<bool> connectionTask = Client.ConnectToArchipelago(
            serverInput.text,
            playerInput.text,
            passwordInput.text
        );

        while (!connectionTask.IsCompleted)
            yield return null;

        if (connectionTask.IsFaulted)
        {
            Client.Log.LogError($"[AP] Connection task failed: {connectionTask.Exception}");

            statusText.text = "Connection failed";
            yield break;
        }

        bool connected = connectionTask.Result;

        statusText.text = connected
            ? "Connected successfully"
            : "Connection failed";
    }
}

public class APMenuBehaviour : MonoBehaviour
{
    public void StartConnection()
    {
        StartCoroutine(APConnectMenu.ConnectRoutine());
    }
}

[HarmonyPatch(typeof(Button), "Press")]
public static class APConnectMenuButton
{
    private static bool Prefix(Button __instance)
    {
        if (__instance == null || __instance.name != "Score")
            return true;

        string path = TransformHelper.GetPath(__instance.transform);

        if (path != "MainMenu Canvas/StartMenu/ButtonSelections/Buttons/ScorePanel/Score")
            return true;

        APConnectMenu.Open();

        return false;
    }
}