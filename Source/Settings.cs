﻿using RimWorld;
using RimWorld.Planet;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using Verse;

namespace TradingSpot
{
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
            DefOf.TradingSpot.SetStatBaseValue(StatDefOf.WorkToBuild, requiresWorkToPlace ? 20 : 0);
        }
    }

    // The world's settings snapshot. Single-player follows local preferences; Multiplayer keeps one shared copy.
    public class WorldComp : WorldComponent
    {
        private bool visitorsGoToTradeSpot = true;
        private bool requiresWorkToPlace = true;
        private bool settingsInitialized;

        internal bool VisitorsGoToTradeSpot => visitorsGoToTradeSpot;

        public WorldComp(World world) : base(world) { }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref visitorsGoToTradeSpot, "TradingSpot.SessionVisitorsGoToTradeSpot", true);
            Scribe_Values.Look(ref requiresWorkToPlace, "TradingSpot.SessionRequiresWorkToPlace", true);
            Scribe_Values.Look(ref settingsInitialized, "TradingSpot.SessionSettingsInitialized", false);
        }

        public override void FinalizeInit(bool fromLoad)
        {
            base.FinalizeInit(fromLoad);

            // No MP session: both initialized and uninitialized worlds apply local preferences.
            // Active MP session: initialized worlds keep the snapshot, uninitialized worlds use shared defaults.
            if (!MultiplayerSession.IsActive)
            {
                ApplyLocalPreferences();
                return;
            }

            if (!settingsInitialized)
            {
                visitorsGoToTradeSpot = true;
                requiresWorkToPlace = true;
                settingsInitialized = true;
            }

            Settings.ApplyWorkSetting(requiresWorkToPlace);
        }

        internal void ApplyLocalPreferences()
        {
            visitorsGoToTradeSpot = Settings.VisitorsGoToTradeSpot;
            requiresWorkToPlace = Settings.RequiresWorkToPlace;
            settingsInitialized = true;
            Settings.ApplyWorkSetting(requiresWorkToPlace);
        }
    }

    [RimWorld.DefOf]
    public static class DefOf
    {
        public static ThingDef TradingSpot;
    }
}
