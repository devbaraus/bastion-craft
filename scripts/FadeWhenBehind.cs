using Godot;

namespace BastionCraft.scripts;

public partial class FadeWhenBehind : Area2D
{
	[Export] private CanvasItem _target;
	[Export(PropertyHint.Range, "0,1,0.05")] private float _fadedAlpha = 0.5f;
	[Export] private float _duration = 0.15f;

	private int _bodiesInside;
	private Tween _tween;

	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
		BodyExited += OnBodyExited;
	}

	private void OnBodyEntered(Node2D body)
	{
		_bodiesInside++;
		FadeTo(_fadedAlpha);
	}

	private void OnBodyExited(Node2D body)
	{
		_bodiesInside--;

		if (_bodiesInside == 0)
		{
			FadeTo(1f);
		}
	}

	private void FadeTo(float alpha)
	{
		_tween?.Kill();
		_tween = CreateTween();
		_tween.TweenProperty(_target, "modulate:a", alpha, _duration);
	}
}
