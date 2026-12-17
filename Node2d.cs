using Godot;

public partial class Node2d : Node2D
{
	private int _count = 0;
	private Label _label;
	private Button _button;

	public override void _Ready()
	{
		_label = GetNode<Label>("Label");
		_button = GetNode<Button>("Button");
		
		_label.AddThemeFontSizeOverride("font_size", 64);
		
		_label.Position = new Vector2(_label.Position.X, 300);

		_label.Text = _count.ToString();
		_button.Pressed += OnButtonPressed;
	}

	private void OnButtonPressed()
	{
		_count++;
		_label.Text = _count.ToString();
	}
}
