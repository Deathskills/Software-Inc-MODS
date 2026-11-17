# Computer and server manufacturing: design (draft 2, 16 Nov 2026)

Working name: **Computer Manufacturing**. A new DLL mod, separate from the three existing ones. Nothing is built yet. This is the design agreed with Marc on 15 and 16 Nov.

Items marked **(proposed)** are Claude's suggestions that Marc has not confirmed.

## Goal

- Players can design and manufacture the vanilla computers and servers, as hardware sold with their own Computer operating system.
- Players get a cheaper source of computers and servers than the vanilla store: their own production, or another player's in multiplayer.
- No new art. Everything uses furniture, component icons and case designs the game already has.

## What vanilla gives us (read from the game code)

- Console and Phone operating systems are hardware: components, assembly processes, a case design. Computer operating systems are not.
- Add-ons can be hardware, can be limited to one OS category and are sold to the users of the parent product.
- One box is 1,000 units, for software and hardware alike. A component's price is per single unit: each box of a component made costs 1,000 times its price.
- An order's cost is the sum of the components it uses. A component tied to a feature counts only when that feature is in the design.
- An add-on feature can depend on a feature of the parent product, and the design window can force it.
- Computers and servers are furniture. The game has a furniture inventory per player, and items in it are placed for free.
- Vanilla has no automatic furniture upgrade. Its replace tool is manual and buys from the store.
- AI companies have no simulated servers and never buy furniture.
- Software types and their add-ons are stored inside the save.

## Products

Four hardware add-ons on Operating System, Computer category only:

| Add-on | Gives this furniture |
|---|---|
| Computer | The best vanilla computer unlocked when the product is designed: Old Computer, 90s Computer, Laptop, Modern Computer, RGB Computer or HoloComputer |
| Tower server | Tower |
| Server rack | Rack |
| Big server rack | Big Rack |

- Small Server and Medium Server cannot be made.
- A server design is available once its vanilla furniture is unlocked.
- A product keeps the model it was designed as. A computer designed as an Old Computer always gives an Old Computer. To get a newer model, design a new product. Player-made units never upgrade by themselves.
- A player can make the add-on for a Computer OS owned by an AI company, not only for their own. The OS licences for those units are paid to the AI owner. **(proposed)** The same holds for another player's OS in multiplayer. Marc's test on 16 Nov showed the vanilla "develop add-on" button is not offered on a product the player does not own (it is a player-only button in the game's UI; the first code reading missed this). The add-on design window itself has no ownership check. So since prototype 0.1.1 the mod has its own bottom-bar button: pick any Computer OS on the market, then the hardware, and the vanilla design window opens for it. Whether development, release and sales then work for an OS the player does not own is not yet tried in game.
- Only players can make these. AI companies are blocked from developing them (one small Harmony prefix on the AI add-on creation).
- Manufacturing uses the vanilla assembly lines, print orders, stock and boxes, unchanged.

## Prices

Selling prices are fixed, set by Marc. Server prices are 80% of the vanilla store price. Production cost is the fixed cost of the components, not a share of the selling price. The large margin is intended: a factory at scale needs hundreds of millions in stock and tens of millions in infrastructure.

| Model | Production cost, minimum build | Selling price | Vanilla store price |
|---|---|---|---|
| Old Computer | $600 | $1,200 | read by the prototype |
| 90s Computer | $600 | $1,550 | read by the prototype |
| Laptop | $600 | $1,250 | read by the prototype |
| Modern Computer | $600 | $1,600 | read by the prototype |
| RGB Computer | $600 | $1,650 | read by the prototype |
| HoloComputer | $600 | $1,700 | read by the prototype |
| Tower | $1,600 | $3,200 | $4,000 |
| Rack | $3,200 | $6,400 | $8,000 |
| Big Rack | $10,000 | $20,000 | $25,000 |

**(proposed)** All six computer models use the same component prices, so the minimum build always costs $600 and the margin grows with newer models.

The vanilla store stays as it is. A player can always buy there at full price.

## Components

### Computer, minimum build (always included)

| Component | Icon | Cost per unit |
|---|---|---|
| Case | PlasticCase | $30 |
| Motherboard | PCB | $72 |
| Processor | Microchip | $132 |
| Memory | Microchip | $60 |
| Power supply | Battery | $36 |
| Monitor | LCD | $108 |
| Keyboard and mouse | Joystick | $24 |
| Hard drive | Harddrive | $72 |
| Disk drive | Harddrive | $36 |
| Sound card | Speaker | $30 |
| **Total** | | **$600** |

### Computer, components required by OS features

If the parent OS has the feature, the component is required. They raise the production cost only; the selling price stays fixed.

| OS feature | Component | Icon | Cost per unit **(proposed)** |
|---|---|---|---|
| 3D rendering | Graphics card | Microchip | $72 |
| Network | Network card | USB | $24 |
| Wireless | Wireless card | Antenna | $24 |
| Surround sound | Speakers | Speaker | $18 |
| Speech recognition | Microphone | Speaker | $12 |
| RGB Lighting | RGB lighting | LED | $12 |

A computer with every extra costs $762 to make.

No graphics card before the Laptop is unlocked. The mod enforces this itself, because "3D rendering" can unlock earlier than the Laptop.

### Servers

Three separate designs with the same eight parts.

| Component | Icon | Tower | Rack | Big Rack |
|---|---|---|---|---|
| Case | PlasticCase | $128 | $256 | $800 |
| Motherboard | PCB | $240 | $480 | $1,500 |
| Processor | Microchip | $400 | $800 | $2,500 |
| Memory | Microchip | $240 | $480 | $1,500 |
| Power supply | Battery | $128 | $256 | $800 |
| Hard drive | Harddrive | $240 | $480 | $1,500 |
| Network card | USB | $128 | $256 | $800 |
| Cooling | Thermostat | $96 | $192 | $600 |
| **Total** | | **$1,600** | **$3,200** | **$10,000** |

## Sales to the public

How vanilla sells an add-on (read from the code):

- Total sales can never pass the parent OS's active users times the add-on's "per user" value.
- The daily rate follows the parent OS's own unit sales, times "per user", the quality of both products and a price penalty against the ideal price.
- Sales are halved when the parent OS is subscription based.

Design (Marc, 16 Nov): the mod replaces that formula for its own add-ons.

- **80% of OS buyers also buy the computer.** Each day, computer sales are 80% of the parent OS's unit sales that day, limited by the stock on hand.
- **Quality does not matter.** It is a manufactured device: neither the add-on's quality nor its age changes the 80%. The add-on is a revenue bonus for the OS, with low development effort and high financial requirements.
- The selling price is fixed, so there is no price penalty.
- **(proposed)** If several players make a computer for the same OS, they share the 80% equally among those with stock.
- The add-on uses the marketing of its OS. The mod keeps the add-on's awareness equal to the parent OS's awareness, so it needs no marketing of its own. Confirmed in the prototype.
- OS sales do not depend on the add-on. An OS without a computer add-on, from a player or an AI company, sells exactly as in vanilla.

## Own use

- One unit of stock is one computer or server.
- A window lets the player move finished units from stock into the furniture inventory, as the matching vanilla furniture.

## OS licences

Every computer or server a company acquires needs one licence of a Computer OS. This applies to player-made units and to vanilla store purchases.

- A unit running the company's own OS: the licence is free.
- A unit bought from another player: the buyer pays the unit price plus the OS price. The OS price goes to the OS owner and counts as an OS sale.
- 100 servers from another player means 100 servers and 100 licences.
- The licence is paid once, when the unit is acquired. Placing it from the inventory, moving it or selling it changes nothing.
- **Vanilla store purchases** come with the most feature-complete Computer OS on the market. Its owner is paid the licence. If that is the buyer's own OS, it is free. If no Computer OS exists yet, no licence is needed.
- **Subscription OS (proposed):** the licence is 12 months of the subscription fee, paid once. Vanilla already counts a boxed copy of subscription software as 12 months.
- **(proposed)** Furniture already owned when the mod is first loaded needs no licence.

How store purchases are caught: vanilla buys furniture in several places (build, room clone, blueprint, replace tool). The mod does not patch them. It counts the company's computers and servers once a day and charges licences for any increase that did not come from its own windows.

## Buying from another player (multiplayer)

- A "Hardware market" window lists every player's computer and server products with stock, price and the OS licence price.
- The buyer enters a quantity and confirms. The buyer pays, the seller's stock goes down, the seller is paid, and the units appear in the buyer's furniture inventory.
- The host checks stock and money before the trade happens.
- Messages use the game's mod messaging, the same approach as ISP Business agreements. Stock changes go through the game's own stock method, which sends the vanilla network message. The mod stays inside the security check.
- All players need the same version of the mod. The mod checks its own protocol version.

## AI companies as customers

AI companies cannot make these products, but they buy them.

- **Computers:** sold to the users of the player's OS, as above.
- **Servers:** each AI product that runs on the player's OS, needs servers and is not hosted by a player places an order. The order is the product's bandwidth divided by the server's capacity, and it grows with the product's load.
- They buy from the player only if the player has stock. Otherwise they pay the vanilla store price and the player gets nothing.
- Each server sold this way also sells one OS licence.

## Saves

- A save made with this mod is not expected to load without it. That is accepted.
- The mod shows a warning when a game is loaded with it active, saying so.
- Mod state is stored as primitives and text with the key prefix `CM_`.

## Fit with the other mods

- Server Hosting Business and ISP Business: no change. Player-made servers are the same vanilla furniture with the same capacity.
- MegaMod Data: its Computer OS category is not hardware, so the add-ons attach the same way. Its "Tower" and "Rack Cabinet" case designs can be used for the product look when it is loaded. Its own "Server" OS category is left alone.
- Harmony: prefix and postfix only, unique ID, no patch on any method the other two mods rely on.

## Code checks (16 Nov)

| Check | Result |
|---|---|
| Add-on sales formula | Read. See "Sales to the public". |
| Components tied to parent OS features | Supported by vanilla in two steps: an add-on feature depends on an OS feature, and a component depends on that add-on feature. How the forced flag behaves in the design window is confirmed in the prototype. |
| Store purchase point | Several code paths. Solved by the daily count, no patch. |
| Adding add-ons to a loaded game | The game's methods to rebuild the manufacturing icon atlas and hardware dependencies are public. |
| Taking units out of stock in multiplayer | The game's stock setter sends the vanilla network message itself. |
| Auto-upgrade | Vanilla has none. |
| Subscription OS | Supported by vanilla as a flag on the product. |
| Store prices and unlock years of the computers and servers | Not readable from code: they are inside the game's asset files. The prototype logs them. |

## Build order (proposed)

1. Prototype: the four add-ons, components, manufacturing, and a log of the vanilla prices and unlock years. Single player.
2. Own use window and the fixed prices.
3. OS licences.
4. AI server orders.
5. Multiplayer hardware market.
