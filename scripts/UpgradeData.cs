using Godot;

namespace BastionCraft.scripts;

[GlobalClass]
public partial class UpgradeData : Resource
{
	// Precisa ser único: é a chave usada no progresso e no save.
	[Export] public string Id { get; set; }
	[Export] public string DisplayName { get; set; }
	[Export(PropertyHint.MultilineText)] public string Description { get; set; }
	[Export] public Texture2D Icon { get; set; }
	[Export] public int MaxRank { get; set; } = 1;
	[Export] public int Cost { get; set; } = 1;

	// Melhorias que precisam estar desbloqueadas antes desta.
	[Export] public UpgradeData[] Requires { get; set; } = [];
}
