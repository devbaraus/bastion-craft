using System.Collections.Generic;
using BastionCraft.scripts;
using Godot;

namespace BastionCraft.systems;

public partial class ProgressManager : Node
{
        [Export] private int _experienceBase = 10;
        [Export] private float _experienceGrowth = 1.5f;
        [Export] private int _skillPointsPerLevel = 1;

        // Nível de cada melhoria, pelo Id.
        private readonly Dictionary<string, int> _ranks = new();

        public event ExperienceChangedEventHandler ExperienceChanged;
        public event LeveledUpEventHandler LeveledUp;
        public event UpgradeUnlockedEventHandler UpgradeUnlocked;

        public int Level { get; private set; } = 1;
        public int Experience { get; private set; }
        public int SkillPoints { get; private set; }

        // Cada nível pede um pouco mais que o anterior: 10, 15, 23, 34...
        public int RequiredExperience =>
                (int)Mathf.Round(_experienceBase * Mathf.Pow(_experienceGrowth, Level - 1));

        public void AddExperience(int amount)
        {
                if (amount <= 0)
                {
                        return;
                }

                Experience += amount;

                // Uma coleta grande pode subir mais de um nível.
                while (Experience >= RequiredExperience)
                {
                        Experience -= RequiredExperience;
                        Level++;
                        SkillPoints += _skillPointsPerLevel;
                        LeveledUp?.Invoke(Level);
                }

                ExperienceChanged?.Invoke();
        }

        public int GetRank(UpgradeData upgrade) => _ranks.GetValueOrDefault(upgrade.Id);

        public bool IsUnlocked(UpgradeData upgrade) => GetRank(upgrade) > 0;

        public bool CanUnlock(UpgradeData upgrade)
        {
                if (GetRank(upgrade) >= upgrade.MaxRank || SkillPoints < upgrade.Cost)
                {
                        return false;
                }

                foreach (var required in upgrade.Requires)
                {
                        if (!IsUnlocked(required))
                        {
                                return false;
                        }
                }

                return true;
        }

        public bool TryUnlock(UpgradeData upgrade)
        {
                if (!CanUnlock(upgrade))
                {
                        return false;
                }

                SkillPoints -= upgrade.Cost;
                var rank = GetRank(upgrade) + 1;
                _ranks[upgrade.Id] = rank;
                UpgradeUnlocked?.Invoke(upgrade, rank);
                return true;
        }
}
