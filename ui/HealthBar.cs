using BastionCraft.scripts;
using Godot;

namespace BastionCraft.ui;

// Barra de vida no mundo. Fica escondida enquanto a vida está cheia.
public partial class HealthBar : ProgressBar
{
	[Export] private HealthComponent _health;

	public override void _Ready()
	{
		ShowPercentage = false;
		// Começa cheia sem ler _health.Current, que pode ainda não ter rodado o _Ready.
		MaxValue = _health.MaxHealth;
		Value = _health.MaxHealth;
		Hide();
		_health.Changed += OnHealthChanged;
	}

	private void OnHealthChanged(int current, int max)
	{
		MaxValue = max;
		Value = current;
		Visible = current < max;
	}
}
