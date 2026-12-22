using Godot;

namespace BastionCraft.scripts;

public partial class Villager: CharacterBody2D
{
	[Export] private AnimatedSprite2D _sprite;
	[Export] private AnimatedSprite2D _toolSprite;

	public VillagerHouse Home { get; private set; }

	public void Initialize(VillagerHouse home) => Home = home;

	public override void _Ready()
	{
		_sprite.Play("idle");
		_toolSprite.Visible = false;
	}

}
