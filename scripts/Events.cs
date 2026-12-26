namespace BastionCraft.scripts;

public delegate void ConstructionProgressedEventHandler(int work, int requiredWork);

public delegate void ConstructedEventHandler(Building building);

public delegate void ToolChangedEventHandler(Tool tool);

public delegate void ItemsChangedEventHandler();

public delegate void ExperienceChangedEventHandler();

public delegate void LeveledUpEventHandler(int level);

public delegate void UpgradeUnlockedEventHandler(UpgradeData upgrade, int rank);

public delegate void DayStartedEventHandler(int day);

public delegate void NightStartedEventHandler(int day);

public delegate void HealthChangedEventHandler(int current, int max);

public delegate void DiedEventHandler();

public delegate void GameOverEventHandler(int day);
