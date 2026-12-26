using BastionCraft.systems;
using Godot;

namespace BastionCraft.scripts;

public partial class Building : StaticBody2D
{
	[Export]
	public Node2D Sprite { get; private set; }

	[Export]
	private Color _constructionColor = new(1f, 1f, 1f, 0.5f);
	public BuildingData Data { get; private set; }
	public Rect2I Area { get; private set; }
	public Vector2 EntrancePosition { get; private set; }
	public Vector2I EntranceCell => new(Area.Position.X + Area.Size.X / 2, Area.End.Y);

	public bool IsConstructed { get; private set; } = true;
	public int Work { get; private set; }

	public event ConstructionProgressedEventHandler ConstructionProgressed;
	public event ConstructedEventHandler Constructed;

	public void Initialize(BuildingData data, Rect2I area, GridManager gridManager)
	{
		Data = data;
		Area = area;
		EntrancePosition = gridManager.CellToWorld(EntranceCell);
	}

	public void StartConstruction()
	{
		IsConstructed = false;
		Work = 0;
		Sprite.SelfModulate = _constructionColor;

		if (Data.BuildWork <= 0)
		{
			Complete();
		}
	}

	public bool AddWork(int amount)
	{
		if (IsConstructed || amount <= 0)
		{
			return false;
		}

		Work = Mathf.Min(Work + amount, Data.BuildWork);
		ConstructionProgressed?.Invoke(Work, Data.BuildWork);

		if (Work >= Data.BuildWork)
		{
			Complete();
		}

		return true;
	}

	private void Complete()
	{
		IsConstructed = true;
		Sprite.SelfModulate = Colors.White;
		OnBuilt();
		Constructed?.Invoke(this);
	}

	// Chamado pelo BuildManager só quando o jogador constrói, não ao carregar um save.
	protected virtual void OnBuilt() { }
}
