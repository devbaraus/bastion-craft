namespace BastionCraft.scripts;

public partial class Enemy : CharacterBody2D
{
	public const string Group = "enemies";
	[Export] private Timer _attackTimer;
	[Export] private int _damage = 1;

	[Export] private float _speed = 20f;
	[Export] private AnimatedSprite2D _sprite;

	private Bastion? _target;
	private bool _touchingTarget;
	[Export] public HealthComponent Health { get; private set; }

	public void Initialize(Bastion target)
	{
		_target = target;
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

		Velocity = GlobalPosition.DirectionTo(_target.GlobalPosition) * _speed;
		MoveAndSlide();

		_touchingTarget = false;
		for (var i = 0; i < GetSlideCollisionCount(); i++)
			if (GetSlideCollision(i).GetCollider() == _target)
			{
				_touchingTarget = true;
				break;
			}

		if (Velocity.X != 0) _sprite.FlipH = Velocity.X < 0;
	}

	private void OnAttachTimeout()
	{
		if (_touchingTarget && IsInstanceValid(_target)) _target.Health.Damage(_damage);
	}
}
