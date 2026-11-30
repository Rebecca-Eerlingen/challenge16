using Godot;

public partial class FarmingTipPopup : CanvasLayer
{
    private Label _titleLabel;
    private Label _messageLabel;
    private PanelContainer _panel;
    private Timer _closeTimer;

    public override void _Ready()
    {
        AddToGroup("farming_tip_popup");
        BuildInterface();
    }

    public void ShowTip(string title, string message)
    {
        if (_panel == null)
        {
            BuildInterface();
        }

        _titleLabel.Text = title;
        _messageLabel.Text = message;
        _panel.Visible = true;
        _closeTimer.Start();
    }

    private void BuildInterface()
    {
        var root = new Control();
        root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        root.MouseFilter = Control.MouseFilterEnum.Ignore;
        AddChild(root);

        _panel = new PanelContainer
        {
            AnchorLeft = 0.5f,
            AnchorRight = 0.5f,
            AnchorTop = 0.0f,
            OffsetLeft = -210,
            OffsetRight = 210,
            OffsetTop = 24,
            OffsetBottom = 145,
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
