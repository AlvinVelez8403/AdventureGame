# Requirements Traceability Matrix (RTM) — Adventure Game (COMP2400 Capstone)

## Functional Requirements (AGB-FR-001 to AGB-FR-025)

| Req ID | Requirement Summary | Status | Evidence (Code & Tests) | Notes |
| :--- | :--- | :--- | :--- | :--- |
| AGB-FR-001 | Start game in an initial lit room with valid state | Implemented & Tested | `src/AdventureGame` (room/world initialization); `tests/AdventureGame.Tests/RoomTests.cs` | Verified at game startup and baseline scenario |
| AGB-FR-002 | Display room description, exits, items, and interactables | Implemented & Tested | `src/AdventureGame` (`LOOK` command & room rendering); `tests/AdventureGame.Tests/RoomTests.cs`, `CommandDispatchTests.cs` | Covers initial view and explicit `LOOK` command |
| AGB-FR-003 | Move between connected rooms using cardinal directions | Implemented & Tested | `src/AdventureGame` (directional movement & `RoomConnection`); `tests/AdventureGame.Tests/RoomConnectionTests.cs`, `PlayerTests.cs` | Updates current room and player position |
| AGB-FR-004 | Reject movement when no connection exists in that direction | Implemented & Tested | `src/AdventureGame` (`RoomConnection` validation); `tests/AdventureGame.Tests/RoomConnectionTests.cs` | Keeps player in current room and reports invalid exit |
| AGB-FR-005 | Handle invalid or unknown user commands gracefully | Implemented & Tested | `src/AdventureGame` (`InputTests` / input parser & dispatcher); `tests/AdventureGame.Tests/InputTests.cs`, `CommandDispatchTests.cs` | No crash on blank, malformed, or unknown input |
| AGB-FR-006 | Pick up items from the current room into inventory | Implemented & Tested | `src/AdventureGame` (`TAKE` command & item handling); `tests/AdventureGame.Tests/TakeTests.cs`, `ItemTests.cs` | Removes item from room and adds to inventory |
| AGB-FR-007 | Reject `TAKE` when item is missing or cannot be taken | Implemented & Tested | `src/AdventureGame` (`TAKE` validation); `tests/AdventureGame.Tests/TakeTests.cs` | Preserves room and inventory state |
| AGB-FR-008 | View carried items in player inventory | Implemented & Tested | `src/AdventureGame` (inventory display/command); `tests/AdventureGame.Tests/PlayerTests.cs`, `ItemTests.cs` | Shows current held items accurately |
| AGB-FR-009 | Drop an inventory item into the current room | Implemented & Tested | `src/AdventureGame` (`DROP` command); `tests/AdventureGame.Tests/ItemTests.cs`, `PlayerTests.cs` | Moves item from inventory back to room |
| AGB-FR-010 | Use items from inventory on valid targets or context | Implemented & Tested | `src/AdventureGame` (item use logic); `tests/AdventureGame.Tests/ItemUseTests.cs`, `InteractableTests.cs` | Applies item effect and handles invalid use |
| AGB-FR-011 | Toggle or manage lamp light source state | Implemented & Tested | `src/AdventureGame` (lamp mechanics); `tests/AdventureGame.Tests/LampTests.cs` | Controls illumination in dark rooms |
| AGB-FR-012 | Enforce darkness hazard in unlit rooms without active light | Implemented & Tested | `src/AdventureGame` (darkness state); `tests/AdventureGame.Tests/DarknessStateTests.cs` | Restricts visibility/actions when dark |
| AGB-FR-013 | Trigger Grue threat/encounter when remaining in darkness | Implemented & Tested | `src/AdventureGame` (Grue encounter logic); `tests/AdventureGame.Tests/GrueCommandTests.cs`, `DarknessStateTests.cs` | Handles Grue consequence in dark rooms |
| AGB-FR-014 | Block passage through closed or locked doors | Implemented & Tested | `src/AdventureGame` (door state & passage check); `tests/AdventureGame.Tests/DoorTests.cs` | Prevents unauthorized passage |
| AGB-FR-015 | Unlock or open doors when required key/condition is met | Implemented & Tested | `src/AdventureGame` (door unlock/open logic); `tests/AdventureGame.Tests/DoorTests.cs` | Transitions door state and allows passage |
| AGB-FR-016 | Allow passage through already-open doors without key | Implemented & Tested | `src/AdventureGame` (door state transition); `tests/AdventureGame.Tests/DoorTests.cs` | Does not require key once unlocked/open |
| AGB-FR-017 | Restore health when using healing potion while injured | Implemented & Tested | `src/AdventureGame` (healing item & health state); `tests/AdventureGame.Tests/PlayerTests.cs`, `ItemUseTests.cs` | Increases HP up to maximum health |
| AGB-FR-018 | Handle potion use when player is already at full health | Implemented & Tested | `src/AdventureGame` (full-health check on potion); `tests/AdventureGame.Tests/ItemUseTests.cs` | Prevents over-healing or handles cleanly per GDD rule |
| AGB-FR-019 | Encounter Goblin creature in designated room/state | Implemented & Tested | `src/AdventureGame` (Goblin entity & encounter); `tests/AdventureGame.Tests/GoblinTests.cs` | Presents creature hazard/interaction |
| AGB-FR-020 | Defeat or handle Goblin using appropriate weapon/action | Implemented & Tested | `src/AdventureGame` (combat / weapon interaction); `tests/AdventureGame.Tests/GoblinTests.cs`, `ItemUseTests.cs` | Resolves encounter and updates world/player state |
| AGB-FR-021 | Operate levers to change world/mechanism state | Implemented & Tested | `src/AdventureGame` (lever mechanism); `tests/AdventureGame.Tests/LeverTests.cs`, `InteractableTests.cs` | Toggles lever state and linked effects |
| AGB-FR-022 | Open or interact with chests and retrieve contents | Implemented & Tested | `src/AdventureGame` (chest interactable); `tests/AdventureGame.Tests/InteractableTests.cs` | Reveals or grants contained items |
| AGB-FR-023 | Collect treasure to satisfy victory condition | Implemented & Tested | `src/AdventureGame` (`TAKE TREASURE` / win state); `tests/AdventureGame.Tests/TakeTests.cs`, `PlayerTests.cs` | Marks game as won upon securing treasure |
| AGB-FR-024 | Handle player defeat / game-over conditions cleanly | Implemented & Tested | `src/AdventureGame` (health / hazard game-over state); `tests/AdventureGame.Tests/PlayerTests.cs`, `GrueCommandTests.cs` | Ends or transitions game state cleanly on death |
| AGB-FR-025 | Exit game cleanly with `QUIT` command | Implemented & Tested | `src/AdventureGame` (game loop & `QUIT` handling); `tests/AdventureGame.Tests/CommandDispatchTests.cs` | Terminates loop without unhandled exceptions |

## Game Rules (AGB-RULE-001 to AGB-RULE-005)

| Rule ID | Rule Summary | Status | Evidence (Code & Tests) | Notes |
| :--- | :--- | :--- | :--- | :--- |
| AGB-RULE-001 | Room connectivity and one-way/two-way exit enforcement | Implemented & Tested | `src/AdventureGame` (`RoomConnection`); `tests/AdventureGame.Tests/RoomConnectionTests.cs` | Enforces valid transitions between rooms |
| AGB-RULE-002 | Light source requirement to safely navigate/act in dark areas | Implemented & Tested | `src/AdventureGame` (lamp & darkness rules); `tests/AdventureGame.Tests/LampTests.cs`, `DarknessStateTests.cs` | Ties light state to darkness hazard |
| AGB-RULE-003 | Lock, key, and lever state prerequisites for progression | Implemented & Tested | `src/AdventureGame` (doors, levers, interactables); `tests/AdventureGame.Tests/DoorTests.cs`, `LeverTests.cs`, `InteractableTests.cs` | Validates preconditions before changing state |
| AGB-RULE-004 | Health bounds, damage/healing application, and defeat check | Implemented & Tested | `src/AdventureGame` (player HP & combat/hazards); `tests/AdventureGame.Tests/PlayerTests.cs`, `GoblinTests.cs` | Keeps HP within valid bounds and triggers defeat at 0 HP |
| AGB-RULE-005 | Victory requires acquiring the treasure in a valid game state | Implemented & Tested | `src/AdventureGame` (treasure & win condition); `tests/AdventureGame.Tests/TakeTests.cs` | Prevents premature or invalid win states |

## Non-Functional Requirements (AGB-NFR-001 to AGB-NFR-006)

| NFR ID | Requirement Summary | Status | Evidence (Code & Tests) | Notes |
| :--- | :--- | :--- | :--- | :--- |
| AGB-NFR-001 | Clean object-oriented design and separation of responsibilities | Implemented & Tested | `src/AdventureGame` (rooms, items, interactables, creatures, commands) | Uses OOP modeling across game domain classes |
| AGB-NFR-002 | Deterministic and repeatable automated test suite | Implemented & Tested | `tests/AdventureGame.Tests` (`dotnet test` — 90/90 tests) | All unit/integration tests pass deterministically |
| AGB-NFR-003 | Reproducible build and execution via .NET CLI | Implemented & Tested | `README.MD`, `src/AdventureGame/*.csproj`, `tests/AdventureGame.Tests/*.csproj` | Verified with `dotnet restore`, `build`, `test`, and `run` |
| AGB-NFR-004 | Clear, readable console feedback for player actions and errors | Implemented & Tested | `src/AdventureGame` (command responses & state messages); `tests/AdventureGame.Tests/CommandDispatchTests.cs` | Communicates outcomes and invalid commands clearly |
| AGB-NFR-005 | Incremental source control history across project milestones | Implemented & Tested | Git branches `lesson-01` through `lesson-10` | Verified via `git ls-remote --heads origin` |
| AGB-NFR-006 | Maintainable codebase with no build artifacts committed | Implemented & Tested | `.gitignore`, `src/AdventureGame`, `tests/AdventureGame.Tests` | Keeps `bin/` and `obj/` ignored in Git |