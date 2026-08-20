using System;
using NavalDLC.Map;
using NavalDLC.Storyline;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000124 RID: 292
	public class NavalDLCMobilePartyAIModel : MobilePartyAIModel
	{
		// Token: 0x1700036B RID: 875
		// (get) Token: 0x060014C3 RID: 5315 RVA: 0x0009409B File Offset: 0x0009229B
		private IPiratePatrolBehavior PiratePatrolBehavior
		{
			get
			{
				if (this._piratePatrolBehavior == null)
				{
					this._piratePatrolBehavior = Campaign.Current.GetCampaignBehavior<IPiratePatrolBehavior>();
				}
				return this._piratePatrolBehavior;
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x060014C4 RID: 5316 RVA: 0x000940BB File Offset: 0x000922BB
		private ITradeAgreementsCampaignBehavior TradeAgreementBehavior
		{
			get
			{
				if (this._tradeAgreementBehavior == null)
				{
					this._tradeAgreementBehavior = Campaign.Current.GetCampaignBehavior<ITradeAgreementsCampaignBehavior>();
				}
				return this._tradeAgreementBehavior;
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x060014C5 RID: 5317 RVA: 0x000940DB File Offset: 0x000922DB
		public override float AiCheckInterval
		{
			get
			{
				return base.BaseModel.AiCheckInterval;
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x060014C6 RID: 5318 RVA: 0x000940E8 File Offset: 0x000922E8
		public override float FleeToNearbyPartyRadius
		{
			get
			{
				return base.BaseModel.FleeToNearbyPartyRadius;
			}
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x060014C7 RID: 5319 RVA: 0x000940F5 File Offset: 0x000922F5
		public override float FleeToNearbySettlementRadius
		{
			get
			{
				return base.BaseModel.FleeToNearbySettlementRadius;
			}
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x060014C8 RID: 5320 RVA: 0x00094102 File Offset: 0x00092302
		public override float HideoutPatrolDistanceAsDays
		{
			get
			{
				return base.BaseModel.HideoutPatrolDistanceAsDays;
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x060014C9 RID: 5321 RVA: 0x0009410F File Offset: 0x0009230F
		public override float FortificationPatrolDistanceAsDays
		{
			get
			{
				return base.BaseModel.FortificationPatrolDistanceAsDays;
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x060014CA RID: 5322 RVA: 0x0009411C File Offset: 0x0009231C
		public override float FortificationPortPatrolDistanceAsDays
		{
			get
			{
				return 0.5f;
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x060014CB RID: 5323 RVA: 0x00094123 File Offset: 0x00092323
		public override float VillagePatrolDistanceAsDays
		{
			get
			{
				return base.BaseModel.VillagePatrolDistanceAsDays;
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x060014CC RID: 5324 RVA: 0x00094130 File Offset: 0x00092330
		public override float SettlementDefendingNearbyPartyCheckRadius
		{
			get
			{
				return 20f;
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x060014CD RID: 5325 RVA: 0x00094137 File Offset: 0x00092337
		public override float SettlementDefendingWaitingPositionRadius
		{
			get
			{
				return 3f;
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x060014CE RID: 5326 RVA: 0x0009413E File Offset: 0x0009233E
		public override float NeededFoodsInDaysThresholdForSiege
		{
			get
			{
				return base.BaseModel.NeededFoodsInDaysThresholdForSiege;
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x060014CF RID: 5327 RVA: 0x0009414B File Offset: 0x0009234B
		public override float NeededFoodsInDaysThresholdForRaid
		{
			get
			{
				return base.BaseModel.NeededFoodsInDaysThresholdForRaid;
			}
		}

		// Token: 0x060014D0 RID: 5328 RVA: 0x00094158 File Offset: 0x00092358
		public override float GetPatrolRadius(MobileParty mobileParty, CampaignVec2 patrolPoint)
		{
			if (!patrolPoint.IsOnLand && patrolPoint.IsValid())
			{
				if (mobileParty.IsBandit && this.PiratePatrolBehavior != null)
				{
					return this.PiratePatrolBehavior.GetPatrolRadius(mobileParty);
				}
				if (mobileParty.IsLordParty)
				{
					if (!mobileParty.IsCurrentlyAtSea)
					{
						return 0f;
					}
					float num = 1f;
					if (mobileParty.TargetSettlement.MapFaction == mobileParty.MapFaction)
					{
						num = MBMath.Map(mobileParty.TargetSettlement.NearbyNavalThreatIntensity, 0f, 2f, 1f, 0.5f);
					}
					return base.BaseModel.GetPatrolRadius(mobileParty, patrolPoint) * num;
				}
				else if (mobileParty.IsPatrolParty)
				{
					return Campaign.Current.EstimatedAverageBanditPartyNavalSpeed * (float)CampaignTime.HoursInDay * 0.5f;
				}
			}
			return base.BaseModel.GetPatrolRadius(mobileParty, patrolPoint);
		}

		// Token: 0x060014D1 RID: 5329 RVA: 0x0009422A File Offset: 0x0009242A
		public override float GetSettlementNearbyThreatAndAllyCheckRadius(Settlement settlement, bool isPort)
		{
			return base.BaseModel.GetSettlementNearbyThreatAndAllyCheckRadius(settlement, isPort);
		}

		// Token: 0x060014D2 RID: 5330 RVA: 0x00094239 File Offset: 0x00092439
		public override bool ShouldPartyCheckInitiativeBehavior(MobileParty mobileParty)
		{
			return base.BaseModel.ShouldPartyCheckInitiativeBehavior(mobileParty);
		}

		// Token: 0x060014D3 RID: 5331 RVA: 0x00094248 File Offset: 0x00092448
		public override void GetBestInitiativeBehavior(MobileParty mobileParty, out AiBehavior bestInitiativeBehavior, out MobileParty bestInitiativeTargetParty, out float bestInitiativeBehaviorScore, out Vec2 averageEnemyVec)
		{
			base.BaseModel.GetBestInitiativeBehavior(mobileParty, out bestInitiativeBehavior, out bestInitiativeTargetParty, out bestInitiativeBehaviorScore, out averageEnemyVec);
			float num = (mobileParty.ShortTermBehavior == AiBehavior.FleeToPoint && mobileParty.ShortTermTargetParty == null) ? 0.7f : 0.5f;
			Storm storm = null;
			float num2 = float.MaxValue;
			foreach (Storm storm2 in NavalDLCManager.Instance.StormManager.SpawnedStorms)
			{
				if (storm2.IsActive)
				{
					num2 = storm2.CurrentPosition.Distance(mobileParty.Position.ToVec2());
					if (num2 < storm2.EffectRadius)
					{
						storm = storm2;
					}
				}
			}
			if (storm != null && mobileParty.IsCurrentlyAtSea)
			{
				float num3 = 1f - num2 / storm.EffectRadius;
				float num4 = mobileParty.Ships.SumQ((Ship x) => x.HitPoints / x.MaxHitPoints) / (float)mobileParty.Ships.Count - num;
				if (num3 - num4 > 0f)
				{
					bestInitiativeBehaviorScore = 5f;
					bestInitiativeTargetParty = null;
					if (NavalDLCManager.Instance.GameModels.MapStormModel.CanPartyGetDamagedByStorm(mobileParty))
					{
						bool debugVisualsEnabled = NavalDLCManager.Instance.StormManager.DebugVisualsEnabled;
						averageEnemyVec = storm.CurrentPosition - mobileParty.Position.ToVec2();
						bestInitiativeBehavior = AiBehavior.FleeToPoint;
					}
					else if (mobileParty.CurrentSettlement != null)
					{
						bestInitiativeBehavior = AiBehavior.Hold;
					}
				}
			}
			if (mobileParty.IsLordParty && bestInitiativeTargetParty != null && bestInitiativeBehavior == AiBehavior.EngageParty && bestInitiativeTargetParty.IsBandit && mobileParty.IsCurrentlyAtSea)
			{
				ValueTuple<Settlement, bool> closestEntranceToFace = Campaign.Current.Models.MapDistanceModel.GetClosestEntranceToFace(bestInitiativeTargetParty.Position.Face, MobileParty.NavigationType.Naval);
				if (((mobileParty.DefaultBehavior == AiBehavior.PatrolAroundPoint && mobileParty.TargetSettlement != null && mobileParty.TargetSettlement.MapFaction.IsAtWarWith(mobileParty.MapFaction)) || mobileParty.MapFaction != closestEntranceToFace.Item1.MapFaction) && (bestInitiativeTargetParty.MapEvent == null || !bestInitiativeTargetParty.MapEvent.InvolvedParties.AnyQ((PartyBase x) => this.AreFactionsAllied(mobileParty.MapFaction, x.MapFaction))))
				{
					bestInitiativeTargetParty = null;
					bestInitiativeBehaviorScore = 0f;
					bestInitiativeBehavior = AiBehavior.None;
				}
			}
		}

		// Token: 0x060014D4 RID: 5332 RVA: 0x00094518 File Offset: 0x00092718
		private bool AreFactionsAllied(IFaction f1, IFaction f2)
		{
			Kingdom kingdom = f1.MapFaction as Kingdom;
			Kingdom kingdom2 = f2.MapFaction as Kingdom;
			if (f1.MapFaction == f2.MapFaction)
			{
				return true;
			}
			if (kingdom == null || kingdom2 == null)
			{
				return false;
			}
			if (!kingdom.AlliedKingdoms.Contains(kingdom2))
			{
				ITradeAgreementsCampaignBehavior tradeAgreementBehavior = this.TradeAgreementBehavior;
				TradeAgreementsCampaignBehavior.TradeAgreement tradeAgreement;
				return tradeAgreementBehavior != null && tradeAgreementBehavior.HasTradeAgreement(kingdom, kingdom2, out tradeAgreement);
			}
			return true;
		}

		// Token: 0x060014D5 RID: 5333 RVA: 0x0009457C File Offset: 0x0009277C
		public override bool ShouldConsiderAttacking(MobileParty party, MobileParty targetParty)
		{
			return (!NavalStorylineData.IsNavalStoryLineActive() || (!targetParty.IsNavalStorylineQuestParty() && !targetParty.IsMainParty) || party.IsBandit) && (!party.IsBandit || !party.IsCurrentlyAtSea || !Campaign.Current.Models.BanditDensityModel.IsPositionInsideNavalSafeZone(targetParty.Position)) && base.BaseModel.ShouldConsiderAttacking(party, targetParty);
		}

		// Token: 0x060014D6 RID: 5334 RVA: 0x000945E5 File Offset: 0x000927E5
		public override bool ShouldConsiderAvoiding(MobileParty party, MobileParty targetParty)
		{
			return (party.IsCurrentlyAtSea == targetParty.IsCurrentlyAtSea || party.CurrentSettlement == null) && base.BaseModel.ShouldConsiderAvoiding(party, targetParty);
		}

		// Token: 0x04000B3C RID: 2876
		private IPiratePatrolBehavior _piratePatrolBehavior;

		// Token: 0x04000B3D RID: 2877
		private ITradeAgreementsCampaignBehavior _tradeAgreementBehavior;
	}
}
