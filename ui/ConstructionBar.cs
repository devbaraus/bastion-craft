using BastionCraft.scripts;
using Godot;

namespace BastionCraft.ui;

// Barra de vida no mundo. Fica escondida enquanto a vida está cheia.
public partial class ConstructionBar : ProgressBar
{
	[Export]
	private Building _building;

	public override void _Ready()
	{
		ShowPercentage = true;
		// Começa cheia sem ler _health.Current, que pode ainda não ter rodado o _Ready.
		MaxValue = _building.Data.BuildWork;
		Value = _building.Work;
		Hide();
		_building.ConstructionProgressed += OnConstructionProgress;
	}

	private void OnConstructionProgress(int current, int max)
	{
		MaxValue = max;
		Value = current;
		Visible = current < max;
	}
}
