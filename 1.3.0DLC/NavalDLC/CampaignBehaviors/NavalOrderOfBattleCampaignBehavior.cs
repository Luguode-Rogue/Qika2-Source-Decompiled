using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.SaveSystem;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000173 RID: 371
	public class NavalOrderOfBattleCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x0600187A RID: 6266 RVA: 0x000AAD9B File Offset: 0x000A8F9B
		public NavalOrderOfBattleCampaignBehavior()
		{
			this._navalBattleFormationInfos = new List<NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData>();
			this._navalBattleArmyFormationInfos = new List<NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData>();
		}

		// Token: 0x0600187B RID: 6267 RVA: 0x000AADB9 File Offset: 0x000A8FB9
		public override void RegisterEvents()
		{
			CampaignEvents.OnShipDestroyedEvent.AddNonSerializedListener(this, new Action<PartyBase, Ship, DestroyShipAction.ShipDestroyDetail>(this.OnShipDestroyed));
			CampaignEvents.OnHeroUnregisteredEvent.AddNonSerializedListener(this, new Action<Hero>(this.OnHeroUnregistered));
		}

		// Token: 0x0600187C RID: 6268 RVA: 0x000AADE9 File Offset: 0x000A8FE9
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<List<NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData>>("_navalBattleFormationInfos", ref this._navalBattleFormationInfos);
			dataStore.SyncData<List<NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData>>("_navalArmyBattleFormationInfos", ref this._navalBattleArmyFormationInfos);
		}

		// Token: 0x0600187D RID: 6269 RVA: 0x000AAE0F File Offset: 0x000A900F
		public NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData GetFormationDataAtIndex(int formationIndex, bool isInArmy)
		{
			if (isInArmy)
			{
				if (this._navalBattleArmyFormationInfos.Count > formationIndex)
				{
					return this._navalBattleArmyFormationInfos[formationIndex];
				}
				return null;
			}
			else
			{
				if (this._navalBattleFormationInfos.Count > formationIndex)
				{
					return this._navalBattleFormationInfos[formationIndex];
				}
				return null;
			}
		}

		// Token: 0x0600187E RID: 6270 RVA: 0x000AAE4D File Offset: 0x000A904D
		public void SetFormationInfos(List<NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData> formationInfos, bool isInArmy)
		{
			if (isInArmy)
			{
				this._navalBattleArmyFormationInfos = new List<NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData>(formationInfos);
				return;
			}
			this._navalBattleFormationInfos = new List<NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData>(formationInfos);
		}

		// Token: 0x0600187F RID: 6271 RVA: 0x000AAE6C File Offset: 0x000A906C
		private void OnShipDestroyed(PartyBase owner, Ship ship, DestroyShipAction.ShipDestroyDetail detail)
		{
			for (int i = this._navalBattleFormationInfos.Count - 1; i >= 0; i--)
			{
				if (this._navalBattleFormationInfos[i].Ship == ship)
				{
					this._navalBattleFormationInfos.RemoveAt(i);
				}
			}
			for (int j = this._navalBattleArmyFormationInfos.Count - 1; j >= 0; j--)
			{
				if (this._navalBattleArmyFormationInfos[j].Ship == ship)
				{
					this._navalBattleArmyFormationInfos.RemoveAt(j);
				}
			}
		}

		// Token: 0x06001880 RID: 6272 RVA: 0x000AAEEC File Offset: 0x000A90EC
		private void OnHeroUnregistered(Hero hero)
		{
			for (int i = this._navalBattleFormationInfos.Count - 1; i >= 0; i--)
			{
				NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData navalOrderOfBattleFormationData = this._navalBattleFormationInfos[i];
				if (navalOrderOfBattleFormationData.Captain == hero)
				{
					this._navalBattleFormationInfos[i] = new NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData(null, navalOrderOfBattleFormationData.Ship, navalOrderOfBattleFormationData.FormationClass, navalOrderOfBattleFormationData.Filters);
				}
			}
			for (int j = this._navalBattleArmyFormationInfos.Count - 1; j >= 0; j--)
			{
				NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData navalOrderOfBattleFormationData2 = this._navalBattleArmyFormationInfos[j];
				if (navalOrderOfBattleFormationData2.Captain == hero)
				{
					this._navalBattleArmyFormationInfos[j] = new NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData(null, navalOrderOfBattleFormationData2.Ship, navalOrderOfBattleFormationData2.FormationClass, navalOrderOfBattleFormationData2.Filters);
				}
			}
		}

		// Token: 0x04000C6A RID: 3178
		private List<NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData> _navalBattleFormationInfos;

		// Token: 0x04000C6B RID: 3179
		private List<NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData> _navalBattleArmyFormationInfos;

		// Token: 0x020002B3 RID: 691
		public class NavalOrderOfBattleFormationData
		{
			// Token: 0x06001E5A RID: 7770 RVA: 0x000C40DC File Offset: 0x000C22DC
			public NavalOrderOfBattleFormationData(Hero captain, Ship ship, DeploymentFormationClass formationClass, Dictionary<FormationFilterType, bool> filters)
			{
				this.Captain = captain;
				this.Ship = ship;
				this.FormationClass = formationClass;
				this.Filters = new Dictionary<FormationFilterType, bool>();
				foreach (FormationFilterType key in filters.Keys)
				{
					this.Filters.Add(key, filters[key]);
				}
			}

			// Token: 0x0400127C RID: 4732
			[SaveableField(1)]
			public readonly Hero Captain;

			// Token: 0x0400127D RID: 4733
			[SaveableField(2)]
			public readonly Ship Ship;

			// Token: 0x0400127E RID: 4734
			[SaveableField(3)]
			public readonly DeploymentFormationClass FormationClass;

			// Token: 0x0400127F RID: 4735
			[SaveableField(4)]
			public readonly Dictionary<FormationFilterType, bool> Filters;
		}
	}
}
