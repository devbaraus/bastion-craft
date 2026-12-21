using Godot;

namespace BastionCraft.scripts;

public partial class CellHighlight: Node2D
{
	public override void _Draw()
	{
		DrawRect(new Rect2(-7.5f, -7.5f, 15, 15), Colors.White, false, 1);
	}
}
