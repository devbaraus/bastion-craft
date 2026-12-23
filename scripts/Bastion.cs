using Godot;

namespace BastionCraft.scripts;

public partial class Bastion : Building
{
	[Export]
	public HealthComponent Health { get; private set; }

	private Tween _hitTween;

	public override void _Ready()
	{
		Health.Changed += (_, _) => PlayHitEffect();
	}

	private void PlayHitEffect()
	{
		_hitTween?.Kill();
		Sprite.Scale = new Vector2(1.15f, 0.85f);
		_hitTween = CreateTween();
		_hitTween.TweenProperty(Sprite, "scale", Vector2.One, 0.15);
	}
}
