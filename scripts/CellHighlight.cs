using Godot;

namespace BastionCraft.scripts;

public partial class CellHighlight: Node2D
{
	private const float TileSize = 16f;

	private Vector2I _size = Vector2I.Zero;
	private Color _color = Colors.White;

	public void ShowArea(Vector2 postion, Vector2I size, Color color)
	{
		GlobalPosition = postion;
		Visible = true;
		if (size == _size && color == _color)
		{
			return;
		}

		_size = size;
		_color = color;
		QueueRedraw();
	}

	public override void _Draw()
	{
		var half = TileSize / 2f - 0.5f;
		var rect = new Rect2(-half, -half, _size.X * TileSize-1, _size.Y * TileSize-1);
		DrawRect(rect, _color, false, 1);
	}
}
