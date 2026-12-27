using BastionCraft.systems;

namespace BastionCraft.scripts;

public partial class Enemy : CharacterBody2D
{
	public const string Group = "enemies";

	[Export]
	private Timer _attackTimer;

	[Export]
	private int _damage = 1;

	[Export]
	private float _repathInverval = 1f;

	[Export]
	private float _arriveDistance = 2f;
	private GridManager _gridManager;
	private Vector2[] _path = [];
	private int _pathIndex;
	private double _repathCooldown;

	[Export]
	private float _speed = 20f;

	[Export]
	private AnimatedSprite2D _sprite;

	private Bastion? _target;
	private bool _touchingTarget;

	[Export]
	public HealthComponent Health { get; private set; }

	public void Initialize(Bastion target, GridManager gridManager)
	{
		_target = target;
		_gridManager = gridManager;
	}

	public override void _Ready()
	{
		AddToGroup(Group);
		_attackTimer.Timeout += OnAttachTimeout;
		Health.Died += QueueFree;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (!IsInstanceValid(_target))
		{
			Velocity = Vector2.Zero;
			return;
		}

		_repathCooldown -= delta;
		if (_repathCooldown <= 0)
		{
			_repathCooldown = _repathInverval;
			UpdatePath();
		}

		Velocity = GlobalPosition.DirectionTo(GetNextPoint()) * _speed;
		MoveAndSlide();

		_touchingTarget = false;
		for (var i = 0; i < GetSlideCollisionCount(); i++)
			if (GetSlideCollision(i).GetCollider() == _target)
			{
				_touchingTarget = true;
				break;
			}

		if (Velocity.X != 0)
			_sprite.FlipH = Velocity.X < 0;
	}

	private void UpdatePath()
	{
		var cells = _gridManager.FindPathToArea(
			_gridManager.WorldToCell(GlobalPosition),
			_target.Area
		);

		_path = new Vector2[cells.Length];
		for (var i = 0; i < cells.Length; i++)
		{
			_path[i] = _gridManager.CellToWorld(cells[i]);
		}

		_pathIndex = 1;
	}

	private Vector2 GetNextPoint()
	{
		while (
			_pathIndex < _path.Length
			&& GlobalPosition.DistanceTo(_path[_pathIndex]) < _arriveDistance
		)
		{
			_pathIndex++;
		}
		return _pathIndex < _path.Length ? _path[_pathIndex] : _target.GlobalPosition;
	}

	private void OnAttachTimeout()
	{
		if (_touchingTarget && IsInstanceValid(_target))
			_target.Health.Damage(_damage);
	}

	public override void _Process(double delta) => QueueRedraw();

	public override void _Draw()
	{
		for (var i = _pathIndex; i < _path.Length; i++)
		{
			DrawCircle(ToLocal(_path[i]), 1.5f, Colors.Red);
		}
	}
}
