using Godot;

public partial class CropPlot : Area2D
{
    [Export] public int FirstGrowthFrame = 1;
    [Export] public int MaxGrowthStage = 3;
    [Export] public float GrowthSeconds = 4.0f;

    private Sprite2D _sprite;
    private Timer _growthTimer;
    private CollisionShape2D _interactionShape;
    private Label _feedbackLabel;
    private int _currentStage;
    private bool _isPlanted;
    private bool _isWatered;
    private bool _hasWeed;

    public Vector2 InteractionPosition => _interactionShape.GlobalPosition;

    public override void _Ready()
    {
        _sprite = GetNode<Sprite2D>("Sprite2D");
        _growthTimer = GetNode<Timer>("Timer");
        _interactionShape = GetNode<CollisionShape2D>("CollisionShape2D");

        AddToGroup("crop_plots");
        _growthTimer.WaitTime = GrowthSeconds;
        _growthTimer.Timeout += OnGrowthTimerTimeout;

        _feedbackLabel = new Label
        {
            Text = string.Empty,
            HorizontalAlignment = HorizontalAlignment.Center,
            CustomMinimumSize = new Vector2(36, 28)
        };
        _feedbackLabel.AddThemeFontSizeOverride("font_size", 24);
        _feedbackLabel.ZIndex = 10;
        AddChild(_feedbackLabel);
        PositionFeedbackLabel();

        _sprite.Visible = false;
    }

    private void PositionFeedbackLabel()
    {
        Vector2 spriteCenter = ToLocal(_sprite.ToGlobal(Vector2.Zero));
        Vector2 labelSize = _feedbackLabel.CustomMinimumSize;
        _feedbackLabel.Position = spriteCenter
            + new Vector2(-labelSize.X / 2, -54);
    }

    public void Interact()
    {
        if (!_isPlanted)
        {
            PlantWheat();
            return;
        }

        if (_hasWeed)
        {
            RemoveWeed();
            return;
        }

        if (!_isWatered)
        {
            WaterWheat();
            return;
        }

        if (_currentStage >= MaxGrowthStage)
        {
            HarvestWheat();
        }
    }

    private void PlantWheat()
    {
        _isPlanted = true;
        _isWatered = false;
        _hasWeed = false;
        _currentStage = FirstGrowthFrame;
        _sprite.Frame = _currentStage;
        _sprite.Visible = true;
        _feedbackLabel.Text = "💧";
        ShowTip(
            "tutorial",
            "Zo speel je",
            "Plant tarwe met E, geef water als je de druppel ziet en verwijder onkruid met E. Oogst zodra de tarwe rijp is.",
            InteractionPosition);
    }

    private void WaterWheat()
    {
        _isWatered = true;
        _feedbackLabel.Text = _hasWeed ? "🌿" : "";
        ShowTip("water", "Water gegeven", "Water helpt de tarwe groeien.", InteractionPosition);
        _growthTimer.Start();
    }

    private void RemoveWeed()
    {
        _hasWeed = false;
        _feedbackLabel.Text = _isWatered ? "" : "💧";
        ShowTip("weed", "Onkruid verwijderd", "Onkruid neemt licht en voeding weg van je gewas.", InteractionPosition);
    }

    private void OnGrowthTimerTimeout()
    {
        if (!_isPlanted || !_isWatered)
        {
            return;
        }

        if (_currentStage < MaxGrowthStage)
        {
            _currentStage++;
            _sprite.Frame = _currentStage;
        }

        if (_currentStage >= MaxGrowthStage)
        {
            _growthTimer.Stop();
            _feedbackLabel.Text = "✓";
            ShowTip("ripe", "Tarwe is rijp", "Druk op E om de tarwe te oogsten.", InteractionPosition);
            return;
        }

        if (GD.Randi() % 3 == 0)
        {
            _hasWeed = true;
            _feedbackLabel.Text = "🌿";
            ShowTip("weed", "Onkruid ontdekt", "Druk op E bij dit veld om het onkruid te verwijderen.", InteractionPosition);
        }
    }

    private void HarvestWheat()
    {
        Inventory inventory = GetTree().GetFirstNodeInGroup("inventory") as Inventory;
        if (inventory == null)
        {
            GD.PushError("Inventory node is missing from the main scene.");
            return;
        }

        _isPlanted = false;
        _isWatered = false;
        _hasWeed = false;
        _currentStage = 0;
        _growthTimer.Stop();
        _sprite.Visible = false;
        _feedbackLabel.Text = string.Empty;
        inventory.AddWheat(1);
        ShowTip("harvest", "Tarwe geoogst", "De tarwe is toegevoegd aan je eerste inventarisvak.", InteractionPosition);
    }

    private void ShowTip(string id, string title, string message, Vector2 worldPosition)
    {
        if (GetTree().GetFirstNodeInGroup("farming_tip_popup") is FarmingTipPopup popup)
        {
            popup.ShowTip(id, title, message, worldPosition);
        }
    }
}
