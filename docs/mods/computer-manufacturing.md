# Computer Manufacturing

New mod, started 16 Nov 2026. Design: [../reference/computer-manufacturing-design.md](../reference/computer-manufacturing-design.md).

## Status

**Prototype 0.1.2 (build step 1 of 5). Built, security check passed.**

- Source in `Computer Manufacturing/src/` (`Catalog.cs` data, `Mod.cs` setup, `Launcher.cs` bottom-bar button, `Patches.cs` Harmony). No DLL in the repo.
- Installed on the 4090 on 16 Nov 2026 (`a78f93df…fda7`). Earlier builds are in `ModBackups\Computer Manufacturing pre-0.1.1\` and `pre-0.1.2\`. Not on the laptop.
- A new DLL mod is off until it is ticked in the game options; the first tests ran with the mod off.
- 0.1.1 in game (Marc, 16 Nov): mod active, bottom-bar button works, but the add-ons were not added: the game loader requires a `NameGenerator` node (and a `Features` list, found offline). 0.1.2 adds both.
- Offline test (scratch script, not in the repo): builds an empty `SoftwareType` in PowerShell and runs the real `SoftwareAddOn` and `Manufacturing` constructors on the generated TyD. All four pass in 0.1.2.
- 0.1.0 in game (Marc, 16 Nov): the mod loads, but the vanilla add-on button is not offered on an OS the player does not own. 0.1.1 adds the bottom-bar button for that. 0.1.1 is not yet run in game.

## How it works

- On a new game or loaded save, `Setup.AddAddOns` adds four add-ons to the "Operating System" software type if they are not already there. Software types are stored in the save, so a loaded save already has them.
- Each add-on is written as TyD text (`Catalog.ToTyd`) and built by the game's own loader (`SoftwareAddOn(SoftwareType, TydCollection, string, string)`).
- The game marks an add-on as hardware only when its OS category is hardware. Computer is not, so the mod sets `Hardware` and `Manufacturing` itself. These fields and `SoftwareType.AddOns` are read-only in code; `HarmonyLib.Traverse` sets them, so the DLL has no `System.Reflection` reference.
- `AddOns` is replaced by a new dictionary in one step, because the market simulation reads it on another thread.
- After adding: `SoftwareType.UpdateID` gives the new add-ons their IDs, and the manufacturing icon atlas is destroyed and flagged so the game rebuilds it.

## Harmony patches

| Method | Patch | Why |
|---|---|---|
| `SimulatedCompany.CreateAddonPrototype` (private) | Prefix | AI companies cannot develop the mod's add-ons. |
| `SoftwareType.GetAddon(uint)` | Postfix | Finds the mod's add-ons when the game's private lookup cache was built before they were added. |

Neither is patched by ISP Business or Server Hosting Business.

## To check in the first game test

1. The add-on button on a Computer OS offers the four add-ons, and the design window opens.
2. Components required by OS features are forced in the design.
3. Assembly lines build the components and the final product; boxes show icons.
4. A save and reload keeps the add-ons and any product made.
5. The log lists the vanilla computers and servers with price and unlock year (needed for the selling prices and the model rule).
6. No errors from the market simulation with a hardware add-on on a non-hardware OS category. This is the main risk: vanilla never has this combination.

## Next build steps

2. Own-use window and fixed selling prices.
3. OS licences.
4. AI server orders.
5. Multiplayer hardware market.
