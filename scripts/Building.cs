using Godot;

namespace BastionCraft.scripts;

public partial class Building : StaticBody2D
{
	public BuildingData Data { get; private set; }
	public Rect2I Area { get; private set; }

	public Vector2I EntranceCell => new(Area.Position.X + Area.Size.X / 2, Area.End.Y);

	[Export] public Sprite2D Sprite { get; private set; }

	public void Initialize(BuildingData data, Rect2I area)
	{
		Data = data;
		Area = area;
	}
}
