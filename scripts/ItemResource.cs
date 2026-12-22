using Godot;

namespace BastionCraft.scripts;

[GlobalClass]
public partial class ItemResource : Resource
{
	[Export] public string Id { get; set; }
	[Export] public string DisplayName { get; set; }
	[Export] public ItemCategory Category { get; set; }
	[Export] public Texture2D Icon { get; set; }
	[Export] public int ExperiencePoints { get; set; } = 1;
}
