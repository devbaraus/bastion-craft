using BastionCraft.systems;

namespace BastionCraft.scripts;

public partial class Player : CharacterBody2D
{
	private const float TileSize = 16f;
	private static readonly StringName MoveLeft = "move_left";
	private static readonly StringName MoveRight = "move_right";
	private static readonly StringName MoveUp = "move_up";
	private static readonly StringName MoveDown = "move_down";

	private static readonly StringName PrimaryAction = "primary_action";

	[Export]
	private float _reachDistance = 20f;
	private Vector2 _facing = Vector2.Right;

	[Export]
	private ProgressManager _progressManager;

	[Export]
	private BuildManager _buildManager;

	[Export]
	private GridManager _gridManager;

	[Export]
	private CellHighlight _cellHighlight;

	[Export]
	private FarmManager _farmManager;

	[Export]
	private CropData _selectedCrop;

	[Export]
	private int _harvestDamage = 1;

	[Export]
	private float _speed = 60f;

	[Export]
	private AnimatedSprite2D _characterSprite2D;

	[Export]
	private AnimatedSprite2D _toolSprite2D;

	[Export]
	private RayCast2D _raycast;

	[Export]
	private int _impactFrame = 3;

	[Export]
	private float _toolAnimationSpeed = 2f;

	[Export]
	private int _buildPower = 1;
	private Building? _targetBuilding;

	public Vector2I CurrentCell => _gridManager.WorldToCell(GlobalPosition);

	public event ToolChangedEventHandler ToolChanged;

	public Tool CurrentTool { get; private set; }

	private bool _isUsingTool;
	private bool _actionHeld;
	private Tool _heldTool;
	private Vector2I _targetCell;
	private Harvestable? _targetHarvestable;

	public StorageComponent Backpack { get; private set; }

	[Export]
	public int BackpackCapacity = 50;

	public override void _Ready()
	{
		Backpack = new StorageComponent(BackpackCapacity);

		_toolSprite2D.Visible = false;
		_toolSprite2D.FrameChanged += OnToolFrameChanged;
		_toolSprite2D.AnimationFinished += OnToolAnimationFinished;
	}

	private void SelectTool(Tool tool)
	{
		if (CurrentTool == tool)
		{
			return;
		}

		CurrentTool = tool;
		ToolChanged?.Invoke(tool);
	}

	private void ApplyTool()
	{
		switch (CurrentTool)
		{
			case Tool.Axe or Tool.Pickaxe when IsInstanceValid(_targetHarvestable):
				_targetHarvestable.TakeHit(CurrentTool, _harvestDamage);
				break;
			case Tool.Hoe:
				_farmManager.TryTill(_targetCell);
				break;
			case Tool.Water:
				_farmManager.TryWater(_targetCell);
				break;
			case Tool.Seeds:
				_farmManager.TryPlant(_targetCell, _selectedCrop);
				break;
			case Tool.Hammer when IsInstanceValid(_targetBuilding):
				_targetBuilding.AddWork(_buildPower);
				break;
			case Tool.Scythe:
				_farmManager.TryHarvest(_targetCell);
				break;
		}
	}

	private void UseTool()
	{
		if (_isUsingTool)
		{
			return;
		}

		var animation = GetToolAnimation(CurrentTool);
		if (animation == null)
		{
			ApplyTool();
			return;
		}

		_isUsingTool = true;
		_toolSprite2D.FlipH = _characterSprite2D.FlipH;
		_toolSprite2D.Visible = true;

		_toolSprite2D.SpeedScale = _toolAnimationSpeed;
		_toolSprite2D.Play(animation);
		_toolSprite2D.Frame = 0;

		_characterSprite2D.SpeedScale = _toolAnimationSpeed;
		_characterSprite2D.Play(animation);
		_characterSprite2D.Frame = 0;
	}

	private static string? GetToolAnimation(Tool tool) =>
		tool switch
		{
			Tool.Axe => "axe",
			Tool.Pickaxe => "pickaxe",
			Tool.Hoe => "hoe",
			Tool.Scythe => "scythe",
			Tool.Water => "water",
			Tool.Hammer => "hammer",
			Tool.Seeds => "seed",
			_ => null,
		};

	private void OnToolFrameChanged()
	{
		if (_isUsingTool && _toolSprite2D.Frame == _impactFrame)
		{
			ApplyTool();
		}
	}

	private void OnToolAnimationFinished()
	{
		_isUsingTool = false;
		_toolSprite2D.Visible = false;

		if (!_actionHeld || !Input.IsActionPressed(PrimaryAction))
		{
			_actionHeld = false;
			return;
		}

		UpdateTarget();
		if (CurrentTool == _heldTool)
		{
			UseTool();
		}
		else
		{
			_actionHeld = false;
		}
	}

	private void UpdateTarget()
	{
		_raycast.ForceRaycastUpdate();
		var collider = _raycast.GetCollider();
		_targetHarvestable = collider as Harvestable;
		_targetBuilding = collider is Building { IsConstructed: false } site ? site : null;

		var targetPosition = _targetHarvestable?.GlobalPosition
			?? _raycast.GlobalPosition + _facing * TileSize;

		_targetCell = _gridManager.WorldToCell(targetPosition);

		if (_buildManager.IsBuilding)
		{
			_buildManager.UpdatePreview(_targetCell, CurrentCell, Backpack);
			return;
		}

		if (_targetBuilding != null)
		{
			var area = _targetBuilding.Area;
			_cellHighlight.ShowArea(
				_gridManager.CellToWorld(area.Position),
				area.Size,
				Colors.White
			);
			_cellHighlight.Visible = true;
			SelectTool(Tool.Hammer);
			return;
		}

		_cellHighlight.ShowArea(_gridManager.CellToWorld(_targetCell), Vector2I.One, Colors.White);
		_cellHighlight.Visible = _gridManager.IsInside(_targetCell);
		SelectTool(_targetHarvestable?.RequiredTool ?? _farmManager.GetToolFor(_targetCell));
	}

	public override void _PhysicsProcess(double delta)
	{
		if (_isUsingTool)
		{
			Velocity = Vector2.Zero;
			return;
		}

		Vector2 direction = Input.GetVector(MoveLeft, MoveRight, MoveUp, MoveDown);

		if (direction != Vector2.Zero)
		{
			_facing = direction.Normalized();
			_raycast.TargetPosition = _facing * _reachDistance;
		}

		Velocity = direction * _speed;
		MoveAndSlide();
		UpdateTarget();
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (!@event.IsActionPressed(PrimaryAction))
		{
			return;
		}

		if (_buildManager.IsBuilding)
		{
			_buildManager.TryPlace(_targetCell, CurrentCell, Backpack);
			return;
		}

		_actionHeld = true;
		_heldTool = CurrentTool;
		UseTool();
	}

	public override void _Process(double delta)
	{
		if (_isUsingTool)
		{
			return;
		}

		var flip = _characterSprite2D.FlipH;
		var animation = _characterSprite2D.Animation;

		if (Velocity.X != 0)
		{
			flip = Velocity.X < 0;
		}

		if (Velocity != Vector2.Zero)
		{
			animation = "walk";
		}
		else
		{
			animation = "idle";
		}

		_characterSprite2D.FlipH = flip;
		_characterSprite2D.SpeedScale = 1f;
		_characterSprite2D.Play(animation);
	}

	public bool TryCollect(ItemResource item)
	{
		if (Backpack.Add(item, 1) == 0)
		{
			return false;
		}

		_progressManager.AddExperience(item.ExperiencePoints);
		return true;
	}
}
