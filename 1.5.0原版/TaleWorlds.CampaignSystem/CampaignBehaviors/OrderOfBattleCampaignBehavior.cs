using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.SaveSystem;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x02000441 RID: 1089
	public class OrderOfBattleCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06004610 RID: 17936 RVA: 0x00154AC0 File Offset: 0x00152CC0
		public OrderOfBattleCampaignBehavior()
		{
			this._siegeFormationInfos = new List<OrderOfBattleCampaignBehavior.OrderOfBattleFormationData>();
			this._siegeArmyFormationInfos = new List<OrderOfBattleCampaignBehavior.OrderOfBattleFormationData>();
			this._fieldBattleFormationInfos = new List<OrderOfBattleCampaignBehavior.OrderOfBattleFormationData>();
			this._fieldBattleArmyFormationInfos = new List<OrderOfBattleCampaignBehavior.OrderOfBattleFormationData>();
		}

		// Token: 0x06004611 RID: 17937 RVA: 0x00154AF4 File Offset: 0x00152CF4
		public override void RegisterEvents()
		{
			CampaignEvents.OnHeroUnregisteredEvent.AddNonSerializedListener(this, new Action<Hero>(this.OnHeroUnregistered));
		}

		// Token: 0x06004612 RID: 17938 RVA: 0x00154B10 File Offset: 0x00152D10
		public override void SyncData(IDataStore dataStore)
		{
			if (dataStore.SyncData<List<OrderOfBattleCampaignBehavior.OrderOfBattleFormationData>>("_siegeFormationInfos", ref this._siegeFormationInfos) && this._siegeFormationInfos == null)
			{
				this._siegeFormationInfos = new List<OrderOfBattleCampaignBehavior.OrderOfBattleFormationData>();
			}
			if (dataStore.SyncData<List<OrderOfBattleCampaignBehavior.OrderOfBattleFormationData>>("_siegeArmyFormationInfos", ref this._siegeArmyFormationInfos) && this._siegeArmyFormationInfos == null)
			{
				this._siegeArmyFormationInfos = new List<OrderOfBattleCampaignBehavior.OrderOfBattleFormationData>();
			}
			if (dataStore.SyncData<List<OrderOfBattleCampaignBehavior.OrderOfBattleFormationData>>("_formationInfos", ref this._fieldBattleFormationInfos) && this._fieldBattleFormationInfos == null)
			{
				this._fieldBattleFormationInfos = new List<OrderOfBattleCampaignBehavior.OrderOfBattleFormationData>();
			}
			if (dataStore.SyncData<List<OrderOfBattleCampaignBehavior.OrderOfBattleFormationData>>("_fieldBattleArmyFormationInfos", ref this._fieldBattleArmyFormationInfos) && this._fieldBattleArmyFormationInfos == null)
			{
				this._fieldBattleArmyFormationInfos = new List<OrderOfBattleCampaignBehavior.OrderOfBattleFormationData>();
			}
		}

		// Token: 0x06004613 RID: 17939 RVA: 0x00154BB8 File Offset: 0x00152DB8
		public OrderOfBattleCampaignBehavior.OrderOfBattleFormationData GetFormationDataAtIndex(int formationIndex, bool isSiegeBattle, bool isInArmy)
		{
			if (isSiegeBattle)
			{
				if (isInArmy)
				{
					if (this._siegeArmyFormationInfos.Count > formationIndex)
					{
						return this._siegeArmyFormationInfos[formationIndex];
					}
					return null;
				}
				else
				{
					if (this._siegeFormationInfos.Count > formationIndex)
					{
						return this._siegeFormationInfos[formationIndex];
					}
					return null;
				}
			}
			else if (isInArmy)
			{
				if (this._fieldBattleArmyFormationInfos.Count > formationIndex)
				{
					return this._fieldBattleArmyFormationInfos[formationIndex];
				}
				return null;
			}
			else
			{
				if (this._fieldBattleFormationInfos.Count > formationIndex)
				{
					return this._fieldBattleFormationInfos[formationIndex];
				}
				return null;
			}
		}

		// Token: 0x06004614 RID: 17940 RVA: 0x00154C41 File Offset: 0x00152E41
		public void SetFormationInfos(List<OrderOfBattleCampaignBehavior.OrderOfBattleFormationData> formationInfos, bool isSiegeBattle, bool isInArmy)
		{
			if (isSiegeBattle)
			{
				if (isInArmy)
				{
					this._siegeArmyFormationInfos = new List<OrderOfBattleCampaignBehavior.OrderOfBattleFormationData>(formationInfos);
					return;
				}
				this._siegeFormationInfos = new List<OrderOfBattleCampaignBehavior.OrderOfBattleFormationData>(formationInfos);
				return;
			}
			else
			{
				if (isInArmy)
				{
					this._fieldBattleArmyFormationInfos = new List<OrderOfBattleCampaignBehavior.OrderOfBattleFormationData>(formationInfos);
					return;
				}
				this._fieldBattleFormationInfos = new List<OrderOfBattleCampaignBehavior.OrderOfBattleFormationData>(formationInfos);
				return;
			}
		}

		// Token: 0x06004615 RID: 17941 RVA: 0x00154C80 File Offset: 0x00152E80
		private void OnHeroUnregistered(Hero hero)
		{
			int i = this._siegeFormationInfos.Count - 1;
			Func<Hero, bool> <>9__0;
			while (i >= 0)
			{
				OrderOfBattleCampaignBehavior.OrderOfBattleFormationData orderOfBattleFormationData = this._siegeFormationInfos[i];
				if (orderOfBattleFormationData.Captain == hero)
				{
					goto IL_55;
				}
				Hero[] heroTroops = orderOfBattleFormationData.HeroTroops;
				if (heroTroops != null && heroTroops.Contains(hero))
				{
					goto IL_55;
				}
				IL_D3:
				i--;
				continue;
				IL_55:
				Hero[] heroTroops2 = orderOfBattleFormationData.HeroTroops;
				Hero[] array;
				if (heroTroops2 == null)
				{
					array = null;
				}
				else
				{
					Func<Hero, bool> predicate;
					if ((predicate = <>9__0) == null)
					{
						predicate = (<>9__0 = ((Hero t) => t != hero));
					}
					array = heroTroops2.Where(predicate).ToArray<Hero>();
				}
				Hero[] heroTroops3 = array;
				Hero captain = (orderOfBattleFormationData.Captain == hero) ? null : orderOfBattleFormationData.Captain;
				this._siegeFormationInfos[i] = new OrderOfBattleCampaignBehavior.OrderOfBattleFormationData(captain, heroTroops3, orderOfBattleFormationData.FormationClass, orderOfBattleFormationData.PrimaryClassWeight, orderOfBattleFormationData.SecondaryClassWeight, orderOfBattleFormationData.Filters);
				goto IL_D3;
			}
			int j = this._fieldBattleFormationInfos.Count - 1;
			Func<Hero, bool> <>9__1;
			while (j >= 0)
			{
				OrderOfBattleCampaignBehavior.OrderOfBattleFormationData orderOfBattleFormationData2 = this._fieldBattleFormationInfos[j];
				if (orderOfBattleFormationData2.Captain == hero)
				{
					goto IL_12E;
				}
				Hero[] heroTroops4 = orderOfBattleFormationData2.HeroTroops;
				if (heroTroops4 != null && heroTroops4.Contains(hero))
				{
					goto IL_12E;
				}
				IL_1B6:
				j--;
				continue;
				IL_12E:
				Hero[] heroTroops5 = orderOfBattleFormationData2.HeroTroops;
				Hero[] array2;
				if (heroTroops5 == null)
				{
					array2 = null;
				}
				else
				{
					Func<Hero, bool> predicate2;
					if ((predicate2 = <>9__1) == null)
					{
						predicate2 = (<>9__1 = ((Hero t) => t != hero));
					}
					array2 = heroTroops5.Where(predicate2).ToArray<Hero>();
				}
				Hero[] heroTroops6 = array2;
				Hero captain2 = (orderOfBattleFormationData2.Captain == hero) ? null : orderOfBattleFormationData2.Captain;
				this._fieldBattleFormationInfos[j] = new OrderOfBattleCampaignBehavior.OrderOfBattleFormationData(captain2, heroTroops6, orderOfBattleFormationData2.FormationClass, orderOfBattleFormationData2.PrimaryClassWeight, orderOfBattleFormationData2.SecondaryClassWeight, orderOfBattleFormationData2.Filters);
				goto IL_1B6;
			}
		}

		// Token: 0x0400141F RID: 5151
		private List<OrderOfBattleCampaignBehavior.OrderOfBattleFormationData> _siegeFormationInfos;

		// Token: 0x04001420 RID: 5152
		private List<OrderOfBattleCampaignBehavior.OrderOfBattleFormationData> _siegeArmyFormationInfos;

		// Token: 0x04001421 RID: 5153
		private List<OrderOfBattleCampaignBehavior.OrderOfBattleFormationData> _fieldBattleFormationInfos;

		// Token: 0x04001422 RID: 5154
		private List<OrderOfBattleCampaignBehavior.OrderOfBattleFormationData> _fieldBattleArmyFormationInfos;

		// Token: 0x02000876 RID: 2166
		public class OrderOfBattleFormationData
		{
			// Token: 0x06006AFD RID: 27389 RVA: 0x001DA194 File Offset: 0x001D8394
			public OrderOfBattleFormationData(Hero captain, Hero[] heroTroops, DeploymentFormationClass formationClass, int primaryWeight, int secondaryWeight, Dictionary<FormationFilterType, bool> filters)
			{
				this.Captain = captain;
				this.HeroTroops = heroTroops;
				this.FormationClass = formationClass;
				this.PrimaryClassWeight = primaryWeight;
				this.SecondaryClassWeight = secondaryWeight;
				this.Filters = new Dictionary<FormationFilterType, bool>();
				foreach (FormationFilterType key in filters.Keys)
				{
					this.Filters.Add(key, filters[key]);
				}
			}

			// Token: 0x06006AFE RID: 27390 RVA: 0x001DA22C File Offset: 0x001D842C
			internal static void AutoGeneratedStaticCollectObjectsOrderOfBattleFormationData(object o, List<object> collectedObjects)
			{
				((OrderOfBattleCampaignBehavior.OrderOfBattleFormationData)o).AutoGeneratedInstanceCollectObjects(collectedObjects);
			}

			// Token: 0x06006AFF RID: 27391 RVA: 0x001DA23A File Offset: 0x001D843A
			protected virtual void AutoGeneratedInstanceCollectObjects(List<object> collectedObjects)
			{
				collectedObjects.Add(this.Captain);
				collectedObjects.Add(this.Filters);
				collectedObjects.Add(this.HeroTroops);
			}

			// Token: 0x06006B00 RID: 27392 RVA: 0x001DA260 File Offset: 0x001D8460
			internal static object AutoGeneratedGetMemberValueCaptain(object o)
			{
				return ((OrderOfBattleCampaignBehavior.OrderOfBattleFormationData)o).Captain;
			}

			// Token: 0x06006B01 RID: 27393 RVA: 0x001DA26D File Offset: 0x001D846D
			internal static object AutoGeneratedGetMemberValueFormationClass(object o)
			{
				return ((OrderOfBattleCampaignBehavior.OrderOfBattleFormationData)o).FormationClass;
			}

			// Token: 0x06006B02 RID: 27394 RVA: 0x001DA27F File Offset: 0x001D847F
			internal static object AutoGeneratedGetMemberValuePrimaryClassWeight(object o)
			{
				return ((OrderOfBattleCampaignBehavior.OrderOfBattleFormationData)o).PrimaryClassWeight;
			}

			// Token: 0x06006B03 RID: 27395 RVA: 0x001DA291 File Offset: 0x001D8491
			internal static object AutoGeneratedGetMemberValueSecondaryClassWeight(object o)
			{
				return ((OrderOfBattleCampaignBehavior.OrderOfBattleFormationData)o).SecondaryClassWeight;
			}

			// Token: 0x06006B04 RID: 27396 RVA: 0x001DA2A3 File Offset: 0x001D84A3
			internal static object AutoGeneratedGetMemberValueFilters(object o)
			{
				return ((OrderOfBattleCampaignBehavior.OrderOfBattleFormationData)o).Filters;
			}

			// Token: 0x06006B05 RID: 27397 RVA: 0x001DA2B0 File Offset: 0x001D84B0
			internal static object AutoGeneratedGetMemberValueHeroTroops(object o)
			{
				return ((OrderOfBattleCampaignBehavior.OrderOfBattleFormationData)o).HeroTroops;
			}

			// Token: 0x040024CD RID: 9421
			[SaveableField(1)]
			public readonly Hero Captain;

			// Token: 0x040024CE RID: 9422
			[SaveableField(2)]
			public readonly DeploymentFormationClass FormationClass;

			// Token: 0x040024CF RID: 9423
			[SaveableField(3)]
			public readonly int PrimaryClassWeight;

			// Token: 0x040024D0 RID: 9424
			[SaveableField(4)]
			public readonly int SecondaryClassWeight;

			// Token: 0x040024D1 RID: 9425
			[SaveableField(5)]
			public readonly Dictionary<FormationFilterType, bool> Filters;

			// Token: 0x040024D2 RID: 9426
			[SaveableField(6)]
			public readonly Hero[] HeroTroops;
		}
	}
}
