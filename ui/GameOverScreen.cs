using BastionCraft.systems;

namespace BastionCraft.ui;

public partial class GameOverScreen: Control
{
	[Export] private GameManager _gameManager;
	[Export] private Label _messageLabel;
	[Export] private Button _restartButton;
	[Export] private Button _exitButton;

	public override void _Ready()
	{
		Hide();
		_gameManager.GameOver += OnGameOver;
		_restartButton.Pressed += OnRestartPressed;
		_exitButton.Pressed += OnExitPressed;

	}

	public override void _ExitTree()
	{
		_gameManager.GameOver -= OnGameOver;
	}

	private void OnGameOver(int day)
	{
		_messageLabel.Text = $"O bastion caiu no dia {day}";
		Show();
		_restartButton.GrabFocus();
	}

	private void OnRestartPressed()
	{
		GetTree().Paused = false;
		GetTree().ReloadCurrentScene();
	}

	private void OnExitPressed()
	{
		GetTree().Quit();
	}
}
