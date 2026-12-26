using BastionCraft.scripts;

namespace BastionCraft.systems;

public partial class BuildManager : Node
{
	private BuildingData _selected;

	[Export]
	private GridManager _gridManager;

	[Export]
	private Node2D _entities;

	[Export]
	private CellHighlight _cellHighlight;

	[Export]
	private BuildPreview _preview;

	[Export]
	private BuildingData[] _buildings = [];

	public IReadOnlyList<BuildingData> Buildings => _buildings;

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

	public void StartPlacing(BuildingData selected)
	{
		_selected = selected;
		IsBuilding = true;
	}

	public void CancelPlacing() => IsBuilding = false;

	public bool CanAfford(StorageComponent storage) => storage.HasItems(_selected.Cost);

	public void UpdatePreview(Vector2I anchor, Vector2I blockedCell, StorageComponent storage)
	{
		var area = GetFootprint(_selected.Size, anchor);
		var canPlace = CanPlace(area, blockedCell);
		var canAfford = CanAfford(storage);
		var color =
			!canPlace ? Colors.Red
			: !canAfford ? Colors.Orange
			: Colors.LimeGreen;

		_cellHighlight.ShowArea(_gridManager.CellToWorld(area.Position), area.Size, color);
		_preview.ShowBuilding(
			_selected,
			_gridManager.GetAreaBottomCenter(area),
			canPlace && canAfford
		);
	}

	// A célula mirada é o meio da base; o prédio cresce para cima e para os lados.
	public static Rect2I GetFootprint(Vector2I size, Vector2I anchor)
	{
		return new Rect2I(anchor - new Vector2I(size.X / 2, size.Y - 1), size);
	}

	// blockedCell é a célula do construtor, para não construir em cima dele.
	public bool CanPlace(Rect2I area, Vector2I blockedCell) =>
		!area.HasPoint(blockedCell) && _gridManager.IsAreaFree(area);

	public bool TryPlace(Vector2I anchor, Vector2I blockedCell, StorageComponent storage)
	{
		var area = GetFootprint(_selected.Size, anchor);

		if (!CanPlace(area, blockedCell) || !storage.TryRemoveAll(_selected.Cost))
		{
			return false;
		}

		var building = Place(_selected, area);
		building?.StartConstruction();
		IsBuilding = false;
		return true;
	}

	public Building? Place(BuildingData data, Rect2I area)
	{
		if (!_gridManager.IsAreaFree(area))
		{
			return null;
		}

		var building = data.Scene.Instantiate<Building>();
		building.Initialize(data, area, _gridManager);
		_gridManager.TryOccupyArea(area, building);
		building.Position = _entities.ToLocal(_gridManager.GetAreaBottomCenter(area));
		_entities.AddChild(building);
		return building;
	}
}
