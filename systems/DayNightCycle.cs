using System;
using BastionCraft.scripts;
using Godot;

namespace BastionCraft.systems;

public partial class DayNightCycle : Node
{
	[Export] private CanvasModulate _canvasModulate;
	[Export] private Gradient _skyColors;
	[Export] private float _dawnHour = 6f;
	[Export] private float _duskHour = 20f;
	[Export(PropertyHint.Range, "0,1,0.01")] private float _nightStart = 0.75f;


	// Duração de um dia inteiro (dia + noite), em segundos.
	[Export] private float _cycleLength = 240f;

	public float Hour
	{
		get
		{
			if (TimeOfDay < _nightStart)
			{
				return Mathf.Lerp(_dawnHour, _duskHour, TimeOfDay / _nightStart);
			}

			var night = (TimeOfDay - _nightStart) / (1f - _nightStart);
			return Mathf.Wrap(Mathf.Lerp(_duskHour, _dawnHour + 24f, night), 0f, 24f);
		}
	}

	// Fração do ciclo em que a noite começa (0 = amanhecer).

	public event DayStartedEventHandler DayStarted;
	public event NightStartedEventHandler NightStarted;

	public int Day { get; private set; } = 1;
	public float TimeOfDay { get; private set; }
	public bool IsNight { get; private set; }

	public override void _Ready()
	{
		UpdateSky();
	}

	public override void _Process(double delta)
	{
		TimeOfDay += (float)delta / _cycleLength;

		if (TimeOfDay >= 1f)
		{
			TimeOfDay -= 1f;
			Day++;
		}

		var isNight = TimeOfDay >= _nightStart;

		if (isNight != IsNight)
		{
			IsNight = isNight;

			if (isNight)
			{
				NightStarted?.Invoke(Day);
			}
			else
			{
				DayStarted?.Invoke(Day);
			}
		}

		UpdateSky();
	}

	private void UpdateSky()
	{
		_canvasModulate.Color = _skyColors.Sample(TimeOfDay);
	}
}
