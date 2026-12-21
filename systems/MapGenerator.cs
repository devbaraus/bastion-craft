using Godot;

namespace BastionCraft.systems;

public static class MapGenerator
{
	public static TerrainType[,] Generate(Rect2I bounds, FastNoiseLite noise)
	{
		var terrain = new TerrainType[bounds.Size.X, bounds.Size.Y];

		for (var x = 0; x < bounds.Size.X; x++)
		{
			for (var y = 0; y < bounds.Size.Y; y++)
			{
				var cell = bounds.Position + new Vector2I(x, y);
				terrain[x, y] = ToTerrain(noise.GetNoise2D(cell.X, cell.Y));
			}
		}

		return terrain;
	}

	private static TerrainType ToTerrain(float value) => value switch
	{
		< -0.2f => TerrainType.Sand,
		< 0.15f => TerrainType.Grass,
		_ => TerrainType.DarkGrass
	};
}
