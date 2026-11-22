using RimWorld;
using RimWorld.Planet;
using System.Collections.Generic;
using System.Reflection;
using Verse;
using Verse.AI.Group;

namespace TradingSpot
{
    public class TradingSpot : Building
    {
        private int count = 0;
        private readonly bool hasHospitality;

        public TradingSpot()
        {
            this.hasHospitality = ModsConfig.IsActive("Orion.Hospitality");
        }

        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            if (respawningAfterLoad)
            {
                return;
            }
            Thing oldSpot = null;
            foreach (Thing spot in map.listerThings.ThingsOfDef(def))
            {
                if (spot != this && spot.Faction?.IsPlayer == true &&
                    (oldSpot == null || spot.thingIDNumber < oldSpot.thingIDNumber))
                {
                    oldSpot = spot;
                }
            }
            if (oldSpot != null)
            {
                oldSpot.Destroy(DestroyMode.Vanish);
                Messages.Message("TradingSpot.AlreadyOnMap".Translate(), MessageTypeDefOf.NegativeEvent,
                    historical: !MultiplayerSession.IsActive);
            }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref count, "TradingSpot.PollTickCount", 0);
        }

        protected override void TickInterval(int delta)
        {
            base.TickInterval(delta);
            this.count += delta;
            if (this.count >= 60)
            {
                this.count = 0;
                List<Lord> lords = base.Map.lordManager.lords;
                IntVec3 position = base.Position;
                foreach (var lord in lords)
                {
                    if (lord.LordJob is LordJob_TradeWithColony || this.CheckVisitor(lord.LordJob))
                    {
                        FieldInfo chillSpotFI = lord.LordJob.GetType().GetField("chillSpot", BindingFlags.Instance | BindingFlags.NonPublic);
                        chillSpotFI?.SetValue(lord.LordJob, position);
                        LordToil curLordToil = lord.CurLordToil;
                        if (curLordToil is LordToil_Travel lordToil_Travel)
                        {
                            if (lordToil_Travel.FlagLoc != position)
                            {
                                lordToil_Travel.SetDestination(position);
                                lordToil_Travel.UpdateAllDuties();
                            }
                        }
                        else if (curLordToil is LordToil_DefendPoint defendPoint && defendPoint.FlagLoc != position)
                        {
                            defendPoint.SetDefendPoint(position);
                            // Virtual dispatch preserves the caravan toil's role-specific duties.
                            defendPoint.UpdateAllDuties();
                        }
                    }
                }
            }
        }

        private bool CheckVisitor(LordJob lordJob)
        {
            if (hasHospitality || lordJob is not LordJob_VisitColony)
                return false;

            return Find.World?.GetComponent<WorldComp>()?.VisitorsGoToTradeSpot ?? Settings.VisitorsGoToTradeSpot;
        }
    }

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
}
