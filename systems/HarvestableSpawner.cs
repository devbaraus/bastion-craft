using System;
using BastionCraft.scripts;
using Godot;

namespace BastionCraft.systems;

public partial class HarvestableSpawner: Node
{
	[Export] private GridManager _gridManager;
	[Export] private Node2D _entities;
	[Export] private PackedScene[] _treeScenes;
	[Export] private PackedScene[] _rockScenes;

	private Random _random;

	[Export] private int _seed = 42;
	[Export] private int _clearRadius = 4;

	[Export(PropertyHint.Range, "0,1,0.01")]
	private float _forestTreeChance = 0.2f;
	[Export(PropertyHint.Range, "0,1,0.01")]
	private float _grassTreeChance = 0.2f;
	[Export(PropertyHint.Range, "0,1,0.01")]
	private float _rockChance = 0.2f;

	public override void _Ready()
	{
		_random = new Random(_seed);
		var bounds = _gridManager.Bounds;

		for (var x = bounds.Position.X; x < bounds.End.X; x++)
		{
			for (var y = bounds.Position.Y; y < bounds.End.Y; y++)
			{
				var cell = new Vector2I(x, y);
				var scene = PickScene(_gridManager.GetTerrain(cell), _random.NextSingle());

				if (scene != null && cell.Length() > _clearRadius)
				{
					Spawn(scene, cell);
				}
			}
		}

	}
	private PackedScene PickScene(TerrainType terrain, float roll) =>
		terrain switch
		{
			TerrainType.DarkGrass when roll < _forestTreeChance => _treeScenes[_random.Next(_treeScenes.Length)],
			TerrainType.Grass when roll < _grassTreeChance => _treeScenes[_random.Next(_treeScenes.Length)],
			TerrainType.Grass or TerrainType.Sand when roll > 1f - _rockChance => _rockScenes[_random.Next(_rockScenes.Length)],
			_ => null,
		};

	private void Spawn(PackedScene scene, Vector2I cell)
	{
		var harvestable = scene.Instantiate<Harvestable>();

		if (!_gridManager.TryOccupy(cell, harvestable))
		{
			harvestable.Free();
			return;
		}

		harvestable.Position = _entities.ToLocal(_gridManager.CellToWorld(cell));
		_entities.AddChild(harvestable);
	}
}
