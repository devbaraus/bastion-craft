using Godot;

namespace BastionCraft.scripts;

[GlobalClass]
public partial class BuildingData : Resource
{
	[Export]
	public string Id { get; set; }

	[Export]
	public string DisplayName { get; set; }

	[Export]
	public PackedScene Scene { get; set; }

	[Export]
	public Vector2I Size { get; set; } = Vector2I.One;

	[Export]
	public Texture2D Icon { get; set; }

	[Export]
	public int BuildWork { get; set; } = 5;

	[Export]
	public Godot.Collections.Dictionary<ItemResource, int> Cost { get; set; } = new();
}
