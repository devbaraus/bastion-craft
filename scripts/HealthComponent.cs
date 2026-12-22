using Godot;

namespace BastionCraft.scripts;

public partial class HealthComponent : Node
{
	[Export] public int MaxHealth { get; private set; } = 100;
	public int Current { get; private set; }
	public bool IsDead => Current <= 0;

	public event HealthChangedEventHandler Changed;
	public event DiedEventHandler Died;

	public override void _Ready()
	{
		Current = MaxHealth;
	}

	public void Damage(int amount)
	{
		if (IsDead || amount <= 0)
		{
			return;
		}

		Current = Mathf.Max(Current - amount, 0);
		Changed?.Invoke(Current, MaxHealth);

		if (IsDead)
		{
			Died?.Invoke();
		}
	}
}
