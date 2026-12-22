using BastionCraft.scripts;
using BastionCraft.systems;
using Godot;

namespace BastionCraft.ui;

public partial class BuildMenu : PanelContainer
{
	private static readonly StringName ToggleBuild = "toggle_build";
	private static readonly StringName UiCancel = "ui_cancel";

	[Export] private BuildManager _buildManager;
	[Export] private Player _player;
	[Export] private PackedScene _buttonScene;
	[Export] private VBoxContainer _list;

	public override void _Ready()
	{
		Hide();

		foreach (var data in _buildManager.Buildings)
		{
			var button = _buttonScene.Instantiate<BuildingButton>();
			_list.AddChild(button);
			button.Setup(data);
			button.Pressed += () => OnBuildingSelected(data);
		}
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event.IsActionPressed(ToggleBuild))
		{
			if (Visible)
			{
				Close();
			}
			else if (_buildManager.IsBuilding)
			{
				_buildManager.CancelPlacing();
			}
			else
			{
				Open();
			}

			GetViewport().SetInputAsHandled();
		}
		else if (@event.IsActionPressed(UiCancel) && (Visible || _buildManager.IsBuilding))
		{
			Close();
			_buildManager.CancelPlacing();
			GetViewport().SetInputAsHandled();
		}
	}

	private void Open()
	{
		foreach (var child in _list.GetChildren())
		{
			((BuildingButton)child).Refresh(_player.Backpack);
		}

		Show();
		GetTree().Paused = true;
		FocusFirstButton();
	}

	private void Close()
	{
		Hide();
		GetTree().Paused = false;
	}

	private void FocusFirstButton()
	{
		foreach(var child in _list.GetChildren())
		{
			if (child is BuildingButton { Disabled: false } button)
			{
				button.GrabFocus();
				return;
			}
		}

		if (_list.GetChildCount() > 0)
		{
			_list.GetChild<Control>(0).GrabFocus();
		}
	}


	private void OnBuildingSelected(BuildingData building)
	{
		Close();
		_buildManager.StartPlacing(building);
	}
}
