using Godot;

namespace BastionCraft.scripts;

public partial class ItemDrop : Area2D
{
	private const float PopDuration = 0.2f;

	[Export] private Sprite2D _sprite;
	[Export] private float _flySpeed = 140f;
	[Export] private float _collectDistance = 6f;

	private ItemResource _item;
	private Player _target;
	private bool _canCollect;

	// Cria um drop por unidade.
	public static void Spawn(
		PackedScene scene, Node parent, ItemResource item, int amount, Vector2 globalPosition)
	{
		for (var i = 0; i < amount; i++)
		{
			var drop = scene.Instantiate<ItemDrop>();
			drop._item = item;
			parent.AddChild(drop);
			drop.GlobalPosition = globalPosition;
			drop.PlayPop();
		}
	}

	public override void _Ready()
	{
		_sprite.Texture = _item.Icon;
		BodyEntered += OnBodyEntered;
		BodyExited += OnBodyExited;
	}

	public override void _Process(double delta)
	{
		if (!_canCollect || _target == null || _target.Backpack.IsFull)
		{
			return;
		}

		var targetPosition = _target.GlobalPosition;
		GlobalPosition = GlobalPosition.MoveToward(targetPosition, _flySpeed * (float)delta);

		if (GlobalPosition.DistanceTo(targetPosition) <= _collectDistance
		    && _target.Backpack.Add(_item, 1) > 0)
		{
			QueueFree();
		}
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body is Player player)
		{
			_target = player;
		}
	}

	private void OnBodyExited(Node2D body)
	{
		if (body == _target)
		{
			_target = null;
		}
	}

	// Pula para um ponto próximo e só então pode ser coletado.
	private void PlayPop()
	{
		var direction = Vector2.Right.Rotated(GD.Randf() * Mathf.Tau);
		var landing = GlobalPosition + direction * (float)GD.RandRange(6.0, 12.0);

		var move = CreateTween();
		move.TweenProperty(this, "global_position", landing, PopDuration);
		move.TweenCallback(Callable.From(() => _canCollect = true));

		var arc = CreateTween();
		arc.TweenProperty(_sprite, "position:y", -10f, PopDuration / 2);
		arc.TweenProperty(_sprite, "position:y", 0f, PopDuration / 2);
	}
}
