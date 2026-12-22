using BastionCraft.scripts;
using Godot;

namespace BastionCraft.systems;

public partial class BuildManager: Node
{
	private static readonly StringName ToggleBuild = "toggle_build";

	[Export] private GridManager _gridManager;
	[Export] private Node2D _entities;
	[Export] private BuildingData _selected;
	[Export] private CellHighlight _cellHighlight;
	[Export] private BuildPreview _preview;

	private bool _isBuilding;

	public bool IsBuilding
	{
		get => _isBuilding;
		private set
		{
			_isBuilding = value;

			if (!value)
			{
				_preview.Hide();
			}
		}
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event.IsActionPressed(ToggleBuild))
		{
			IsBuilding = !IsBuilding && _selected != null;
		}
	}

	public bool CanAfford(StorageContainer storage) => storage.HasItems(_selected.Cost);


	public void UpdatePreview(Vector2I anchor, Vector2I blockedCell, StorageContainer storage)
	{
		var area = GetFootprint(anchor);
		var canPlace = CanPlace(area, blockedCell);
		var canAfford = CanAfford(storage);
		var color = !canPlace ? Colors.Red : !canAfford ? Colors.Orange : Colors.LimeGreen;

		_cellHighlight.ShowArea(_gridManager.CellToWorld(area.Position), area.Size, color);
		_preview.ShowBuilding(_selected, _gridManager.GetAreaBottomCenter(area), canPlace && canAfford);
	}

	// A célula mirada é o meio da base; o prédio cresce para cima e para os lados.
	public Rect2I GetFootprint(Vector2I anchor)
	{
		var size = _selected.Size;
		return new Rect2I(anchor - new Vector2I(size.X / 2, size.Y - 1), size);
	}

	// blockedCell é a célula do construtor, para não construir em cima dele.
	public bool CanPlace(Rect2I area, Vector2I blockedCell) =>
		!area.HasPoint(blockedCell) && _gridManager.IsAreaFree(area);

	public bool TryPlace(Vector2I anchor, Vector2I blockedCell, StorageContainer storage)
	{
		var area = GetFootprint(anchor);

		if (!CanPlace(area, blockedCell) || !storage.TryRemoveAll(_selected.Cost))
		{
			return false;
		}

		var building = _selected.Scene.Instantiate<Building>();
		building.Initialize(_selected, area, _gridManager);
		_gridManager.TryOccupyArea(area, building);
		building.Position = _entities.ToLocal(_gridManager.GetAreaBottomCenter(area));
		_entities.AddChild(building);
		building.OnBuilt();
		IsBuilding = false;
		return true;
	}

}
