using Godot;

namespace BastionCraft.ui;

public partial class ItemSlot: NinePatchRect
{
	[Export] private TextureRect _icon;
	[Export] private Label _count;

	public void SetContent(Texture2D icon, int count)
	{
		_icon.Texture = icon;
		_count.Text = count.ToString();
		_count.Visible = count > 1;
	}
}
