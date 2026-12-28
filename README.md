# Is That a Door?

A small, unintrusive mod that answers a simple question for you:

**Is that actually a door?**

- If it is, there's a little dot.
- If it's kickable, there's a boot.
- If it's locked, there's a lock and the name of the key you need.
- If you can unlock it, it's green.

Nice and simple.

## Why?

It's so stupid going through apartments in Streets and having to rub your nose against a door to determine if it's interactable.

Tarkov is full of doors that aren't doors. You run up to one, stare at it, wait for a prompt, and then nothing.

It's a painting of a door. What a silly waste of time.

## Markers

| Marker | Meaning |
|---|---|
| White dot | It opens. |
| Green dot | It's locked, and you have the key on you. |
| Yellow boot | You can kick it open from this side. |
| Red dot | You can only kick it open from the other side. |
| Cyan dot | A switch somewhere else opens it. |
| White lock | It's locked, and you don't own the key. |
| Orange lock | It's locked, and the key is in your stash. |
| Nothing | It's not a door, it's already open, or nothing opens it. |

The key name shows on the door you're facing.

Safes and car trunks that take a key get markers too.

**Is that a jacket?** Hanging jackets that you can search get a white dot. The ones that are only decoration get nothing. Such a silly idea to add some jackets that are searchable and some that are not. 

Markers show within 20 metres and don't show through walls. They hide while you aim, while your inventory is open, and in your hideout.

## Installation

1. Close the game.
2. Extract the zip into your main SPT folder, the one with `EscapeFromTarkov.exe`.
3. Start the game.

To remove the mod, delete `BepInEx/plugins/IsThatADoor.dll`.

Needs SPT 5.0.0. It doesn't work on SPT 4.x, and it's not tested with Fika.

## Settings

Press F12 in the game.

- **Show Door Markers**: turns all markers on or off.
- **Mark Doors**: marks the doors that work. On by default.
- **Mark Fake Doors**: shows a red X on doors that are not doors. Off by default. Garage doors and gates don't get one.
- **Show Key Names**: names the key for the door you face. On by default.
- **Mark Open Doors**: also marks doors that are already open. Off by default.
- **Mark Safes And Car Trunks**: on by default.
- **Mark Jackets**: on by default.
- **Marker Distance**: 5 to 50 metres.

You can also change the size and color of every marker, change the size of the key name, and show a dash instead of the X.

## Building

Building needs the .NET 10 SDK. The project references the BepInEx and interop assemblies from an SPT install. Start the game once first, because BepInEx generates `BepInEx/interop` on first launch.

```
dotnet build -c Release -p:SPTPath=C:\SPT
```

The build does not copy the DLL into the game. It is in `bin/Release/net10.0`.

## Licence

MIT, see `LICENSE`.
