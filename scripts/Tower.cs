namespace BastionCraft.scripts;

public partial class Tower : Building
{
	[Export]
	private Area2D _range;

	[Export]
	private Timer _fireTimer;

	[Export]
	private Marker2D _muzzle;

	[Export]
	private PackedScene _projectileScene;

	[Export]
	private int _damage = 5;

	public override void _Ready()
	{
		_fireTimer.Timeout += OnFireTimeout;
	}

	private void OnFireTimeout()
	{
		if (!IsConstructed)
		{
			return;
		}

		var target = FindClosestEnemy();

		if (target == null)
		{
			return;
		}

		var projectile = _projectileScene.Instantiate<Projectile>();
		projectile.Launch(target, _damage);
		GetParent().AddChild(projectile);
		projectile.GlobalPosition = _muzzle.GlobalPosition;
		projectile.ResetPhysicsInterpolation();
	}

	private Enemy? FindClosestEnemy()
	{
		Enemy? closest = null;
		var bestDistance = float.MaxValue;

		foreach (var body in _range.GetOverlappingBodies())
		{
			if (body is not Enemy enemy)
			{
				continue;
			}

			var distance = GlobalPosition.DistanceSquaredTo(enemy.GlobalPosition);
			if (distance < bestDistance)
			{
				bestDistance = distance;
				closest = enemy;
			}
		}

		return closest;
	}
}
