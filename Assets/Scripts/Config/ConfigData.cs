using System.Collections.Generic;

public class ConfigData
{
    public int? SchemaVersion { get; set; }

    public StatsConfigData Stats { get; set; }
    public List<UnitConfigData> Units { get; set; }
    public List<GenreConfigData> Genres { get; set; }
}

public class StatsConfigData
{
    public int? BaseHealth { get; set; }
    public int? StartingMoney { get; set; }
    public string StartingGenreId { get; set; }

    public RewardConfigData Rewards { get; set; }
    public SpamPunishmentConfigData SpamPunishment { get; set; }
    public PopularityConfigData Popularity { get; set; }
    public OscarSeasonConfigData OscarSeason { get; set; }
    public SimonQTEConfigData SimonQTE { get; set; }
}

public class RewardConfigData
{
    public int? MeleeDeathPoints { get; set; }
    public int? RangedDeathPoints { get; set; }
    public int? HeavyDeathPoints { get; set; }
    public float? CostMultiplier { get; set; }
}

public class SpamPunishmentConfigData
{
    public int? PenaltyPerTier { get; set; }
}

public class PopularityConfigData
{
    public int? StartingPoints { get; set; }
    public int? MaxTier { get; set; }

    public int? BaseLimit { get; set; }
    public int? LinearLimitGrowth { get; set; }
    public int? QuadraticLimitGrowth { get; set; }
}

public class OscarSeasonConfigData
{
    public float? Duration { get; set; }
    public float? MoveSpeedMultiplier { get; set; }
    public float? AttackSpeedMultiplier { get; set; }
}

public class UnitConfigData
{
    public string Id { get; set; }
    public string Name { get; set; }
    public UnitRole? Role { get; set; }

    public UnitModelConfigData Model { get; set; }

    public int? Cost { get; set; }
    public int? Damage { get; set; }
    public int? MaxHealth { get; set; }

    public float? AttackRange { get; set; }
    public float? AttackCooldown { get; set; }
    public float? MoveSpeed { get; set; }
}

public class UnitModelConfigData
{
    public float? Height { get; set; }
    public float? RotationY { get; set; }
    public float? GroundOffset { get; set; }
    public bool MirrorZ { get; set; }
}

public class GenreConfigData
{
    public string Id { get; set; }
    public string Name { get; set; }

    public GenrePassiveConfigData Passive { get; set; }

    public string MeleeUnitId { get; set; }
    public string RangedUnitId { get; set; }
    public string HeavyUnitId { get; set; }

    public List<string> Children { get; set; }
}

public class GenrePassiveConfigData
{
    public GenrePassiveType? Type { get; set; }
    public float? Value { get; set; }
}

public class SimonQTEConfigData
{
    public float? MinInterval { get; set; }
    public float? MaxInterval { get; set; }
    public float? MaxIntervalReduction { get; set; }
    public float? NoUnitsTimeMultiplier { get; set; }
    public float? InputTimeout { get; set; }

    public int? BaseSequenceLength { get; set; }

    public int? MoneyPerStep { get; set; }
    public int? PopularityPerStep { get; set; }
}