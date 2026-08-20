using System;
using Helpers;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x02000407 RID: 1031
	public class DynamicBodyCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x17000E8A RID: 3722
		// (get) Token: 0x060040BF RID: 16575 RVA: 0x0011CD34 File Offset: 0x0011AF34
		// (set) Token: 0x060040C0 RID: 16576 RVA: 0x0011CD53 File Offset: 0x0011AF53
		private CampaignTime LastSettlementVisitTime
		{
			get
			{
				if (Hero.MainHero.CurrentSettlement != null)
				{
					this._lastSettlementVisitTime = CampaignTime.Now;
				}
				return this._lastSettlementVisitTime;
			}
			set
			{
				this._lastSettlementVisitTime = value;
			}
		}

		// Token: 0x17000E8B RID: 3723
		// (get) Token: 0x060040C1 RID: 16577 RVA: 0x0011CD5C File Offset: 0x0011AF5C
		private float MaxPlayerWeight
		{
			get
			{
				return MathF.Min(1f, this._unmodifiedWeight * 1.3f);
			}
		}

		// Token: 0x17000E8C RID: 3724
		// (get) Token: 0x060040C2 RID: 16578 RVA: 0x0011CD74 File Offset: 0x0011AF74
		private float MinPlayerWeight
		{
			get
			{
				return MathF.Max(0f, this._unmodifiedWeight * 0.7f);
			}
		}

		// Token: 0x17000E8D RID: 3725
		// (get) Token: 0x060040C3 RID: 16579 RVA: 0x0011CD8C File Offset: 0x0011AF8C
		private float MaxPlayerBuild
		{
			get
			{
				return MathF.Min(1f, this._unmodifiedBuild * 1.3f);
			}
		}

		// Token: 0x17000E8E RID: 3726
		// (get) Token: 0x060040C4 RID: 16580 RVA: 0x0011CDA4 File Offset: 0x0011AFA4
		private float MinPlayerBuild
		{
			get
			{
				return MathF.Max(0f, this._unmodifiedBuild * 0.7f);
			}
		}

		// Token: 0x060040C5 RID: 16581 RVA: 0x0011CDBC File Offset: 0x0011AFBC
		private void DailyTick()
		{
			bool flag = this.LastSettlementVisitTime.ElapsedDaysUntilNow < 1f;
			bool flag2 = Hero.MainHero.PartyBelongedTo != null && Hero.MainHero.PartyBelongedTo.Party.IsStarving;
			float num = (Hero.MainHero.CurrentSettlement == null && flag2) ? -0.1f : (flag ? 0.025f : -0.025f);
			Hero.MainHero.Weight = MBMath.ClampFloat(Hero.MainHero.Weight + num, this.MinPlayerWeight, this.MaxPlayerWeight);
			float num2 = (MapEvent.PlayerMapEvent != null || PlayerSiege.PlayerSiegeEvent != null || this._lastEncounterTime.ElapsedDaysUntilNow < 2f) ? 0.025f : -0.015f;
			Hero.MainHero.Build = MBMath.ClampFloat(Hero.MainHero.Build + num2, this.MinPlayerBuild, this.MaxPlayerBuild);
		}

		// Token: 0x060040C6 RID: 16582 RVA: 0x0011CEAC File Offset: 0x0011B0AC
		private void OnSettlementLeft(MobileParty party, Settlement settlement)
		{
			if (party != null && party.IsMainParty)
			{
				this.LastSettlementVisitTime = CampaignTime.Now;
			}
		}

		// Token: 0x060040C7 RID: 16583 RVA: 0x0011CEC4 File Offset: 0x0011B0C4
		private void OnMapEventEnded(MapEvent mapEvent)
		{
			if (mapEvent.IsPlayerMapEvent)
			{
				this._lastEncounterTime = CampaignTime.Now;
			}
		}

		// Token: 0x060040C8 RID: 16584 RVA: 0x0011CED9 File Offset: 0x0011B0D9
		private void OnCharacterCreationOver(int index)
		{
			if (index == 1)
			{
				this.OnPlayerBodyPropertiesChanged();
			}
		}

		// Token: 0x060040C9 RID: 16585 RVA: 0x0011CEE5 File Offset: 0x0011B0E5
		private void OnPlayerBodyPropertiesChanged()
		{
			this._unmodifiedBuild = Hero.MainHero.Build;
			this._unmodifiedWeight = Hero.MainHero.Weight;
		}

		// Token: 0x060040CA RID: 16586 RVA: 0x0011CF07 File Offset: 0x0011B107
		private void OnPlayerCharacterChanged(Hero oldPlayer, Hero newPlayer, MobileParty newMainParty, bool isMainPartyChanged)
		{
			this._unmodifiedBuild = newPlayer.Build;
			this._unmodifiedWeight = newPlayer.Weight;
		}

		// Token: 0x060040CB RID: 16587 RVA: 0x0011CF24 File Offset: 0x0011B124
		private void OnHeroCreated(Hero hero, bool bornNaturally)
		{
			if (!bornNaturally)
			{
				DynamicBodyProperties dynamicBodyPropertiesBetweenMinMaxRange = CharacterHelper.GetDynamicBodyPropertiesBetweenMinMaxRange(hero.CharacterObject);
				hero.Weight = dynamicBodyPropertiesBetweenMinMaxRange.Weight;
				hero.Build = dynamicBodyPropertiesBetweenMinMaxRange.Build;
			}
		}

		// Token: 0x060040CC RID: 16588 RVA: 0x0011CF58 File Offset: 0x0011B158
		private void OnNewGameCreatedPartialFollowUpEnd(CampaignGameStarter starter)
		{
			this._lastSettlementVisitTime = CampaignTime.Now;
			this._lastEncounterTime = CampaignTime.Now;
			this.OnPlayerBodyPropertiesChanged();
		}

		// Token: 0x060040CD RID: 16589 RVA: 0x0011CF78 File Offset: 0x0011B178
		public override void RegisterEvents()
		{
			CampaignEvents.OnSettlementLeftEvent.AddNonSerializedListener(this, new Action<MobileParty, Settlement>(this.OnSettlementLeft));
			CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, new Action(this.DailyTick));
			CampaignEvents.MapEventEnded.AddNonSerializedListener(this, new Action<MapEvent>(this.OnMapEventEnded));
			CampaignEvents.HeroCreated.AddNonSerializedListener(this, new Action<Hero, bool>(this.OnHeroCreated));
			CampaignEvents.OnPlayerBodyPropertiesChangedEvent.AddNonSerializedListener(this, new Action(this.OnPlayerBodyPropertiesChanged));
			CampaignEvents.OnCharacterCreationIsOverEvent.AddNonSerializedListener(this, new Action<int>(this.OnCharacterCreationOver));
			CampaignEvents.OnPlayerCharacterChangedEvent.AddNonSerializedListener(this, new Action<Hero, Hero, MobileParty, bool>(this.OnPlayerCharacterChanged));
			CampaignEvents.OnNewGameCreatedPartialFollowUpEndEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreatedPartialFollowUpEnd));
		}

		// Token: 0x060040CE RID: 16590 RVA: 0x0011D040 File Offset: 0x0011B240
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<CampaignTime>("_lastSettlementVisitTime", ref this._lastSettlementVisitTime);
			dataStore.SyncData<CampaignTime>("_lastEncounterTime", ref this._lastEncounterTime);
			dataStore.SyncData<float>("_unmodifiedWeight", ref this._unmodifiedWeight);
			dataStore.SyncData<float>("_unmodifiedBuild", ref this._unmodifiedBuild);
		}

		// Token: 0x04001399 RID: 5017
		private const float DailyBuildDecrease = -0.015f;

		// Token: 0x0400139A RID: 5018
		private const float DailyBuildIncrease = 0.025f;

		// Token: 0x0400139B RID: 5019
		private const float DailyWeightDecreaseWhenStarving = -0.1f;

		// Token: 0x0400139C RID: 5020
		private const float DailyWeightDecreaseWhenNotStarving = -0.025f;

		// Token: 0x0400139D RID: 5021
		private const float DailyWeightIncrease = 0.025f;

		// Token: 0x0400139E RID: 5022
		private CampaignTime _lastSettlementVisitTime;

		// Token: 0x0400139F RID: 5023
		private CampaignTime _lastEncounterTime;

		// Token: 0x040013A0 RID: 5024
		private float _unmodifiedWeight = -1f;

		// Token: 0x040013A1 RID: 5025
		private float _unmodifiedBuild = -1f;
	}
}
