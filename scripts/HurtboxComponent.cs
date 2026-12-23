namespace BastionCraft.scripts;

public partial class HurtboxComponent : Area2D
{
	[Export] public HealthComponent Health { get; private set; }

	public void TakeHit(int damage)
	{
		Health.Damage(damage);
	}
}
