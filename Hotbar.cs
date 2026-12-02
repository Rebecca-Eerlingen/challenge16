using Godot;

public partial class Hotbar : CanvasLayer
{
	private string[] _tools = { "Hand", "Gieter", "Zaad", "Schoffel" };
	private int _selectedIndex = 0;
	private PanelContainer[] _slots = new PanelContainer[4];

	public string SelectedTool => _tools[_selectedIndex];

	public override void _Ready()
	{
		AddToGroup("hotbar");
		MaakHotbar();
		UpdateHotbar();
	}

	public override void _Process(double delta)
	{
		int oudeIndex = _selectedIndex;

		if (Input.IsActionJustPressed("Hotbar1")) _selectedIndex = 0;
		if (Input.IsActionJustPressed("Hotbar2")) _selectedIndex = 1;
		if (Input.IsActionJustPressed("Hotbar3")) _selectedIndex = 2;
		if (Input.IsActionJustPressed("Hotbar4")) _selectedIndex = 3;

		if (oudeIndex != _selectedIndex)
		{
			UpdateHotbar();
		}
	}

	private void MaakHotbar()
	{
		HBoxContainer container = new HBoxContainer();
		container.AnchorLeft = 0.5f;
		container.AnchorRight = 0.5f;
		container.AnchorTop = 1.0f;
		container.AnchorBottom = 1.0f;
		container.OffsetLeft = -210;
		container.OffsetRight = 210;
		container.OffsetTop = -70;
		container.OffsetBottom = -10;
		container.AddThemeConstantOverride("separation", 10);
		AddChild(container);

		for (int i = 0; i < _tools.Length; i++)
		{
			PanelContainer slot = new PanelContainer();
			slot.CustomMinimumSize = new Vector2(95, 55);
			container.AddChild(slot);
			_slots[i] = slot;

			Label label = new Label();
			label.Text = (i + 1) + " - " + _tools[i];
			label.HorizontalAlignment = HorizontalAlignment.Center;
			label.VerticalAlignment = VerticalAlignment.Center;
			label.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
			slot.AddChild(label);
		}
	}

	private void UpdateHotbar()
	{
		for (int i = 0; i < _slots.Length; i++)
		{
			StyleBoxFlat style = new StyleBoxFlat();

			if (i == _selectedIndex)
			{
				style.BgColor = new Color(0.4f, 0.35f, 0.2f);
				style.BorderColor = new Color(1.0f, 0.9f, 0.2f);
				style.SetBorderWidthAll(3);
			}
			else
			{
				style.BgColor = new Color(0.2f, 0.2f, 0.2f);
				style.BorderColor = new Color(0.5f, 0.5f, 0.5f);
				style.SetBorderWidthAll(2);
			}

			style.SetCornerRadiusAll(5);
			_slots[i].AddThemeStyleboxOverride("panel", style);
		}
	}
}
