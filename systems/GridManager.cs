using System.Collections.Generic;
using Godot;

namespace BastionCraft.systems;

public partial class GridManager: Node2D
{
	private const int GroundSourceId = 0;
	[Export] private TileMapLayer _groundLayer;
	[Export] private FastNoiseLite _noise;
	[Export] private Vector2I _mapSize = new(64, 36);
	private readonly Dictionary<Vector2I, Node2D> _occupants = new();
	private TerrainType[,] _terrain;
	private Rect2I _bounds;
	public Rect2I Bounds => _bounds;
	public Node2D GetOccupant(Vector2I cell) => _occupants.GetValueOrDefault(cell);

	public override void _Ready()
	{
		_bounds = new Rect2I(-_mapSize / 2, _mapSize);
		_terrain = MapGenerator.Generate(_bounds, _noise);
		DrawGround();
	}

	public bool IsFree(Vector2I cell) => IsInside(cell) && !_occupants.ContainsKey(cell);

	public bool TryOccupy(Vector2I cell, Node2D occupant)
	{
		if (!IsFree(cell))
		{
			return false;
		}

		_occupants.Add(cell, occupant);
		occupant.TreeExiting += () => _occupants.Remove(cell);
		return true;
	}

	public bool IsInside(Vector2I cell) => _bounds.HasPoint(cell);

	public TerrainType GetTerrain(Vector2I cell)
	{
		var index = cell - _bounds.Position;
		return _terrain[index.X, index.Y];
	}

	public Vector2I WorldToCell(Vector2 globalPosition) =>
		_groundLayer.LocalToMap(_groundLayer.ToLocal(globalPosition));

	public Vector2 CellToWorld(Vector2I cell) =>
		_groundLayer.ToGlobal(_groundLayer.MapToLocal(cell));

	private void DrawGround()
	{
		_groundLayer.Clear();

		for (var x = _bounds.Position.X; x < _bounds.End.X; x++)
		{
			for (var y = _bounds.Position.Y; y < _bounds.End.Y; y++)
			{
				var cell = new Vector2I(x, y);
				_groundLayer.SetCell(cell, GroundSourceId, GetAtlasCoords(GetTerrain(cell)));
			}
		}
	}

	private static Vector2I GetAtlasCoords(TerrainType terrain) =>
		terrain switch
		{
			TerrainType.Sand => new Vector2I(21, 7),
			TerrainType.DarkGrass => new Vector2I(21, 10),
			_ => new Vector2I(26, 7),
		};
}
