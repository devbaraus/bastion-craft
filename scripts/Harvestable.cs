using Godot;

namespace BastionCraft.scripts;

public partial class Harvestable : StaticBody2D
{
	[Export] private int _health = 3;
	[Export] private Sprite2D _sprite;
	[Export] private Tool _requiredTool;

	// TODO -> Remover futuramente
	public Tool RequiredTool => _requiredTool;

	[ExportGroup("Drop")]
	[Export] private PackedScene _dropScene;
	[Export] private ItemResource _dropItem;
	[Export] private int _dropAmount = 3;

	private Tween _hitTween;

	public void TakeHit(Tool tool, int damage)
	{
		if (tool != _requiredTool || _health <= 0)
		{
			return;
		}

		_health -= damage;

		if (_health <= 0)
		{
			ItemDrop.Spawn(_dropScene, GetParent(), _dropItem, _dropAmount, GlobalPosition);
			QueueFree();
			return;
		}

		PlayHitEffect();
	}

	// Achata o sprite e volta ao normal.
	private void PlayHitEffect()
	{
		_hitTween?.Kill();
		_sprite.Scale = new Vector2(1.15f, 0.85f);
		_hitTween = CreateTween();
		_hitTween.TweenProperty(_sprite, "scale", Vector2.One, 0.15);
	}
}
