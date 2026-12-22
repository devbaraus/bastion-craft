using BastionCraft.systems;
using Godot;

namespace BastionCraft.scripts;

public partial class Building : StaticBody2D
{
	public BuildingData Data { get; private set; }
	public Rect2I Area { get; private set; }

	public Vector2 EntrancePosition { get; private set; }

	public Vector2I EntranceCell => new(Area.Position.X + Area.Size.X / 2, Area.End.Y);

	[Export] public Sprite2D Sprite { get; private set; }

	public void Initialize(BuildingData data, Rect2I area, GridManager gridManager)
	{
		Data = data;
		Area = area;
		EntrancePosition = gridManager.CellToWorld(EntranceCell);
	}

	// Chamado pelo BuildManager só quando o jogador constrói, não ao carregar um save.
	public virtual void OnBuilt() {}
}
