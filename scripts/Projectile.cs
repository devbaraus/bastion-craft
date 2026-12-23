namespace BastionCraft.scripts;

public partial class Projectile : Area2D
{
	[Export]
	private float _speed = 120f;

	[Export]
	private float _lifetime = 5f;

	[Export]
	private Vector2 _aimOffset = new(0, -8);

	private Node2D? _target;
	private int _damage;
	private Vector2 _direction = Vector2.Right;

	public void Launch(Node2D target, int damage)
	{
		_target = target;
		_damage = damage;
	}

	public override void _Ready()
	{
		AreaEntered += OnAreaEntered;
	}

	public override void _PhysicsProcess(double delta)
	{
		_lifetime -= (float)delta;
		if (_lifetime <= 0)
		{
			QueueFree();
			return;
		}

		if (IsInstanceValid(_target))
		{
			_direction = GlobalPosition.DirectionTo(_target.GlobalPosition + _aimOffset);
		}

		GlobalPosition += _direction * _speed * (float)delta;
		Rotation = _direction.Angle();
	}

	private void OnAreaEntered(Area2D area)
	{
		if (area is not HurtboxComponent hurtbox)
		{
			return;
		}

		hurtbox.TakeHit(_damage);
		QueueFree();
	}
}
