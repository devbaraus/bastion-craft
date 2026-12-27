using System.Collections.Generic;
using Godot;

namespace BastionCraft.systems;

public partial class GridManager : Node2D
{
	private const int GroundSourceId = 0;

	[Export]
	private TileMapLayer _groundLayer;

	[Export]
	private FastNoiseLite _noise;

	[Export]
	private Vector2I _mapSize = new(64, 36);
	private readonly Dictionary<Vector2I, Node2D> _occupants = new();
	private TerrainType[,] _terrain;
	private Rect2I _bounds;
	public Rect2I Bounds => _bounds;

	public Node2D GetOccupant(Vector2I cell) => _occupants.GetValueOrDefault(cell);

	private readonly AStarGrid2D _astar = new();

	public override void _Ready()
	{
		_bounds = new Rect2I(-_mapSize / 2, _mapSize);
		_terrain = MapGenerator.Generate(_bounds, _noise);
		_astar.Region = _bounds;
		_astar.DiagonalMode = AStarGrid2D.DiagonalModeEnum.OnlyIfNoObstacles;
		_astar.Update();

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

		var blocks = occupant is PhysicsBody2D;
		if (blocks)
		{
			_astar.SetPointSolid(cell);
		}

		occupant.TreeExiting += () =>
		{
			_occupants.Remove(cell);
			if (blocks)
			{
				_astar.SetPointSolid(cell, false);
			}
		};
		return true;
	}

	public bool IsInside(Vector2I cell) => _bounds.HasPoint(cell);

	public bool IsWalkable(Vector2I cell) => IsInside(cell) && !_astar.IsPointSolid(cell);

	public TerrainType GetTerrain(Vector2I cell)
	{
		var index = cell - _bounds.Position;
		return _terrain[index.X, index.Y];
	}

	public Vector2I[] FindPathToArea(Vector2I from, Rect2I area)
	{
		if (!IsWalkable(from) || !TryGetClosestCellAround(area, from, out var goal))
		{
			return [];
		}

		return [.. _astar.GetIdPath(from, goal, true)];
	}

	private bool TryGetClosestCellAround(Rect2I area, Vector2I from, out Vector2I closest)
	{
		var ring = area.Grow(1);
		var bestDistance = int.MaxValue;
		closest = default;

		for (var x = ring.Position.X; x < ring.End.X; x++)
		{
			for (var y = ring.Position.Y; y < ring.End.Y; y++)
			{
				var cell = new Vector2I(x, y);
				if (area.HasPoint(cell) || !IsWalkable(cell))
				{
					continue;
				}

				var distance = (cell - from).LengthSquared();
				if (distance < bestDistance)
				{
					bestDistance = distance;
					closest = cell;
				}
			}
		}

		return bestDistance != int.MaxValue;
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

	public bool IsAreaFree(Rect2I area)
	{
		for (var x = area.Position.X; x < area.End.X; x++)
		{
			for (var y = area.Position.Y; y < area.End.Y; y++)
			{
				if (!IsFree(new Vector2I(x, y)))
				{
					return false;
				}
			}
		}

		return true;
	}

	public bool TryOccupyArea(Rect2I area, Node2D occupant)
	{
		if (!IsAreaFree(area))
		{
			return false;
		}

		for (var x = area.Position.X; x < area.End.X; x++)
		{
			for (var y = area.Position.Y; y < area.End.Y; y++)
			{
				TryOccupy(new Vector2I(x, y), occupant);
			}
		}

		return true;
	}

	// Ponto do mundo no meio da borda de baixo da área: a origem do prédio.
	public Vector2 GetAreaBottomCenter(Rect2I area)
	{
		Vector2 tileSize = _groundLayer.TileSet.TileSize;
		var topLeft = CellToWorld(area.Position) - tileSize / 2;
		return topLeft + new Vector2(area.Size.X * tileSize.X / 2, area.Size.Y * tileSize.Y);
	}
}
