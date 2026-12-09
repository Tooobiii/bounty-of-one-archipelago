# Bounty of One - Archipelago

[Archipelago](https://github.com/ArchipelagoMW/Archipelago) Multi-Game-Randomizer for OptizOnion's **Bounty of One**.

## Project Overview

Archipelago allows players to connect multiple games into one giant randomizer, where items are shuffled across all games.

This repository includes both the APWorld and the Game Client required to integrate **Bounty of One** in Archipelago Multiworlds.

### APWorld
- Game logic
- Item generation
- Location generation
- Configurable world options

### Client
- Connection with the Archipelago server
- Receive items and apply their effects
- Detect and send locations
- Minor game modifications, adjusted for Archipelago

## Current Status
**Status**: Playtesting

The project is currently in its playtesting phase. Core features and functionalities are implemented, but testing has only been performed using Windows and the Steam Version of **Bounty of One**.

## Requirements
- Archipelago Launcher: [GitHub](https://github.com/ArchipelagoMW/Archipelago/releases/latest)
- Bounty of One: [Steam](https://store.steampowered.com/app/1968730/Bounty_of_One)
- BepInEx 5.x: [GitHub](https://github.com/bepinex/bepinex/releases)
- Bounty of One APWorld & Client: [GitHub](https://github.com/Tooobiii/bounty-of-one-archipelago/releases/latest)

## Installation
### APWorld
1. Install [Archipelago](https://github.com/ArchipelagoMW/Archipelago/releases/latest)
2. Download the latest `bounty_of_one.apworld` from [Releases](https://github.com/Tooobiii/bounty-of-one-archipelago/releases/latest)
3. Open the downloaded `bounty_of_one.apworld` file with Archipelago or place it in the `custom_worlds\` folder of your Archipelago installation

### Client
1. Download [BepInEx 5.x](https://github.com/bepinex/bepinex/releases)
2. Extract the contents into your Bounty of One game folder
3. Download the latest `BountyOfOneAP.zip` from [Releases](https://github.com/Tooobiii/bounty-of-one-archipelago/releases/latest)
4. Extract the folder `BountyOfOneAP\` into your `BepInEx\plugins\`. If `plugins\` doesn't exist, you can create it manually or run the game once

### How to Play
1. On a **fresh save file** ([Reset your save data](#reset-your-save-data)), navigate to `Archipelago` in the Main Menu
2. Connect to your Archipelago Server
3. (Optional) Use [Universal Tracker](https://github.com/FarisTheAncient/Archipelago/releases?q=Tracker/latest) to track your sent and received items, and use hints

#### Reset your Save Data
When running the modded game for the very first time, or when starting a new Archipelago run, navigate to `Settings -> Reset Whole Progression` and confirm the reset. The client uses a separate save, so this should NOT affect your original save file. However, if there should go something wrong, it will still automatically create a backup for you.

## Features
### Items
- **Character Unlocks** - Start with one character and unlock additional ones through items
- **Infamy Progression** - Unlock progression through increasingly higher infamy levels
- **Sheriff Unlocks** - Unlock Sheriffs to access further progression
- **Rarity Progression** - Start with low-rarity choices and progressively unlock higher tiers
- **Permanent Upgrades** - Receive permanent stat upgrades that carry over between runs
- **Temporary Upgrades** - Receive temporary stat upgrades for the current run
- **Traps** - Enable traps that replace filler items for some disruptive effects

### Locations
- **Character Checks** - Kill Sheriffs, collect bounties, and reach level milestones
- **Deputy Checks** - Defeat all the different Deputies
- **Choice Checks** - Find Archipelago checks among randomly generated Choices

### Goal
- **Defeat the Undertaker** - Defeat the final boss using different characters
- **Infamy** - The runs must be played on a configurable minimum level to count towards the goal

## Configuration
The world can be configured through the following YAML options:

| Group     | Option                     | Description                                                     | Default |
|-----------|----------------------------|-----------------------------------------------------------------|---------|
| General   | `starting_character`       | Character used at the start of the game                         | serra   |
| General   | `character_count`          | Number of characters that can be unlocked                       | 6       |
| General   | `max_infamy_level`         | Maximum infamy level                                            | 8       |
| General   | `trap_chance`              | Chance for filler items to be replaced by traps                 | 20      |
| General   | `upgrade_starting_rarity`  | Highest upgrade rarity available at the start                   | common  |
| General   | `object_starting_rarity`   | Highest object rarity available at the start                    | common  |
| Goal      | `required_character_count` | Number of distinct characters required to defeat the Undertaker | 4       |
| Goal      | `required_infamy_level`    | Minimum Infamy level required to defeat the Undertaker          | 8       |
| Locations | `upgrades_per_infamy`      | Number of Upgrade Choice checks per Infamy level                | 4       |
| Locations | `upgrade_chance`           | Chance for an Upgrade Choice to contain a location check        | 5       |
| Locations | `objects_per_infamy`       | Number of Object Choice checks per Infamy level                 | 2       |
| Locations | `object_chance`            | Chance for an Object Choice to contain a location check         | 20      |
| Items     | `permanent_upgrade_count`  | Number of copies of each permanent upgrade item in the pool     | 1       |
| Items     | `sheriff_unlocks`          | Require the upcoming sheriff to be unlocked before progressing  | true    |
| Items     | `sheriff_pity`             | Replace a boss with its counterpart if only one is unlocked     | true    |
| Items     | `shop_unlocks`             | Shop access is unlocked through received items                  | true    |

## Future Ideas
The following lists contain concepts for potential features. Everything is subject to change.

### Gameplay
- Enemy Randomization
- Shop Locations
- Utility Items
- Object Unlocks
- Death Link

### Content
- DLC Support
- Additional game modes (Nightmare Escape, Underground Troubles)
- Co-op support

## Licenses
### Project
This project is licensed under the terms of the [MIT license](https://mit-license.org/).

### Third Party
This project uses the following third-party libraries:
- [BepInEx](https://github.com/BepInEx/BepInEx) - MIT license
- [Archipelago.MultiClient.NET](https://github.com/ArchipelagoMW/Archipelago.MultiClient.Net) - MIT license
- [Newtonsoft Json.NET](https://github.com/JamesNK/Newtonsoft.Json) - MIT license

See the linked repositories for the original license texts.