using System;
using System.Collections.Generic;
using System.Linq;

namespace BastionCraft.scripts;

public class StorageContainer
{
	private readonly Dictionary<ItemResource, int> _items = new();

	public StorageContainer(int capacity)
	{
		Capacity = capacity;
	}

	public event ItemsChangedEventHandler Changed;

	public int Capacity { get; }
	public int UsedSpace => _items.Values.Sum();
	public int FreeSpace => Capacity - UsedSpace;
	public bool IsFull => FreeSpace <= 0;
	public IReadOnlyDictionary<ItemResource, int> Items => _items;

	public int GetCount(ItemResource item) => _items.GetValueOrDefault(item);

	public bool HasItems(IEnumerable<KeyValuePair<ItemResource, int>> items) =>
		items.All(pair => GetCount(pair.Key) >= pair.Value);


	// Devolve quanto coube de fato.
	public int Add(ItemResource item, int amount)
	{
		var added = Math.Min(amount, FreeSpace);
		if (added <= 0)
		{
			return 0;
		}

		_items[item] = GetCount(item) + added;
		Changed?.Invoke();
		return added;
	}

	public bool TryRemove(ItemResource item, int amount)
	{
		if (amount <= 0 || GetCount(item) < amount)
		{
			return false;
		}

		_items[item] -= amount;
		if (_items[item] == 0)
		{
			_items.Remove(item);
		}

		Changed?.Invoke();
		return true;
	}

	public bool TryRemoveAll(IEnumerable<KeyValuePair<ItemResource, int>> items)
	{
		if (!HasItems(items))
		{
			return false;
		}

		foreach (var (item, amount) in items)
		{
			_items[item] -= amount;
			if (_items[item] == 0)
			{
				_items.Remove(item);
			}
		}

		Changed?.Invoke();
		return true;
	}
}
