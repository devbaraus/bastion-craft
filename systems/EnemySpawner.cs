using BastionCraft.scripts;

namespace BastionCraft.systems;

public partial class EnemySpawner : Node
{
	[Export]
	private DayNightCycle _cycle;

	[Export]
	private GridManager _gridManager;

	[Export]
	private GameManager _gameManager;

	[Export]
	private Node2D _entities;

	[Export]
	private PackedScene _enemyScene;

	[ExportGroup("Ondas")]
	[Export]
	private int _baseCount = 3;

	[Export]
	private int _extraPerNight = 2;

	[Export]
	private float _spawnInterval = 1.5f;

	private readonly RandomNumberGenerator _rng = new();
	private int _pending;
	private double _cooldown;

	public override void _Ready()
	{
		_cycle.NightStarted += OnNightStarted;
		_cycle.DayStarted += OnDayStarted;
	}

	public override void _Process(double delta)
	{
		if (_pending <= 0)
		{
			return;
		}

		_cooldown -= delta;
		if (_cooldown > 0)
		{
			return;
		}

		_cooldown = _spawnInterval;
		_pending--;
		SpawnEnemy();
	}

	private void OnNightStarted(int day)
	{
		_pending = _baseCount + (day - 1) * _extraPerNight;
		_cooldown = 0;
	}

	private void OnDayStarted(int day)
	{
		_pending = 0;
		// GetTree().CallGroup(Enemy.Group, Node.MethodName.QueueFree);
	}

	private void SpawnEnemy()
	{
		var bastion = _gameManager.Bastion;
		if (bastion == null || !TryGetSpawnCell(out var cell))
		{
			return;
		}

		GD.Print($"Enemy spawned at {cell}");

		var enemy = _enemyScene.Instantiate<Enemy>();
		enemy.Initialize(bastion, _gridManager);
		enemy.Position = _entities.ToLocal(_gridManager.CellToWorld(cell));
		_entities.AddChild(enemy);
	}

	private bool TryGetSpawnCell(out Vector2I cell)
	{
		var bounds = _gridManager.Bounds;

		for (var attempt = 0; attempt < 10; attempt++)
		{
			var x = _rng.RandiRange(bounds.Position.X, bounds.End.X - 1);
			var y = _rng.RandiRange(bounds.Position.Y, bounds.End.Y - 1);

			var top = _rng.Randf() < 0.5f;
			var left = _rng.Randf() < 0.5f;

			cell =
				_rng.Randf() < 0.5f
					? new Vector2I(x, top ? bounds.Position.Y : bounds.End.Y - 1)
					: new Vector2I(left ? bounds.Position.X : bounds.End.X - 1, y);

			if (_gridManager.IsFree(cell))
			{
				return true;
			}
		}

		cell = default;
		return false;
	}
}
