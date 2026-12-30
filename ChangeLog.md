v.0.4.0
- [ApWorld] Added Gadgetsanity
- [ApWorld] Fixed logic for `Buy Personal Upgrade (Treasure Cracker lv.X)` checks
- [ApWorld] Fixed misc logic bugs
- [Client] Updated Melon Loader version from 7.1 to 7.3
- [Client] Added data storage key for current location
- [Client] Disable 7zee patches if not enabled
- [Client] Fixed slime gates checking one region instead of both regions
- [Client] Updated connection UI a little and added trap toggles
- [Client] Improved location scouting and custom assets loading

[//]: # (- [Client] Available 7Zee level items gets hinted)
- [Client] Selecting an item in the personal upgrades menu sends a hint
- [Client] Hinted map markers now get updated on connect
- [Client] Added popup for QoL toggles
- [ApWorld|Client] Moved the `fix_market_rates` yaml setting to an ingame QoL setting

---
v0.3.2
- [ApWorld] Added McGuffin Hunt
- [Client] Updated Item Handler

---
v0.3.1
- [ApWorld] Added Yaml option `market_logic`
- [ApWorld] Updated logic from spreadsheet
- [Client] Failed to load Custom Assets now gets remembered to stop lag during gameplay
- [Client] Fixed a bug that I thought I accounted for with DeathLink  
- [Client] Fixed a bug with location names containing , with the client being weird about it 
- [Client] Autosave ends traps (this is to prevent save errors)
- [Client] Changed how the save error is prevented

---
v0.3.0
- [ApWorld] Reworked the entirety of the logic (thank sterlia for logic 2.0)
- [ApWorld] Added Yaml option `plortsanity`
  - Selling a plort for the first time will send a check
- [ApWorld] Added Yaml option `include_ogden`
  - Include Ogden's Retreat
- [ApWorld] Added Yaml option `include_mochi`
  - Include Mochi's Manor
- [ApWorld] Added Yaml option `include_viktor`
  - Include Viktor's Workshop
- [ApWorld] Added Yaml option `postgame`
  - Include Post-Credit Locations, i.e. Item Vaults
- [ApWorld] Added Yaml option `easy_skips`
  - Enable Skips that many new players end up finding on their first playthrough
- [ApWorld] Added Yaml option `precise_movement`
  - Enable Skips that require tighter movement than average
- [ApWorld] Added Yaml option `dangerous_skips`
  - Enable Skips that have a high chance of taking damage or getting killed
- [ApWorld] Added Yaml option `obscure_locations`
  - Enable Skips that abuse the terrain, usually in unintuitive ways
- [ApWorld] Added Yaml option `largo_jumps`
  - EnableSkips where you jump off a largo midair
- [ApWorld] Added Yaml option `jetpack_boosts`
  - Enable Skips where you use the ability to get rid of jetpack's startup times through careful jumping, allowing for more energy conservation
- [ApWorld] Changed how `treasure_cracker_checks` was checked
- [Client] Added 2 missing note locations
- [Client] You can no longer deposit quantum plorts for the Glass Desert teleporter if you don't have Glass Desert
  - Same goes for the ruins transition door: for honey plorts needing moss blanket, and for rad plorts needing indigo quarry
- [Client] Cleaned up jetpack patch
- [Client] Purchasing Newbucks will no longer cost Newbucks
- [Client] Added a Note Tracker to the UI if you have the Note Goal
- [Client] Made DeathLink/TrapLink check another thing to make sure it doesn't send when its not supposed to 

---
v0.2.4

- [Client] Fixed a bug with DeathLink having delayed deaths
- [Client] Buffed Progressive Market Stonks from +5% to +20%
- [Client] Fixed a bug with 2 missing note locations
- [Client] Support for DeathLink Groups

---
v0.2.3

- [ApWorld] Minor fixes to logic and location names, there are 2 *possible* incompatible locations from worlds generated
  with v0.2.2 due to them previously having an extra space
    - Treasure Pod - Glass Desert Western Ruins
    - Treasure Pod - Glass Desert Leftside Isle
- [Client] (HOPEFULLY) Fixed save errors
- [Client] Extended timeout timer from 4s to 60s
- [Client] Extended the trap delay range from 30s-60s to 12s-60s
- [Client] Fixed a bug where reaching 7Zee lvl 28 would goal regardless of goal type
- [Client] Added version number
- [Client] Fixed Note Goal being susceptible to collect
- [Client] Custom Assets now loads on connect
- [Client] Traplink, added support for the following traps:
    - Banner, Chaser, Clear Image, Disarm, Explosion, Flip Horizontal, Flip Vertical, Frost, Gas, Help, Hey!, Inverted
      Mouse, Mana Drain, Ninja, Person, Reverse Controls, Sandstorm, Teleport, TNT, Tool Swap, Undo, Whirlpool, Zoom In,
      Zoom Out
- [Client] Forgot to implement the functionality of `Give random traps for unknown traps`
- [Client] Made the game tell you when trap linked, and if you have entered an area without an unlock
- [Client] Changed how the mod is structured slightly (in preparation for updating to melon 7.2)
    - IF YOU ARE UPDATING before running the game delete the `Slimipelago.dll` in the
      `Slime Rancher/Mods/SW_CreeperKing.Slimipelago` folder

---
v0.2.2

- [Client] Fixed a bug with options menu not being created correctly if you hadn't played v0.1 or any of the public
  betas
- [Client] Prevented 7zee goal from happening if all the locations were collected
    - this still happens with all notes goal, idk if i will fix/change it

---
v0.2.1

- [Client] Changed teleportation code slightly
- [Client] Changed popup code slightly
- [Client] Prevented traps from activating during time fast forward
- [Client] Deactivates traps when dying
- [Client] Can no longer go into house if a trap is active
- [Client] Changed Camera Flip trap active time from 10s to 20s
- [Client] Added more messages for text trap

---
v0.2

- [Client] Added DeathLink and TrapLink
- [Client] Added Trap effects
- [Client] Fixed a map tracker logic bug
- [Client] Making a new game now re-gives you all your items
- [Client] Intro cutscene no longer plays (had a polite conversation with it using a brick)
- [Client] Changed how AP info and settings are stored
- [Client] You no longer drop items on death
- [Client] Cleaned music rando code and added `Firestorm`
- [Client] Stopped AirNet from taking damage
- [ApWorld] Added credits goal
- [ApWorld] Added some missing locations
- [ApWorld] Fixed 7zee upgrades not respecting 7zee logic
- [ApWorld] Added Traps
- [ApWorld] Added Market Link item

---
v0.1

- Initial Release