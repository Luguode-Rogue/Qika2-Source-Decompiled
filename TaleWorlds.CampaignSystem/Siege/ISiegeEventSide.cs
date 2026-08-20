using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.Siege
{
	// Token: 0x020002EF RID: 751
	public interface ISiegeEventSide
	{
		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x06002922 RID: 10530
		SiegeEvent SiegeEvent { get; }

		// Token: 0x06002923 RID: 10531
		IEnumerable<PartyBase> GetInvolvedPartiesForEventType(MapEvent.BattleTypes mapEventType = MapEvent.BattleTypes.Siege);

		// Token: 0x06002924 RID: 10532
		PartyBase GetNextInvolvedPartyForEventType(ref int partyIndex, MapEvent.BattleTypes mapEventType = MapEvent.BattleTypes.Siege);

		// Token: 0x06002925 RID: 10533
		bool HasInvolvedPartyForEventType(PartyBase party, MapEvent.BattleTypes mapEventType = MapEvent.BattleTypes.Siege);

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x06002926 RID: 10534
		SiegeStrategy SiegeStrategy { get; }

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x06002927 RID: 10535
		BattleSideEnum BattleSide { get; }

		// Token: 0x06002928 RID: 10536
		void OnTroopsKilledOnSide(int killCount);

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x06002929 RID: 10537
		int NumberOfTroopsKilledOnSide { get; }

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x0600292A RID: 10538
		SiegeEvent.SiegeEnginesContainer SiegeEngines { get; }

		// Token: 0x0600292B RID: 10539
		void AddSiegeEngineMissile(SiegeEvent.SiegeEngineMissile missile);

		// Token: 0x0600292C RID: 10540
		void RemoveDeprecatedMissiles();

		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x0600292D RID: 10541
		MBReadOnlyList<SiegeEvent.SiegeEngineMissile> SiegeEngineMissiles { get; }

		// Token: 0x0600292E RID: 10542
		void SetSiegeStrategy(SiegeStrategy strategy);

		// Token: 0x0600292F RID: 10543
		void InitializeSiegeEventSide();

		// Token: 0x06002930 RID: 10544
		void GetAttackTarget(ISiegeEventSide siegeEventSide, SiegeEngineType siegeEngine, int siegeEngineSlot, out SiegeBombardTargets targetType, out int targetIndex);

		// Token: 0x06002931 RID: 10545
		void FinalizeSiegeEvent();
	}
}
