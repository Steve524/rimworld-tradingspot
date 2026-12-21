using RimWorld;
using System.Reflection;
using Verse;
using Verse.AI.Group;

namespace TradingSpot
{
    public class TradingSpot : Building
    {
        private const BindingFlags ChillSpotFlags = BindingFlags.Instance | BindingFlags.NonPublic;
        private static readonly FieldInfo TraderChillSpot = typeof(LordJob_TradeWithColony).GetField("chillSpot", ChillSpotFlags);
        private static readonly FieldInfo VisitorChillSpot = typeof(LordJob_VisitColony).GetField("chillSpot", ChillSpotFlags);
        private static readonly bool hasHospitality = ModsConfig.IsActive("Orion.Hospitality");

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

        protected override void TickInterval(int delta)
        {
            base.TickInterval(delta);
            if (!this.IsHashIntervalTick(60, delta))
            {
                return;
            }
            IntVec3 position = Position;
            foreach (Lord lord in Map.lordManager.lords)
            {
                FieldInfo chillSpot;
                if (lord.LordJob is LordJob_TradeWithColony)
                {
                    chillSpot = TraderChillSpot;
                }
                else if (lord.LordJob is LordJob_VisitColony && VisitorsGoToSpot)
                {
                    chillSpot = VisitorChillSpot;
                }
                else
                {
                    continue;
                }
                chillSpot?.SetValue(lord.LordJob, position);
                LordToil curLordToil = lord.CurLordToil;
                if (curLordToil is LordToil_Travel travel && travel.FlagLoc != position)
                {
                    travel.SetDestination(position);
                    travel.UpdateAllDuties();
                }
                else if (curLordToil is LordToil_DefendPoint defendPoint && defendPoint.FlagLoc != position)
                {
                    defendPoint.SetDefendPoint(position);
                    // Virtual dispatch preserves the caravan toil's role-specific duties.
                    defendPoint.UpdateAllDuties();
                }
            }
        }

        private static bool VisitorsGoToSpot =>
            !hasHospitality && Find.World.GetComponent<WorldComp>().VisitorsGoToTradeSpot;
    }
}
