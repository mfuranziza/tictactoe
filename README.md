# Unity Tic-Tac-Toe Game

A complete Tic-Tac-Toe implementation in Unity with AI opponent, clean architecture, and OOP principles.

## Project Structure

```
TicTacToe/
├── GameLogic/              # Pure C# game logic (no Unity dependencies)
│   ├── CellState.cs        # Enum for cell states (Empty, X, O)
│   ├── BoardState.cs       # Board state management
│   ├── TurnManager.cs      # Turn-based logic
│   └── WinDetector.cs      # Win condition detection
├── AI/                     # AI implementation
│   ├── IAIStrategy.cs      # Strategy interface
│   └── RuleBasedAIStrategy.cs  # Rule-based AI implementation
├── UI/                     # Unity UI controllers
│   ├── GameController.cs   # Main game controller
│   ├── MainMenuController.cs  # Main menu management
│   └── SettingsController.cs  # Settings page management
└── GameSettings.cs         # Global game settings (Singleton)
```

## Class Overview

### Game Logic Layer (Pure C#)

**CellState.cs**

- Enum defining the three possible states: Empty, X, O

**BoardState.cs**

- Manages the 3×3 game board
- Provides methods for cell manipulation and validation
- No Unity dependencies for easy unit testing

**TurnManager.cs**

- Handles turn order and player switching
- Tracks current player
- Pure logic implementation

**WinDetector.cs**

- Checks for win conditions (rows, columns, diagonals)
- Can find potential winning moves for AI strategy
- Uses pattern matching for efficient detection

### AI Layer

**IAIStrategy.cs**

- Interface for AI implementations (Strategy Pattern)
- Allows easy swapping of different AI algorithms

**RuleBasedAIStrategy.cs**

- Implements the required AI algorithm:
  1. **Win Check**: If AI can win, take that move
  2. **Block Check**: If opponent can win, block them
  3. **Random**: Otherwise, pick a random available cell

### UI Layer

**GameController.cs**

- Main game coordinator (Observer Pattern)
- Connects game logic to Unity UI
- Handles user input and visual updates
- Manages AI turn execution

**MainMenuController.cs**

- Controls main menu navigation
- Platform-aware UI (hides Quit on WebGL)
- Loads game scene

**SettingsController.cs**

- Manages game settings (Dropdown, Slider, Toggle)
- Persists settings to GameSettings singleton
- Functionally affects gameplay

### Configuration

**GameSettings.cs**

- Singleton pattern for global settings
- Stores: Game Mode, AI Difficulty, Sound enabled
- Accessible across all scenes

## How the AI Works

The AI uses a **Rule-Based Strategy** with three priority levels:

### Algorithm Steps:

1. **Winning Move Detection**

   - The AI scans all winning patterns (3 rows, 3 columns, 2 diagonals)
   - If it finds a pattern where it has 2 marks and 1 empty cell, it takes that cell to win

2. **Blocking Move Detection**

   - If no winning move exists, the AI checks if the opponent can win on their next turn
   - Uses the same pattern detection but for the opponent's marks
   - Blocks the opponent by taking the critical cell

3. **Random Fallback**
   - If no immediate win or block is needed, AI picks randomly from available cells
   - Ensures unpredictability and varied gameplay

This algorithm ensures the AI never misses a win and always blocks the opponent's winning moves, providing a challenging experience.

## Setup Instructions

### Scene Setup

1. **Main Menu Scene**

   - Create a Canvas with MainMenuController script
   - Add Play, Settings, and Quit buttons
   - Create a Settings panel with:
     - TMP_Dropdown for game mode selection
     - Slider for AI difficulty
     - Toggle for sound
   - Assign all references in Inspector

2. **Game Scene**
   - Create a Canvas with GameController script
   - Add 9 grid buttons (3×3 layout)
   - Add title text (TextMeshPro)
   - Add reload button
   - Create 8 strikethrough game objects (one for each win pattern)
   - Assign X and O sprites
   - Link all references in Inspector

### Build Settings

- Add both MainMenu and GameScene to Build Settings
- MainMenu should be scene 0 (loads first)

## Features Implemented

### Part A - UI & Scene Flow ✓

- Main Menu with Play and Settings buttons
- Settings page with 3+ UI controls (Dropdown, Slider, Toggle)
- Bidirectional navigation between menu and settings
- Platform-aware UI using conditional compilation

### Part B - Core Gameplay ✓

- Full turn-based system
- Win detection (8 patterns: 3 rows, 3 cols, 2 diagonals)
- Draw detection
- Strikethrough display on win
- Reload functionality

### Part C - AI Opponent ✓

- Complete AI implementation
- IAIStrategy interface (Strategy Pattern)
- RuleBasedAIStrategy with documented algorithm
- Prioritized decision making (Win → Block → Random)

### Part D - Code Architecture ✓

- **Separation of Concerns**: Game logic separated from UI
- **OOP Principles**: Clear class responsibilities
- **Design Patterns**:
  - Strategy Pattern (AI)
  - Observer Pattern (UI updates)
  - Singleton Pattern (GameSettings)
- **SOLID Principles**: Each class has single responsibility
- **Modular Structure**: Organized into logical folders
- **Comprehensive Documentation**: Comments and README

## How to Run

1. Open the project in Unity (2021.3 or later recommended)
2. Open the MainMenu scene
3. Press Play in Unity Editor
4. Navigate to Settings to choose game mode
5. Click Play to start the game

## Platform-Specific Features

The game includes conditional compilation directives:

- **WebGL**: Quit button is hidden (doesn't apply in browser)
- **Mobile**: Logged for platform-specific adjustments
- **Standalone**: Desktop-specific features enabled

## Made by

Author: Moss Aimelyse
