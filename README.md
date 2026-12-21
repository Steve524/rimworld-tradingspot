![Trading Spot for RimWorld 1.7](banner.png)

# <img src="icon.png" width="72" alt=""> Trading Spot

Place one Trading Spot per map to give traders and caravans a place to gather. You can also send visitors there by enabling the option in the mod settings.

Requires RimWorld 1.7 and [Harmony](https://github.com/pardeike/HarmonyRimWorld) (`brrainz.harmony`).

**Steam Workshop:** [Trading Spot (Continued)](https://steamcommunity.com/sharedfiles/filedetails/?id=3860160432)

## Existing saves

Replace the old Trading Spot mod in your mod list. If RimWorld shows a mod-mismatch dialog when you open your save, choose **Load anyway**. Trading Spot settings reset to their defaults.

## Multiplayer

Trading Spot is designed to keep game state in sync in Multiplayer. Runtime testing is pending Multiplayer's RimWorld 1.7 update.

## Building

You need the .NET 10 SDK (`dotnet` on your PATH). Run this from the repo root:

```powershell
dotnet build Source/TradingSpot.csproj -c Release
```

The build uses `0MultiplayerAPI.dll` from the game's `Mods\Multiplayer` folder. The compiled mod DLL goes in `1.7/Assemblies/`.

It defaults to the standard Steam install path (`C:\Program Files (x86)\Steam\steamapps\common\RimWorld`). If your RimWorld is installed elsewhere, pass its path:

```powershell
dotnet build Source/TradingSpot.csproj -c Release -p:Game="D:\SteamLibrary\steamapps\common\RimWorld"
```

## Credits

TheUbie created Trading Spot. Kiame Vivacity maintained the upstream version. GMT (Grizzlemethis) supplied the T-Post art and building definition values through the Workshop fork. Steve524 updated the mod for RimWorld 1.7. [Kiame Vivacity's repository](https://github.com/KiameV/rimworld-tradingspot) · [GMT's Workshop fork](https://steamcommunity.com/sharedfiles/filedetails/?id=2874517333)
