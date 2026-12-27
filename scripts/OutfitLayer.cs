public partial class OutfitLayer : Sprite2D
{
	[Export]
	private AnimatedSprite2D _body;

	public override void _Ready()
	{
		RegionEnabled = true;
	}

	public override void _Process(double delta)
	{
		var frames = _body.SpriteFrames;
		if (frames == null || !frames.HasAnimation(_body.Animation))
		{
			return;
		}

		// Cada frame do corpo é uma AtlasTexture; a região dela vale para qualquer roupa.
		if (frames.GetFrameTexture(_body.Animation, _body.Frame) is not AtlasTexture atlas)
		{
			return;
		}

		RegionRect = atlas.Region;
		FlipH = _body.FlipH;
		Offset = _body.Offset;
	}
}
