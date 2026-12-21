using System.Collections.Generic;
using BastionCraft.scripts;
using Godot;

namespace BastionCraft.systems;

public partial class FarmManager : Node2D
{
	private const int SoilTerrainSet = 0;
	private const int DryTerrain = 0;
	private const int WateredTerrain = 1;
	private const int NoTerrain = -1;


	[Export] private GridManager _gridManager;
	[Export] private TileMapLayer _soilLayer;
	[Export] private TileMapLayer _waterLayer;
	[Export] private Node2D _entities;
	[Export] private PackedScene _cropScene;

	private readonly HashSet<Vector2I> _tilledCells = new();

	public Tool GetToolFor(Vector2I cell)
	{
		if (CanHarvest(cell))
		{
			return Tool.Scythe;
		}

		if (CanPlant(cell))
		{
			return Tool.Seeds;
		}

		if (CanWater(cell))
		{
			return Tool.Water;
		}

		return CanTill(cell) ? Tool.Hoe : Tool.Hand;
	}

	public bool CanTill(Vector2I cell) =>
		_gridManager.IsFree(cell)
		&& !_tilledCells.Contains(cell)
		&& _gridManager.GetTerrain(cell) != TerrainType.Sand;

	public bool CanWater(Vector2I cell) =>
		_gridManager.GetOccupant(cell) is Crop { IsWatered: false, IsMature: false };

	public bool CanPlant(Vector2I cell) =>
		_tilledCells.Contains(cell) && _gridManager.IsFree(cell);

	public bool CanHarvest(Vector2I cell) =>
		_gridManager.GetOccupant(cell) is Crop { IsMature: true };

	public bool TryTill(Vector2I cell)
	{
		if (!CanTill(cell))
		{
			return false;
		}

		_tilledCells.Add(cell);
		_soilLayer.SetCellsTerrainConnect([cell], SoilTerrainSet, DryTerrain);
		return true;
	}

	public bool TryWater(Vector2I cell)
	{
		if (!CanWater(cell))
		{
			return false;
		}

		((Crop)_gridManager.GetOccupant(cell)).Water();
		_waterLayer.SetCellsTerrainConnect([cell], SoilTerrainSet, WateredTerrain);
		return true;
	}

	public bool TryPlant(Vector2I cell, CropData data)
	{
		if (!CanPlant(cell))
		{
			return false;
		}

		var crop = _cropScene.Instantiate<Crop>();
		crop.Initialize(data);
		_gridManager.TryOccupy(cell, crop);
		crop.Position = _entities.ToLocal(_gridManager.CellToWorld(cell));
		_entities.AddChild(crop);
		return true;
	}

	public bool TryHarvest(Vector2I cell)
	{
		if (!CanHarvest(cell))
		{
			return false;
		}

		((Crop)_gridManager.GetOccupant(cell)).Harvest();
		_waterLayer.SetCellsTerrainConnect([cell], SoilTerrainSet, DryTerrain);
		return true;
	}
}
