using UnityEngine;
using UnityEngine.UI;

public class KnightHudCanvas : MonoBehaviour
{
    public bool IsReady { get; private set; }

    private KnightGameManager manager;
    private Canvas canvas;
    private Text hpText;
    private Text coinText;
    private Text enemyText;
    private Text comboText;
    private Text skillText;
    private Text controlsText;
    private Text statusText;
    private Image hpFill;
    private Image hpFlash;
    private Image skillFill;
    private Image skillReadyGlow;
    private GameObject bossRoot;
    private Text bossNameText;
    private Image bossFill;
    private Text bossValueText;
    private GameObject overlayRoot;
    private Text overlayTitle;
    private Text overlayBody;
    private Text overlayHint;

    public void Setup(KnightGameManager gameManager)
    {
        manager = gameManager;
        try
        {
            BuildUi();
            IsReady = true;
        }
        catch (System.Exception exception)
        {
            Debug.LogError($"KnightHudCanvas setup failed: {exception}");
            IsReady = false;
        }
    }

    private void Update()
    {
        if (manager == null)
        {
            manager = KnightGameManager.Instance;
            if (manager == null)
            {
                return;
            }
        }

        if (!IsReady)
        {
            return;
        }

        UpdateHud();
    }

    private void BuildUi()
    {
        canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.65f;

        gameObject.AddComponent<GraphicRaycaster>();

        Font font = Resources.GetBuiltinResource<Font>("Arial.ttf");

        GameObject chromeRoot = CreatePanel(
            "Chrome",
            transform,
            new Vector2(0f, 0f),
            new Vector2(1f, 1f),
            Vector2.zero,
            Vector2.zero,
            new Color(0f, 0f, 0f, 0f));

        CreatePanel(
            "TopShade",
            chromeRoot.transform,
            new Vector2(0f, 1f),
            new Vector2(1f, 1f),
            new Vector2(0f, 0f),
            new Vector2(0f, 170f),
            new Color(0.02f, 0.05f, 0.09f, 0.28f));

        CreatePanel(
            "BottomShade",
            chromeRoot.transform,
            new Vector2(0f, 0f),
            new Vector2(1f, 0f),
            new Vector2(0f, 0f),
            new Vector2(0f, 120f),
            new Color(0.01f, 0.03f, 0.05f, 0.18f));

        GameObject topPanel = CreatePanel(
            "TopPanel",
            transform,
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(28f, -24f),
            new Vector2(480f, 208f),
            new Color(0.04f, 0.07f, 0.12f, 0.76f));
        AddShadow(topPanel, new Color(0f, 0f, 0f, 0.55f), new Vector2(4f, -4f));

        CreatePanel(
            "TopAccent",
            topPanel.transform,
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(16f, -12f),
            new Vector2(448f, 6f),
            new Color(0.33f, 0.73f, 0.95f, 0.92f));

        Text titleText = CreateText(
            "Title",
            topPanel.transform,
            "Knight Adventure 2D",
            font,
            24,
            FontStyle.Bold,
            new Vector2(18f, -22f),
            new Vector2(320f, 30f),
            TextAnchor.UpperLeft,
            Color.white);
        AddShadow(titleText.gameObject, new Color(0f, 0f, 0f, 0.6f), new Vector2(1f, -1f));

        CreateText(
            "Subtitle",
            topPanel.transform,
            "Night Raid Vertical Slice",
            font,
            13,
            FontStyle.Normal,
            new Vector2(18f, -50f),
            new Vector2(240f, 20f),
            TextAnchor.UpperLeft,
            new Color(0.7f, 0.88f, 1f, 0.92f));

        hpText = CreateText(
            "HpLabel",
            topPanel.transform,
            "Sinh luc",
            font,
            14,
            FontStyle.Bold,
            new Vector2(18f, -82f),
            new Vector2(120f, 20f),
            TextAnchor.UpperLeft,
            new Color(0.98f, 0.89f, 0.89f, 1f));

        hpFill = CreateBar(
            "HpBar",
            topPanel.transform,
            new Vector2(18f, -104f),
            new Vector2(286f, 18f),
            new Color(0.89f, 0.26f, 0.29f, 1f),
            out hpFlash);

        skillText = CreateText(
            "SkillLabel",
            topPanel.transform,
            "Ky nang",
            font,
            14,
            FontStyle.Bold,
            new Vector2(18f, -134f),
            new Vector2(120f, 20f),
            TextAnchor.UpperLeft,
            new Color(0.83f, 0.94f, 1f, 1f));

        skillFill = CreateBar(
            "SkillBar",
            topPanel.transform,
            new Vector2(18f, -156f),
            new Vector2(286f, 14f),
            new Color(0.24f, 0.76f, 0.93f, 1f),
            out skillReadyGlow);

        GameObject coinCard = CreatePanel(
            "CoinCard",
            topPanel.transform,
            new Vector2(1f, 1f),
            new Vector2(1f, 1f),
            new Vector2(-18f, -24f),
            new Vector2(136f, 64f),
            new Color(0.12f, 0.11f, 0.08f, 0.72f));
        SetPivot(coinCard, new Vector2(1f, 1f));
        coinText = CreateText(
            "CoinValue",
            coinCard.transform,
            "Coin 0/0",
            font,
            18,
            FontStyle.Bold,
            new Vector2(12f, -10f),
            new Vector2(112f, 24f),
            TextAnchor.UpperLeft,
            new Color(1f, 0.9f, 0.42f, 1f));
        CreateText(
            "CoinHint",
            coinCard.transform,
            "Thu thap du de mo cong",
            font,
            11,
            FontStyle.Normal,
            new Vector2(12f, -36f),
            new Vector2(112f, 18f),
            TextAnchor.UpperLeft,
            new Color(1f, 0.96f, 0.8f, 0.9f));

        GameObject enemyCard = CreatePanel(
            "EnemyCard",
            topPanel.transform,
            new Vector2(1f, 1f),
            new Vector2(1f, 1f),
            new Vector2(-18f, -96f),
            new Vector2(136f, 64f),
            new Color(0.11f, 0.09f, 0.12f, 0.72f));
        SetPivot(enemyCard, new Vector2(1f, 1f));
        enemyText = CreateText(
            "EnemyValue",
            enemyCard.transform,
            "Quai 0",
            font,
            18,
            FontStyle.Bold,
            new Vector2(12f, -10f),
            new Vector2(112f, 24f),
            TextAnchor.UpperLeft,
            new Color(1f, 0.73f, 0.47f, 1f));
        CreateText(
            "EnemyHint",
            enemyCard.transform,
            "Don sach de mo gate",
            font,
            11,
            FontStyle.Normal,
            new Vector2(12f, -36f),
            new Vector2(112f, 18f),
            TextAnchor.UpperLeft,
            new Color(1f, 0.87f, 0.78f, 0.9f));

        comboText = CreateText(
            "ComboState",
            topPanel.transform,
            string.Empty,
            font,
            13,
            FontStyle.Bold,
            new Vector2(320f, -144f),
            new Vector2(144f, 20f),
            TextAnchor.UpperLeft,
            new Color(0.98f, 0.88f, 0.56f, 1f));

        controlsText = CreateText(
            "Controls",
            topPanel.transform,
            "A D move   Space jump   J combo   K dash slash",
            font,
            12,
            FontStyle.Normal,
            new Vector2(18f, -178f),
            new Vector2(446f, 18f),
            TextAnchor.UpperLeft,
            new Color(0.76f, 0.86f, 0.96f, 0.9f));

        statusText = CreateText(
            "Status",
            topPanel.transform,
            string.Empty,
            font,
            13,
            FontStyle.Bold,
            new Vector2(18f, -196f),
            new Vector2(446f, 18f),
            TextAnchor.UpperLeft,
            new Color(1f, 0.95f, 0.72f, 1f));

        bossRoot = CreatePanel(
            "BossPanel",
            transform,
            new Vector2(0.5f, 1f),
            new Vector2(0.5f, 1f),
            new Vector2(0f, -28f),
            new Vector2(560f, 88f),
            new Color(0.08f, 0.03f, 0.06f, 0.82f));
        SetPivot(bossRoot, new Vector2(0.5f, 1f));
        AddShadow(bossRoot, new Color(0f, 0f, 0f, 0.62f), new Vector2(4f, -4f));

        CreatePanel(
            "BossAccent",
            bossRoot.transform,
            new Vector2(0.5f, 1f),
            new Vector2(0.5f, 1f),
            new Vector2(0f, -12f),
            new Vector2(516f, 4f),
            new Color(0.88f, 0.28f, 0.35f, 0.94f));

        bossNameText = CreateText(
            "BossName",
            bossRoot.transform,
            "Boss",
            font,
            20,
            FontStyle.Bold,
            new Vector2(-220f, -18f),
            new Vector2(260f, 24f),
            TextAnchor.UpperLeft,
            Color.white);
        SetAnchors(bossNameText.gameObject, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, 1f));

        GameObject bossBarBg = CreatePanel(
            "BossBarBg",
            bossRoot.transform,
            new Vector2(0.5f, 1f),
            new Vector2(0.5f, 1f),
            new Vector2(0f, -52f),
            new Vector2(516f, 18f),
            new Color(0.18f, 0.08f, 0.1f, 1f));
        SetPivot(bossBarBg, new Vector2(0.5f, 1f));

        GameObject bossFillObject = new GameObject("BossFill", typeof(RectTransform), typeof(Image));
        bossFillObject.transform.SetParent(bossBarBg.transform, false);
        RectTransform bossFillRect = bossFillObject.GetComponent<RectTransform>();
        bossFillRect.anchorMin = new Vector2(0f, 0f);
        bossFillRect.anchorMax = new Vector2(1f, 1f);
        bossFillRect.offsetMin = new Vector2(3f, 3f);
        bossFillRect.offsetMax = new Vector2(-3f, -3f);
        bossFill = bossFillObject.GetComponent<Image>();
        bossFill.type = Image.Type.Filled;
        bossFill.fillMethod = Image.FillMethod.Horizontal;
        bossFill.fillOrigin = (int)Image.OriginHorizontal.Left;
        bossFill.color = new Color(0.9f, 0.22f, 0.24f, 1f);

        bossValueText = CreateText(
            "BossValue",
            bossRoot.transform,
            string.Empty,
            font,
            14,
            FontStyle.Bold,
            new Vector2(176f, -18f),
            new Vector2(120f, 20f),
            TextAnchor.UpperRight,
            new Color(1f, 0.9f, 0.9f, 1f));
        SetAnchors(bossValueText.gameObject, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(1f, 1f));

        overlayRoot = CreatePanel(
            "Overlay",
            transform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            new Vector2(760f, 360f),
            new Color(0.03f, 0.05f, 0.09f, 0.9f));
        SetPivot(overlayRoot, new Vector2(0.5f, 0.5f));
        AddShadow(overlayRoot, new Color(0f, 0f, 0f, 0.68f), new Vector2(6f, -6f));

        CreatePanel(
            "OverlayAccent",
            overlayRoot.transform,
            new Vector2(0.5f, 1f),
            new Vector2(0.5f, 1f),
            new Vector2(0f, -18f),
            new Vector2(660f, 6f),
            new Color(0.33f, 0.73f, 0.95f, 1f));

        overlayTitle = CreateText(
            "OverlayTitle",
            overlayRoot.transform,
            string.Empty,
            font,
            34,
            FontStyle.Bold,
            new Vector2(0f, -58f),
            new Vector2(680f, 42f),
            TextAnchor.UpperCenter,
            Color.white);
        SetAnchors(overlayTitle.gameObject, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f));

        overlayBody = CreateText(
            "OverlayBody",
            overlayRoot.transform,
            string.Empty,
            font,
            18,
            FontStyle.Normal,
            new Vector2(0f, -136f),
            new Vector2(660f, 100f),
            TextAnchor.UpperCenter,
            new Color(0.89f, 0.95f, 1f, 1f));
        SetAnchors(overlayBody.gameObject, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f));

        overlayHint = CreateText(
            "OverlayHint",
            overlayRoot.transform,
            string.Empty,
            font,
            21,
            FontStyle.Bold,
            new Vector2(0f, -264f),
            new Vector2(660f, 30f),
            TextAnchor.UpperCenter,
            new Color(1f, 0.92f, 0.62f, 1f));
        SetAnchors(overlayHint.gameObject, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f));
    }

    private void UpdateHud()
    {
        if (hpText == null || manager == null)
        {
            return;
        }

        hpText.text = $"Sinh luc  {manager.PlayerCurrentHealth}/{manager.PlayerMaxHealth}";
        coinText.text = $"Coin {manager.CollectedCoins}/{manager.TotalCoins}";
        enemyText.text = $"Quai {manager.EnemiesDefeated}";
        comboText.text = manager.ComboState;
        skillText.text = $"Ky nang  {manager.SkillState}";
        controlsText.text = "A D move   Space jump   J combo   K dash slash   Shift sprint   Esc pause";
        statusText.text = manager.StatusMessage;

        if (hpFill != null)
        {
            hpFill.fillAmount = manager.PlayerHealthRatio;
        }

        if (hpFlash != null)
        {
            hpFlash.color = Color.Lerp(
                new Color(1f, 0.6f, 0.6f, 0.28f),
                new Color(1f, 0.95f, 0.95f, 0.1f),
                manager.PlayerHealthRatio);
        }

        if (skillFill != null)
        {
            skillFill.fillAmount = 1f - manager.SkillCooldownRatio;
        }

        if (skillReadyGlow != null)
        {
            skillReadyGlow.enabled = manager.SkillCooldownRatio <= 0.01f && !manager.PauseActive && !manager.IntroActive;
        }

        bool showBoss = manager.HasActiveBoss;
        bossRoot.SetActive(showBoss);
        if (showBoss)
        {
            bossNameText.text = manager.BossName;
            bossFill.fillAmount = manager.BossHealthRatio;
            bossValueText.text = $"{manager.BossCurrentHealth}/{manager.BossMaxHealth}";
        }

        if (manager.IntroActive)
        {
            overlayRoot.SetActive(true);
            overlayTitle.text = "Knight Adventure 2D";
            overlayBody.text = "Dot kich tung khu, ha gangsters va ninja, thu thap du coin roi ket lieu Kuro Boss.\nCanh nhay tren platform, dash dung luc va giu combo de di nhanh qua map.";
            overlayHint.text = "Press Enter or Space to begin";
        }
        else if (manager.PauseActive)
        {
            overlayRoot.SetActive(true);
            overlayTitle.text = "Tam Dung";
            overlayBody.text = "Nghi mot nhip roi quay lai tran chien.\nBoss se vao phase 2 khi it mau, can canh goc va dash cho chuan.";
            overlayHint.text = "Press Esc to continue";
        }
        else if (manager.GameWon)
        {
            overlayRoot.SetActive(true);
            overlayTitle.text = "Chien Thang";
            overlayBody.text = "Ban da don sach ca map, mo cong dich va ket thuc hanh trinh dem nay.";
            overlayHint.text = "Press R to replay";
        }
        else if (manager.GameLost)
        {
            overlayRoot.SetActive(true);
            overlayTitle.text = "That Bai";
            overlayBody.text = "Knight da guc xuong truoc khi vuot qua dem toi.\nCanh sat thu, giu nhan mat va thu them mot lan nua.";
            overlayHint.text = "Press R to retry";
        }
        else
        {
            overlayRoot.SetActive(false);
        }
    }

    private Image CreateBar(string name, Transform parent, Vector2 anchoredPosition, Vector2 size, Color fillColor, out Image glow)
    {
        GameObject barRoot = CreatePanel(
            $"{name}Root",
            parent,
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            anchoredPosition,
            size,
            new Color(0.11f, 0.16f, 0.22f, 0.95f));

        CreatePanel(
            $"{name}Track",
            barRoot.transform,
            new Vector2(0f, 0f),
            new Vector2(1f, 1f),
            Vector2.zero,
            Vector2.zero,
            new Color(0.05f, 0.08f, 0.12f, 1f));

        GameObject glowObject = CreatePanel(
            $"{name}Glow",
            barRoot.transform,
            new Vector2(0f, 0f),
            new Vector2(1f, 1f),
            Vector2.zero,
            Vector2.zero,
            new Color(fillColor.r, fillColor.g, fillColor.b, 0.22f));
        glow = glowObject.GetComponent<Image>();
        glow.enabled = false;

        GameObject fillObject = new GameObject($"{name}Fill", typeof(RectTransform), typeof(Image));
        fillObject.transform.SetParent(barRoot.transform, false);
        RectTransform fillRect = fillObject.GetComponent<RectTransform>();
        fillRect.anchorMin = new Vector2(0f, 0f);
        fillRect.anchorMax = new Vector2(1f, 1f);
        fillRect.offsetMin = new Vector2(2f, 2f);
        fillRect.offsetMax = new Vector2(-2f, -2f);

        Image fill = fillObject.GetComponent<Image>();
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = (int)Image.OriginHorizontal.Left;
        fill.color = fillColor;

        CreatePanel(
            $"{name}Edge",
            barRoot.transform,
            new Vector2(0f, 0f),
            new Vector2(1f, 1f),
            Vector2.zero,
            Vector2.zero,
            new Color(1f, 1f, 1f, 0.04f));

        return fill;
    }

    private GameObject CreatePanel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 size, Color color)
    {
        GameObject panel = new GameObject(name, typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(parent, false);
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(anchorMin.x, anchorMax.y);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;
        Image image = panel.GetComponent<Image>();
        image.color = color;
        return panel;
    }

    private Text CreateText(string name, Transform parent, string value, Font font, int fontSize, FontStyle style, Vector2 anchoredPosition, Vector2 size, TextAnchor alignment, Color color)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;

        Text text = textObject.GetComponent<Text>();
        text.font = font;
        text.fontSize = fontSize;
        text.fontStyle = style;
        text.alignment = alignment;
        text.color = color;
        text.text = value;
        return text;
    }

    private void AddShadow(GameObject target, Color color, Vector2 distance)
    {
        Shadow shadow = target.AddComponent<Shadow>();
        shadow.effectColor = color;
        shadow.effectDistance = distance;
    }

    private void SetPivot(GameObject target, Vector2 pivot)
    {
        if (target.TryGetComponent(out RectTransform rect))
        {
            rect.pivot = pivot;
        }
    }

    private void SetAnchors(GameObject target, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot)
    {
        if (target.TryGetComponent(out RectTransform rect))
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
        }
    }
}
