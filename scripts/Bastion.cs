using Godot;

namespace BastionCraft.scripts;

public partial class Bastion: Building
{
	[Export] public HealthComponent Health { get; private set; }
}
