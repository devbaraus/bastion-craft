using System.Collections.Generic;
using Godot;

namespace BastionCraft.scripts;

public partial class VillagerHouse : Building
{
	[Export]
	private PackedScene _villagerScene;

	[Export]
	private int _capacity = 1;
	private readonly List<Villager> _residents = new();
	public IReadOnlyList<Villager> Residents => _residents;

	protected override void OnBuilt()
	{
		for (var i = 0; i < _capacity; i++)
		{
			SpawnVillager();
		}
	}

	private void SpawnVillager()
	{
		var villager = _villagerScene.Instantiate<Villager>();
		villager.Initialize(this);
		villager.Position = GetParent<Node2D>().ToLocal(EntrancePosition);
		GetParent().AddChild(villager);
		_residents.Add(villager);
	}
}
