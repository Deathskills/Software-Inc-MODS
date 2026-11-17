# Computer Manufacturing (prototype 0.1.2)

Design and manufacture the vanilla computers and servers as hardware sold with a Computer operating system.

**This is build step 1 of 5.** It is for testing that the add-ons can be designed and manufactured. Full design: `docs/reference/computer-manufacturing-design.md`.

**A save made with this mod is not expected to load without it.** Test on a new game or a copy of a save.

## What this version does

- Adds four hardware add-ons to Computer operating systems: **Computer**, **Tower server**, **Server rack**, **Big server rack**.
- You design them from the **Computer Manufacturing** button in the bottom bar: pick a Computer operating system (your own or another company's), then the hardware. It opens the vanilla add-on design window. The vanilla add-on button also works on your own operating systems.
- They are built on the vanilla assembly lines.
- A computer's minimum build costs $600 per unit in components. Extra components are required when the operating system has 3D rendering, Network, Wireless, Surround sound, Speech recognition or RGB Lighting.
- Server components cost $1,600 (Tower), $3,200 (Rack) and $10,000 (Big Rack) per unit.
- AI companies cannot develop these add-ons.
- Shows a warning when a game is loaded with the mod active.
- Writes the vanilla store price and unlock year of every computer and server to the game log.

## Not in this version yet

- Moving finished units into your furniture inventory.
- Fixed selling prices and the 80% sales rule (sales follow the vanilla add-on formula for now).
- OS licences, AI server orders and the multiplayer hardware market.

## Requirements

- 0HarmonyLoader (Harmony 2.3.3).

## Install

Copy `ComputerManufacturing.dll`, `meta.tyd` and `README.md` into `<game>\DLLMods\Computer Manufacturing\`.
