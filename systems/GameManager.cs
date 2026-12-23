using BastionCraft.scripts;

namespace BastionCraft.systems;

public partial class GameManager : Node
{
	[Export]
	private BuildManager _buildManager;

	[Export]
	private DayNightCycle _dayNightCycle;

	[Export]
	private BuildingData _bastionData;

	[Export]
	private Vector2I _bastionAnchor = new(0, -2);

	public Bastion? Bastion { get; private set; }

	public event GameOverEventHandler GameOver;

	public override void _Ready()
	{
		var area = BuildManager.GetFootprint(_bastionData.Size, _bastionAnchor);
		Bastion = _buildManager.Place(_bastionData, area) as Bastion;

		if (Bastion == null)
		{
			GD.PushError("Bastion não foi criado: área ocupada ou cena sem script Bastion.");
			return;
		}

		Bastion.Health.Died += OnBastionDestroyed;
	}

	private void OnBastionDestroyed()
	{
		GetTree().Paused = true;
		GameOver?.Invoke(_dayNightCycle.Day);
	}
}
