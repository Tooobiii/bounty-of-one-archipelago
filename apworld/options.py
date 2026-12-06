from dataclasses import dataclass

from Options import Choice, OptionGroup, PerGameCommonOptions, Range, DefaultOnToggle
from worlds.AutoWorld import WebWorld


# TODO Range starting_infamy
# TODO Toggle objects_unlocked_from_start
# TODO Range randomize_damage, damage_modifier_start (0-500), damage_modifier_end (1-500)
# TODO Range randomize_enemy_damage, enemy_damage_modifier_start (0-5), enemy_damage_modifier_end (1-5)
# TODO Range randomize_enemy_health, enemy_health_modifier_start (0-5), enemy_health_modifier_end (0-5)
# TODO Toggle deputy_per_character, sheriff_per_character
# TODO Toggle enable_dlc


class CharacterCount(Range):
    """
    Set the number of characters that can be unlocked (including the starting character)
    More characters add more checks
    """
    display_name = "Character Pool"
    range_start = 1
    range_end = 12
    default = 6

class MaxInfamyLevel(Range):
    """
    Maximum Infamy Level that can be unlocked
    """
    display_name = "Maximum Infamy Level"
    range_start = 0
    range_end = 10
    default = 8

class ObjectChance(Range):
    """
    Percentage chance for upgrades to be replaced by AP locations
    """
    display_name = "Object Chance"
    range_start = 1
    range_end = 100
    default = 20

class ObjectsPerInfamy(Range):
    """
    Number of Object checks per Infamy Level
    Lower Infamy Items can be found on higher tiers after all items are collected from that tier
    """
    display_name = "Objects"
    range_start = 0
    range_end = 20
    default = 2

class ObjectStartingRarity(Choice):
    """
    Object rarities available from the start
    """
    display_name = "Object Rarity"
    option_common = 0
    option_rare = 1
    option_epic = 2
    option_legendary = 3

    default = option_common

class PermanentUpgradeCount(Range):
    """
    Set the number of permanent upgrades (per stat)
    """
    display_name = "Permanent Upgrades"
    range_start = 0
    range_end = 5
    default = 1

class RequiredCharacterCount(Range):
    """
    Number of different characters that must complete a run
    """
    display_name = "Character Count"
    range_start = 1
    range_end = 12
    default = 4

class RequiredInfamyLevel(Range):
    """
    Minimum Infamy Level required for a completed run to count toward the goal
    """
    display_name = "Infamy Level"
    range_start = 0
    range_end = 10
    default = 8

class SheriffPity(DefaultOnToggle):
    """
    Toggle if the unlocked sheriff is forced to spawn if only
    one of the two have been unlocked
    """
    display_name = "Sheriff Pity"

class SheriffUnlocks(DefaultOnToggle):
    """
    Adds unlock items for all five sheriffs
    """
    display_name = "Sheriffs"

class ShopUnlocks(DefaultOnToggle):
    """
    Adds progressive unlock items for Black Market and Super Market
    Otherwise, the Shop is unlocked from the start
    """
    display_name = "Shops"

class StartingCharacter(Choice):
    """
    Choose character to start with
    """
    display_name = "Starting Character"
    option_serra = 0
    option_nigel = 3
    option_ollin = 2
    option_natoko = 4
    option_roger = 1
    option_r0b3rt = 6
    option_madlyn = 5
    option_jody = 7
    option_ernesto = 9
    option_sisyphus = 12
    option_richard = 13
    option_mitchell = 14

    default = option_serra

class TrapChance(Range):
    """
    Percentage chance for filler items to be replaced by traps
    """
    display_name = "Trap Chance"
    range_start = 0
    range_end = 100
    default = 20

class UpgradeChance(Range):
    """
    Percentage chance for upgrades to be replaced by AP locations
    """
    display_name = "Upgrade Chance"
    range_start = 1
    range_end = 100
    default = 5

class UpgradesPerInfamy(Range):
    """
    Number of Upgrade checks per Infamy Level
    Lower Infamy Items can be found on higher tiers after all items are collected from that tier
    """
    display_name = "Upgrades"
    range_start = 0
    range_end = 20
    default = 4

class UpgradeStartingRarity(Choice):
    """
    Upgrade rarities available from the start
    """
    display_name = "Upgrade Rarity"
    option_common = 0
    option_rare = 1
    option_epic = 2
    option_legendary = 3
    option_mythic = 4

    default = option_common

@dataclass
class BountyOfOneOptions(PerGameCommonOptions):
    starting_character: StartingCharacter
    upgrade_rarity: UpgradeStartingRarity
    object_rarity: ObjectStartingRarity
    character_count: CharacterCount
    max_infamy_level: MaxInfamyLevel
    trap_chance: TrapChance

    required_character_count: RequiredCharacterCount
    required_infamy_level: RequiredInfamyLevel

    upgrades_per_infamy: UpgradesPerInfamy
    upgrade_chance: UpgradeChance
    objects_per_infamy: ObjectsPerInfamy
    object_chance: ObjectChance

    permanent_upgrade_count: PermanentUpgradeCount
    sheriff_unlocks: SheriffUnlocks
    sheriff_pity: SheriffPity
    shop_unlocks: ShopUnlocks

option_groups = [
    OptionGroup(
        "General",
        [StartingCharacter, CharacterCount, MaxInfamyLevel, TrapChance,
         UpgradeStartingRarity, ObjectStartingRarity],
    ),
    OptionGroup(
        "Goal Requirements",
        [RequiredCharacterCount, RequiredInfamyLevel],
    ),
    OptionGroup(
        "Locations",
        [UpgradesPerInfamy, UpgradeChance, ObjectsPerInfamy, ObjectChance],
    ),
    OptionGroup(
        "Items",
        [PermanentUpgradeCount, SheriffUnlocks, SheriffPity, ShopUnlocks],
    ),
]

class APQuestWebWorld(WebWorld):
    option_groups = option_groups