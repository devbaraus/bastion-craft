using BastionCraft.systems;
using Godot;

namespace BastionCraft.ui;

public partial class DayClock : Control
{
	[Export] private DayNightCycle _cycle;
	[Export] private Label _dayLabel;
	[Export] private Label _timeLabel;
	[Export] private TextureRect _phaseIcon;
	[Export] private Texture2D _sunIcon;
	[Export] private Texture2D _moonIcon;

	[ExportGroup("Banner")] [Export] private Label _banner;
	[Export] private float _bannerSeconds = 2f;

	private int _shownMinutes = -1;
	private Tween _bannerTween;

	public override void _Ready()
	{
		_cycle.DayStarted += OnDayStarted;
		_cycle.NightStarted += OnNightStarted;

		// Transparente mas branco: se o RGB fosse 0, o texto apareceria preto no fade.
		_banner.Modulate = new Color(1, 1, 1, 0);
		RefreshPhase();
	}

	public override void _ExitTree()
	{
		_cycle.DayStarted -= OnDayStarted;
		_cycle.NightStarted -= OnNightStarted;
	}

	public override void _Process(double delta)
	{
		// Blocos de 10 minutos; só troca o texto quando o valor muda.
		var minutes = (int)(_cycle.Hour * 6) * 10;

		if (minutes == _shownMinutes)
		{
			return;
		}

		_shownMinutes = minutes;
		_timeLabel.Text = $"{minutes / 60:00}:{minutes % 60:00}";
	}

	private void OnDayStarted(int day)
	{
		RefreshPhase();
		ShowBanner($"DIA {day}");
	}

	private void OnNightStarted(int day)
	{
		RefreshPhase();
		ShowBanner($"NOITE {day}");
	}

	private void RefreshPhase()
	{
		_dayLabel.Text = $"DIA {_cycle.Day:00}";
		_phaseIcon.Texture = _cycle.IsNight ? _moonIcon : _sunIcon;
		_phaseIcon.Visible = _phaseIcon.Texture != null;
	}

	private void ShowBanner(string text)
	{
		_banner.Text = text;
		_bannerTween?.Kill();
		_bannerTween = CreateTween();
		_bannerTween.TweenProperty(_banner, "modulate:a", 1f, 0.3);
		_bannerTween.TweenInterval(_bannerSeconds);
		_bannerTween.TweenProperty(_banner, "modulate:a", 0f, 0.5);
	}
}
