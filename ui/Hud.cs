using BastionCraft.scripts;
using BastionCraft.systems;
using Godot;

namespace BastionCraft.ui;

public partial class Hud : Control
{
	[Export]
	private Player _player;

	[Export]
	private PackedScene _slotScene;

	[Export]
	private ItemSlot _toolSlot;

	[Export]
	private HBoxContainer _backpackBar;

	[Export]
	private Label _capacityLabel;

	[Export]
	private ProgressManager _progressManager;

	[Export]
	private TextureProgressBar _experienceBar;

	[Export]
	private Label _levelLabel;

	[ExportGroup("Tool Icons")]
	[Export]
	private Texture2D _axeIcon;

	[Export]
	private Texture2D _pickaxeIcon;

	[Export]
	private Texture2D _hoeIcon;

	[Export]
	private Texture2D _scytheIcon;

	[Export]
	private Texture2D _waterIcon;

	[Export]
	private Texture2D _seedsIcon;

	[Export]
	private Texture2D _hammerIcon;

	public override void _Ready()
	{
		_player.ToolChanged += OnToolChanged;
		_player.Backpack.Changed += RefreshBackpack;

		_progressManager.ExperienceChanged += RefreshExperience;
		RefreshExperience();

		OnToolChanged(_player.CurrentTool);
		RefreshBackpack();
	}

	public override void _ExitTree()
	{
		_player.ToolChanged -= OnToolChanged;
		_player.Backpack.Changed -= RefreshBackpack;
		_progressManager.ExperienceChanged -= RefreshExperience;
	}

	private void OnToolChanged(Tool tool)
	{
		var icon = GetToolIcon(tool);
		_toolSlot.Visible = icon != null;

		if (icon != null)
		{
			_toolSlot.SetContent(icon, 0);
		}
	}

	// Recria os slots; a mochila muda pouco, então é barato.
	private void RefreshBackpack()
	{
		foreach (var child in _backpackBar.GetChildren())
		{
			_backpackBar.RemoveChild(child);
			child.QueueFree();
		}

		foreach (var (item, count) in _player.Backpack.Items)
		{
			var slot = _slotScene.Instantiate<ItemSlot>();
			_backpackBar.AddChild(slot);
			slot.SetContent(item.Icon, count);
		}

		var backpack = _player.Backpack;
		_capacityLabel.Text = $"{backpack.UsedSpace}/{backpack.Capacity}";
	}

	private void RefreshExperience()
	{
		_experienceBar.MaxValue = _progressManager.RequiredExperience;
		_experienceBar.Value = _progressManager.Experience;
		_levelLabel.Text = $"LVL {_progressManager.Level:00}";
	}

	private Texture2D? GetToolIcon(Tool tool) =>
		tool switch
		{
			Tool.Axe => _axeIcon,
			Tool.Pickaxe => _pickaxeIcon,
			Tool.Hoe => _hoeIcon,
			Tool.Scythe => _scytheIcon,
			Tool.Water => _waterIcon,
			Tool.Seeds => _seedsIcon,
			Tool.Hammer => _hammerIcon,
			_ => null,
		};
}
