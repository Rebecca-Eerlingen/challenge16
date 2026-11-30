using Godot;

public partial class FarmingTipPopup : CanvasLayer
{
    private const string SettingsPath = "user://farming_tips.cfg";
    private const string SettingsSection = "shown_tips";

    private Label _titleLabel;
    private Label _messageLabel;
    private PanelContainer _panel;
    private Timer _closeTimer;
    private ConfigFile _settings;

    public override void _Ready()
    {
        AddToGroup("farming_tip_popup");
        _settings = new ConfigFile();
        Error loadResult = _settings.Load(SettingsPath);
        if (loadResult != Error.Ok && loadResult != Error.FileNotFound)
        {
            GD.PushError($"Could not load farming tip settings: {loadResult}.");
        }

        BuildInterface();
    }

    public void ShowTip(string id, string title, string message, Vector2 worldPosition)
    {
        if (_settings.GetValue(SettingsSection, id, false).AsBool())
        {
            return;
        }

        _settings.SetValue(SettingsSection, id, true);
        Error saveResult = _settings.Save(SettingsPath);
        if (saveResult != Error.Ok)
        {
            GD.PushError($"Could not save farming tip settings: {saveResult}.");
        }

        Vector2 screenPosition = GetViewport().GetCanvasTransform() * worldPosition;
        DisplayTip(title, message, screenPosition, centerAtPosition: false);
    }

    private void ReplayTutorial()
    {
        Vector2 screenCenter = GetViewport().GetVisibleRect().Size / 2;
        DisplayTip(
            "Zo speel je",
            "Plant tarwe met E, geef water als je de druppel ziet en verwijder onkruid met E. Oogst zodra de tarwe rijp is.",
            screenCenter,
            centerAtPosition: true);
    }

    private void DisplayTip(string title, string message, Vector2 screenPosition, bool centerAtPosition)
    {
        if (_panel == null)
        {
            BuildInterface();
        }

        _titleLabel.Text = title;
        _messageLabel.Text = message;
        _panel.Visible = true;
        PositionPopup(screenPosition, centerAtPosition);
        _closeTimer.Start();
    }

    private void PositionPopup(Vector2 target, bool centerAtPosition)
    {
        Vector2 viewportSize = GetViewport().GetVisibleRect().Size;
        Vector2 panelSize = _panel.GetCombinedMinimumSize();
        panelSize.X = Mathf.Max(panelSize.X, 420);
        panelSize.Y = Mathf.Max(panelSize.Y, 120);

        _panel.AnchorLeft = 0;
        _panel.AnchorRight = 0;
        _panel.AnchorTop = 0;
        _panel.AnchorBottom = 0;
        _panel.OffsetLeft = 0;
        _panel.OffsetRight = panelSize.X;
        _panel.OffsetTop = 0;
        _panel.OffsetBottom = panelSize.Y;

        float x = target.X - panelSize.X / 2;
        float y = centerAtPosition
            ? target.Y - panelSize.Y / 2
            : target.Y - panelSize.Y - 20;
        x = Mathf.Clamp(x, 8, Mathf.Max(8, viewportSize.X - panelSize.X - 8));
        y = Mathf.Clamp(y, 8, Mathf.Max(8, viewportSize.Y - panelSize.Y - 8));
        _panel.Position = new Vector2(x, y);
    }

    private void BuildInterface()
    {
        var root = new Control();
        root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        root.MouseFilter = Control.MouseFilterEnum.Ignore;
        AddChild(root);

        var tutorialButton = new Button
        {
            Text = "Tutorial",
            TooltipText = "Tutorial opnieuw bekijken",
            AnchorLeft = 1.0f,
            AnchorRight = 1.0f,
            AnchorTop = 0.5f,
            AnchorBottom = 0.5f,
            OffsetLeft = -142,
            OffsetRight = -16,
            OffsetTop = -22,
            OffsetBottom = 22,
            ZIndex = 20
        };
        tutorialButton.Pressed += ReplayTutorial;
        root.AddChild(tutorialButton);

        _panel = new PanelContainer
        {
            AnchorLeft = 0.5f,
            AnchorRight = 0.5f,
            AnchorTop = 0.0f,
            OffsetLeft = -210,
            OffsetRight = 210,
            OffsetTop = 24,
            OffsetBottom = 145,
            CustomMinimumSize = new Vector2(420, 120),
            Visible = false
        };
        _panel.AddThemeStyleboxOverride("panel", CreatePopupStyle());
        root.AddChild(_panel);

        var margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", 18);
        margin.AddThemeConstantOverride("margin_right", 18);
        margin.AddThemeConstantOverride("margin_top", 12);
        margin.AddThemeConstantOverride("margin_bottom", 12);
        _panel.AddChild(margin);

        var content = new VBoxContainer
        {
            Alignment = BoxContainer.AlignmentMode.Center
        };
        content.AddThemeConstantOverride("separation", 6);
        margin.AddChild(content);

        _titleLabel = new Label
        {
            HorizontalAlignment = HorizontalAlignment.Center
        };
        _titleLabel.AddThemeFontSizeOverride("font_size", 22);
        content.AddChild(_titleLabel);

        _messageLabel = new Label
        {
            AutowrapMode = TextServer.AutowrapMode.Word,
            HorizontalAlignment = HorizontalAlignment.Center
        };
        _messageLabel.AddThemeFontSizeOverride("font_size", 16);
        content.AddChild(_messageLabel);

        _closeTimer = new Timer
        {
            WaitTime = 5.0,
            OneShot = true
        };
        _closeTimer.Timeout += () => _panel.Visible = false;
        AddChild(_closeTimer);
    }

    private static StyleBoxFlat CreatePopupStyle()
    {
        var style = new StyleBoxFlat
        {
            BgColor = new Color(0.12f, 0.16f, 0.13f, 0.96f),
            BorderColor = new Color(0.91f, 0.78f, 0.43f)
        };
        style.SetBorderWidthAll(3);
        style.SetCornerRadiusAll(8);
        return style;
    }
}
