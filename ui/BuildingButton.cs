using BastionCraft.scripts;
using Godot;

namespace BastionCraft.ui;

public partial class BuildingButton : Button
{
	[Export] private TextureRect _icon;
	[Export] private Label _name;
	[Export] private HBoxContainer _costList;
	[Export] private PackedScene _slotScene;

	public BuildingData Data { get; private set; }

	public void Setup(BuildingData data)
	{
		Data = data;
		_icon.Texture = data.Icon;
		_name.Text = data.DisplayName;

		foreach (var (item, amount) in data.Cost)
		{
			var slot = _slotScene.Instantiate<ItemSlot>();
			_costList.AddChild(slot);
			slot.SetContent(item.Icon, amount);
		}
	}

	public void Refresh(StorageComponent storage)
	{
		Disabled = !storage.HasItems(Data.Cost);
		Modulate = Disabled ? new Color(1, 1, 1, 0.5f) : Colors.White;
	}
}
