using Godot;

namespace BastionCraft.scripts;

[GlobalClass]
public partial class CropData: Resource
{
	[Export] public string Id { get; set; }
	[Export] public string DisplayName { get; set; }
	[Export] public int Seconds { get; set; }
	[Export] public Texture2D[] StageTextures {get; set;}
	[Export] public ItemResource HarvestItem { get; set; }
	[Export] public int HarvestAmount { get; set; } = 1;
}
