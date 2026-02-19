# 🌲 Naivia: New Dawn

> *A text-based console RPG built with C# and .NET 8 — featuring rich terminal UI, narrative-driven gameplay, d20 skill checks, and YAML-based persistence.*

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![Spectre.Console](https://img.shields.io/badge/Spectre.Console-0.54.0-blue)
![Platform](https://img.shields.io/badge/Platform-Windows-0078D4)

---

## 📖 Table of Contents

- [Overview](#-overview)
- [Features](#-features)
- [Getting Started](#-getting-started)
- [Controls](#-controls)
- [Architecture](#-architecture)
- [Project Structure](#-project-structure)
- [Dependencies](#-dependencies)
- [Credits](#-credits)

---

## 🎮 Overview

Naivia: New Dawn is an RPG game played entirely in the terminal. Players explore a narrative world through branching dialogue, make choices that affect the story, roll d20 skill checks against difficulty classes, and manage a party of characters — all rendered with Spectre.Console's rich markup in a multi-panel UI.

### Key Highlights

- **Scripted Scene Engine** — fluent API for authoring branching narratives with typewriter effects, choices, and conditional checks
- **d20 Skill Check System** — Vigor / Insight / Resolve checks against 10 difficulty tiers (DC 2–20)
- **Dynamic Panel UI** — togglable Quest, Team, and Notebook panels that coexist with the narrative stream
- **Dual-Language Support** — full English and Polish localization via YAML language files
- **YAML Save System** — 9 save slots with human-readable files, security validation, and version control
- **Audio Engine** — background music playlists with shuffle, sound effects, and per-channel volume control

---

## ✨ Features

### Narrative Engine
- Scene-based storytelling with typewriter text rendering
- Branching choices with descriptions and story flag tracking
- Conditional text that appears based on skill check success/failure
- Dual-stream narration — two parallel text columns for special scenes (in progress)
- Screen shake and visual effects for dramatic moments (in progress)

### Character & Progression
- 3 core stats: Vigor, Insight, Resolve — used for skill checks
- Character stats (HP, ATK, DEF, SPD) with level-based scaling (`XP = 100 × Level^1.5`)
- 7 equipment slots with stat bonuses and 1H/2H weapon conflict detection (in progress)
- Core items (Vergium, Humite) with unique properties (in progress)
- 6 playable classes: Warrior, Mage, Ranger, Cleric, Bard, Pacifist (NPC) (in progress)

### UI System
- Multi-region screen layout with mineral-gradient borders
- Toggle panels (Quests, Team, Notebook) without disrupting narrative flow
- Real-time game timer in the title banner
- Alternate buffer switching between main menu and game view
- Color-coded health bars, stat icons, and notification queue
- Scroll management for long content

### Audio
- NAudio-based music with looping and playlist shuffle
- Separate music/SFX volume channels with global mute
- Typewriter keystroke sounds synced to text rendering
- Graceful degradation — audio failures never crash the game

### Save/Load
- 9 manual save slots with metadata (timestamp, player name, playtime)
- YAML format — human-readable and manually editable
- Security: input sanitization, path traversal prevention, file size limits
- Captures full game state: story progress, panel visibility, quest/team data

### Settings & Localization
- 5 text speed presets (Instant → Very Slow)
- Per-channel audio volume control
- Language switching (English / Polish) with hot-reload
- Settings persisted between sessions

---

## 🚀 Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (for building from source)
- Windows recommended (screen shake uses Win32 APIs)

### Quick Start

**Option A — Run the published build:**
Double-click `RunGame.bat` or `C#_Programming_Project.exe`

**Option B — Build from source:**
```bash
dotnet build
dotnet run --project "C#_Programming_Project/C#_Programming_Project.csproj"
```

### First Launch
1. Watch the animated loading screen
2. Select **New Game** from the main menu
3. Begin the prologue

---

## 🎹 Controls

### Gameplay

| Key | Action |
|-----|--------|
| `S` | Continue story / Select choice |
| `↑` `↓` / `W` `S` | Navigate choices |
| `Enter` / `Space` | Confirm selection |
| `1`–`9` | Quick-select choice by number |
| `Q` | Toggle Quest panel |
| `T` | Toggle Team panel |
| `N` | Toggle Notebook panel |
| `Ctrl+N` | Edit Notebook (when visible) |
| `F5` | Quick Save |
| `F9` | Load Game |
| `Esc` / `0` | Exit menus |

### Notebook Edit Mode

| Key | Action |
|-----|--------|
| Type | Add text (10,000 char limit) |
| `Backspace` | Delete character |
| `Enter` | New line |
| `↑` `↓` / `PgUp` `PgDn` | Scroll |
| `Ctrl+N` | Save & exit edit mode |

---

## 🏗 Architecture

### System Overview

```
┌───────────────────────────────────────────────────────┐
│                    Program.cs                         │
│                  (Entry Point)                        │
└──────────────────────┬────────────────────────────────┘
                       │
          ┌────────────┼────────────────┐
          ▼            ▼                ▼
   ┌────────────┐ ┌──────────┐  ┌─────────────┐
   │ TitleScreen│ │ GameFlow │  │OptionsScreen│
   │ (Menu)     │ │ (Loop)   │  │ (Settings)  │
   └────────────┘ └─────┬────┘  └─────────────┘
                        │
        ┌───────────────┼───────────────┐
        ▼               ▼               ▼
  ┌────────────┐  ┌─────────────┐  ┌────────────┐
  │  UI Layer  │  │  Narrative  │  │   Input    │
  │ScreenLayout│  │StoryEngine  │  │InputHandler│
  │UIComponents│  │ScriptedScene│  │DualStream  │
  │  Theme     │  │SceneRegistry│  │InputHandler│
  └────────────┘  └─────┬───────┘  └────────────┘
                        │
          ┌─────────────┼──────────────┐
          ▼             ▲              ▼
  ┌────────────┐ ┌───────────┐  ┌───────────┐
  │  Managers  │ │Mechanics  │  │  Entities │
  │SaveManager │ │DiceService│  │PlayerChar │
  │QuestManager│ │DiffClass  │  │TeamMember │
  │TeamManager │ │RollResult │  │Quest      │
  │NotebookMgr │ └───────────┘  │CoreItem   │
  └────────────┘                └───────────┘
```

### Narrative Engine

Scenes are authored using a fluent builder API:

```csharp
 .Speaker("Eldric").Say("Don't think too much about it. Remember. This is still your home, your heritage.")
    .Pause()
    .Thought("Is it? Not yet. Never truly was. Let me decide based on what happens now.")
    .Pause()
    .Narrator("The street ahead awaits. The next step is not about distance. It’s about how you choose to take it.")
    .Pause()
    .Choices()
        .Add("Lower your head. Bow down", SceneIds.Act1_007a)
        .Add("Face them like a real northerner. Make them bow.", SceneIds.Act1_007b)
        .Add("Act the fool, make this your performance.", SceneIds.Act1_007c)
        .Done()
    .Build());
```

### Skill Check System

Uses a d20 + modifier vs. Difficulty Class mechanic:

| DC | Name |
|----|------|
| 2  | Routine | 
| 8  | Unwavering | 
| 10 | Confident | 
| 14 | Against Reason |
| 18 | Madness Edge | 
| 20 | Beyond Possible |

Three check stats: **Vigor** (physical), **Insight** (mental), **Resolve** (willpower).

---

## 📁 Project Structure

```
Naivia-New-Dawn/
│
├── C#_Programming_Project/              # Main game project
│   ├── Core/                            # Engine & UI systems
│   │   ├── Program.cs                   #   Entry point
│   │   ├── GameFlow.cs                  #   Game loop & session management
│   │   ├── TitleScreen.cs               #   Main menu with animation
│   │   ├── LoadingScreen.cs             #   Animated loading screen
│   │   ├── CharacterCreation.cs         #   Character creation flow
│   │   ├── OptionsScreen.cs             #   Settings menu
│   │   ├── Settings.cs                  #   Game settings (speed, volume, language)
│   │   ├── SettingsPersistence.cs        #   Settings save/load
│   │   │
│   │   ├── UI.cs                        #   Main UI manager & AlternateBuffer
│   │   ├── UIComponents.cs              #   Reusable UI widgets
│   │   ├── UIState.cs                   #   Timer, notifications, UI state
│   │   ├── ScreenLayout.cs              #   Multi-region screen layout
│   │   ├── ScrollManager.cs             #   Content scrolling
│   │   ├── Theme.cs                     #   Color palette & markup helpers
│   │   ├── MineralGradient.cs           #   Gradient border rendering
│   │   ├── MirhaBlossomAnimation.cs     #   Title screen animation
│   │   ├── AlternateBuffer.cs           #   ANSI alternate buffer switching
│   │   ├── AnsiCodes.cs                 #   ANSI escape sequence constants
│   │   ├── ConsoleHelper.cs             #   Console utilities & Win32 interop
│   │   ├── ScreenEffects.cs             #   Screen shake (Win32)
│   │   │
│   │   ├── InputHandler.cs              #   Keyboard input & action filtering
│   │   ├── DualStreamInputHandler.cs    #   Input for dual-column scenes
│   │   ├── Narrative.cs                 #   Story progression & scene routing
│   │   ├── AudioManager.cs             #   Music/SFX playback (NAudio)
│   │   │
│   │   └── Localization/
│   │       ├── Loc.cs                   #   Localization service
│   │       └── GameLanguage.cs          #   Language enum
│   │
│   ├── GameSystems/                     # Game logic & data
│   │   ├── Entities/
│   │   │   ├── PlayerCharacter.cs       #   Singleton player (stats, inventory)
│   │   │   ├── TeamMember.cs            #   Party member with equipment
│   │   │   ├── Quest.cs                 #   Quest definition with XP rewards
│   │   │   └── NotebookEntry.cs         #   Player notes
│   │   │
│   │   ├── Managers/
│   │   │   ├── SaveManager.cs           #   YAML save/load with security
│   │   │   ├── QuestManager.cs          #   Quest tracking & completion
│   │   │   ├── TeamManager.cs           #   Party management
│   │   │   └── NotebookManager.cs       #   Notebook with edit mode
│   │   │
│   │   ├── Stats/
│   │   │   ├── CharacterStats.cs        #   HP, ATK, DEF, SPD, XP, Level
│   │   │   ├── ClassRegistry.cs         #   6 class definitions & modifiers
│   │   │   └── IStatsProvider.cs        #   Stats interface
│   │   │
│   │   ├── Equipment/
│   │   │   ├── Equipment.cs             #   Equippable items with bonuses
│   │   │   ├── EquipmentSlot.cs         #   7 slot types
│   │   │   └── HandedType.cs            #   1H / 2H classification
│   │   │
│   │   ├── Mechanics/
│   │   │   ├── DiceService.cs           #   d20 rolls, advantage/disadvantage
│   │   │   ├── DifficultyClass.cs       #   DC 2–20 enum
│   │   │   └── RollResult.cs            #   Check outcome details
│   │   │
│   │   ├── Cores/
│   │   │   ├── CoreItem.cs              #   Base core item
│   │   │   ├── VergiumCore.cs           #   Vergium core type
│   │   │   └── HumiteCore.cs            #   Humite core type
│   │   │
│   │   ├── Narrative/
│   │   │   ├── SceneConstants.cs        #   Scene ID constants
│   │   │   ├── NarrativeCheck.cs        #   Check integration with narrative
│   │   │   │
│   │   │   ├── Engine/
│   │   │   │   ├── ScriptedScene.cs     #   Fluent scene builder
│   │   │   │   ├── StoryEngine.cs       #   Scene execution engine
│   │   │   │   ├── NarrativeContext.cs   #   Runtime state for active scene
│   │   │   │   ├── SceneRegistry.cs     #   Global scene dictionary
│   │   │   │   ├── StoryFlags.cs        #   Persistent narrative flags
│   │   │   │   ├── ChoiceOption.cs      #   Choice definition
│   │   │   │   ├── TextWrapper.cs       #   Word-wrap for console width
│   │   │   │   ├── Builders.cs          #   Sub-builders (choice, effect)
│   │   │   │   ├── ConditionalCheckBuilder.cs  #  Fluent DC check builder
│   │   │   │   ├── DualStreamContext.cs #   Dual-column scene state
│   │   │   │   │
│   │   │   │   └── Actions/
│   │   │   │       ├── INarrativeAction.cs      #   Action interface
│   │   │   │       ├── StandardActions.cs       #   Text, pause, effect actions
│   │   │   │       ├── ChoiceAction.cs          #   Choice presentation
│   │   │   │       ├── ConditionalTextAction.cs #   Skill-check-gated text
│   │   │   │       └── DualStreamAction.cs      #   Dual-column rendering
│   │   │   │
│   │   │   └── Scenes/
│   │   │       ├── ACT_1_Scenes.cs      #   Act 1 scenes (English)
│   │   │       └── ACT_1_Scenes_PL.cs   #   Act 1 scenes (Polish)
│   │   │
│   │   └── Events/
│   │       └── GameEvents.cs            #   Static event hub
│   │
│   ├── Assets/
│   │   ├── Audio/                       #   Music & SFX files (.mp3, .wav)
│   │   └── Lang/
│   │       ├── en.yaml                  #   English UI strings
│   │       └── pl.yaml                  #   Polish UI strings
│   │
│   ├── RunGame.bat                      #   Windows launcher script
│   └── C#_Programming_Project.csproj    #   Project file
│
├── BenchmarkSuite1/                     #   Performance benchmarks (BenchmarkDotNet)
└── English_ver/
    └── README.md                        #   This file
```

---

## 📦 Dependencies

| Package | Version | Purpose |
|---------|---------|---------|
| [Spectre.Console](https://spectreconsole.net/) | 0.54.0 | Rich terminal UI — tables, prompts, markup, colors |
| [NAudio](https://github.com/naudio/NAudio) | 2.2.1 | Audio playback — music loops, SFX, volume control |
| [YamlDotNet](https://github.com/aaubry/YamlDotNet) | 16.3.0 | YAML serialization for save files and localization |

---

## 👤 Credits

**Developer:** Maciej Majgier
**Framework:** .NET 8 with Spectre.Console
**Genre:** Text-based Console RPG