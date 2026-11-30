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
            Position = new Vector2(-18, -58),
            Text = string.Empty,
            HorizontalAlignment = HorizontalAlignment.Center,
            CustomMinimumSize = new Vector2(36, 28)
        };
        _feedbackLabel.AddThemeFontSizeOverride("font_size", 24);
        AddChild(_feedbackLabel);

        _sprite.Visible = false;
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
        ShowTip("Tarwe geplant", "Geeft de plant water met E. De druppel geeft aan wat nodig is.");
    }

    private void WaterWheat()
    {
        _isWatered = true;
        _feedbackLabel.Text = _hasWeed ? "🌿" : "";
        ShowTip("Gegeven water", "Water helpt de tarwe groeien. Houd het oog op het veld voor onkruid.");
        _growthTimer.Start();
    }

    private void RemoveWeed()
    {
        _hasWeed = false;
        _feedbackLabel.Text = _isWatered ? "" : "💧";
        ShowTip("Onkruid verwijderd", "Onkruid neemt licht en voeding weg van je gewas.");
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
            ShowTip("Tarwe is rijp", "Druk op E om de tarwe te oogsten.");
            return;
        }

        if (GD.Randi() % 3 == 0)
        {
            _hasWeed = true;
            _feedbackLabel.Text = "🌿";
            ShowTip("Onkruid ontdekt", "Druk op E bij dit veld om het onkruid te verwijderen.");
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
        ShowTip("Tarwe geoogst", "De tarwe is toegevoegd aan je eerste inventarisvak.");
    }

    private void ShowTip(string title, string message)
    {
        if (GetTree().GetFirstNodeInGroup("farming_tip_popup") is FarmingTipPopup popup)
        {
            popup.ShowTip(title, message);
        }
    }
}

