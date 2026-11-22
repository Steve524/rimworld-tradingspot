using HarmonyLib;
using RimWorld;
using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;
using Verse;

namespace TradingSpot
{
    [StaticConstructorOnStartup]
    class Main
    {
        static Main()
        {
            var harmony = new Harmony("com.tradingspot.rimworld.mod");
            harmony.PatchAll(Assembly.GetExecutingAssembly());
        }
    }

    public class SettingsController : Mod
    {
        public SettingsController(ModContentPack content) : base(content)
        {
            base.GetSettings<Settings>();
        }

        public override string SettingsCategory()
        {
            return "TradingSpot".Translate();
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            Listing_Standard l = new Listing_Standard();
            l.Begin(new Rect(inRect.x, inRect.y, 300, 100));
            l.CheckboxLabeled("TradingSpot.VisitorsGoToTradeSpot".Translate(), ref Settings.VisitorsGoToTradeSpot);
            l.CheckboxLabeled("TradingSpot.RequiresWorkToPlace".Translate(), ref Settings.RequiresWorkToPlace);
            l.End();
        }

        public override void WriteSettings()
        {
            base.WriteSettings();

            // During Multiplayer, local edits only affect preferences for future worlds.
            var worldSettings = Current.Game?.World?.GetComponent<WorldComp>();
            if (worldSettings != null && !MultiplayerSession.IsActive)
                worldSettings.ApplyLocalPreferences();
        }
    }

    internal static class MultiplayerSession
    {
        private const int SessionDetectionWarningKey = 0x17971C06;

        internal static bool IsActive
        {
            get
            {
                if (!ModsConfig.IsActive("rwmt.Multiplayer"))
                    return false;

                try
                {
                    return IsSessionActive();
                }
                catch (Exception)
                {
                    // The MP API's static constructor logs a broken bridge and leaves Sync null.
                    // A throw means the bridge is unavailable. Keep live settings in MP-enabled single-player.
                    Log.WarningOnce("Trading Spot: Multiplayer session detection failed. Assuming single-player rules.",
                        SessionDetectionWarningKey);
                    return false;
                }
            }
        }

        // Keep the optional assembly reference out of code the runtime compiles without Multiplayer.
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool IsSessionActive() => Multiplayer.API.MP.IsInMultiplayer;
    }

    public class Settings : ModSettings
    {
        public static bool VisitorsGoToTradeSpot = true;
        public static bool RequiresWorkToPlace = true;

        public override void ExposeData()
        {
            base.ExposeData();

            Scribe_Values.Look<bool>(ref VisitorsGoToTradeSpot, "TradingSpot.VisitorsGotoTradeSpot", true, false);
            Scribe_Values.Look<bool>(ref RequiresWorkToPlace, "TradingSpot.RequiresWorkToPlace", true, false);
        }

        internal static void ApplyWorkSetting(bool requiresWorkToPlace)
        {
            if (DefOf.TradingSpot == null)
                return;

            foreach (var s in DefOf.TradingSpot.statBases)
            {
                if (s.stat == StatDefOf.WorkToBuild)
                {
                    s.value = requiresWorkToPlace ? 20 : 0;
                    break;
                }
            }
        }
    }

    [RimWorld.DefOf]
    public static class DefOf
    {
        public static ThingDef TradingSpot;
    }
}
