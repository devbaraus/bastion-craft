using Godot;

namespace BastionCraft.scripts;

public partial class Crop: Node2D
{
	private const float HalfTile = 8f;

	[Export] private Sprite2D _sprite;
	[Export] private PackedScene _dropScene;

	private CropData _data;
	private double _elapsed;

	public bool IsWatered { get; private set; }
	public bool IsMature => _elapsed >= _data.Seconds;

	public int Stage
	{
		get
		{
			var last = _data.StageTextures.Length - 1;
			return Mathf.Clamp((int)(_elapsed / _data.Seconds * last), 0, last);
		}
	}

	// Chame antes de AddChild.
	public void Initialize(CropData data) => _data = data;

	public override void _Ready() => ShowStage();

	public override void _Process(double delta)
	{
		if (IsMature)
		{
			SetProcess(false);
			return;
		}

		if (!IsWatered)
		{
			return;
		}

		_elapsed += delta;
		ShowStage();
	}

	public void Harvest()
	{
		ItemDrop.Spawn(
			_dropScene, GetParent(), _data.HarvestItem, _data.HarvestAmount, GlobalPosition);
		QueueFree();
	}

	public void Water()
	{
		IsWatered = true;
	}

	private void ShowStage()
	{
		Texture2D texture = _data.StageTextures[Stage];
		_sprite.Texture = texture;

		// Apoia a imagem na base da célula, qualquer que seja a altura.
		// _sprite.Offset = new Vector2(0, HalfTile - texture.GetHeight() / 2f);
	}

}
