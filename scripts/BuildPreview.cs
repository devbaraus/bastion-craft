using Godot;

namespace BastionCraft.scripts;

public partial class BuildPreview: Node2D
{
	[Export] private Color _validColor = new(0.6f, 1f, 0.6f, 0.6f);
	[Export] private Color _invalidColor = new(1f, 0.4f, 0.4f, 0.6f);

	private BuildingData _data;
	private Sprite2D _ghost;

	// position é a origem do prédio (meio da base da pegada).
	public void ShowBuilding(BuildingData data, Vector2 position, bool canPlace)
	{
		if (data != _data)
		{
			SetGhost(data);
		}

		GlobalPosition = position;
		Modulate = canPlace ? _validColor : _invalidColor;
		Visible = true;
	}

	// Copia só o Sprite2D da cena; o prédio nunca entra na árvore, então
	// _Ready e a colisão não rodam.
	private void SetGhost(BuildingData data)
	{
		_ghost?.QueueFree();
		_data = data;

		var building = data.Scene.Instantiate<Building>();
		_ghost = (Sprite2D)building.Sprite.Duplicate();
		building.Free();
		AddChild(_ghost);
	}

}
