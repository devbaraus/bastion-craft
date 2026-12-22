namespace BastionCraft.scripts;

public delegate void ToolChangedEventHandler(Tool tool);

public delegate void ItemsChangedEventHandler();

public delegate void ExperienceChangedEventHandler();

public delegate void LeveledUpEventHandler(int level);

public delegate void UpgradeUnlockedEventHandler(UpgradeData upgrade, int rank);
