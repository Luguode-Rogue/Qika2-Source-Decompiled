using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core.ImageIdentifiers;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.BarterSystem.Barterables
{
	// Token: 0x020004AB RID: 1195
	public class PeaceBarterable : Barterable
	{
		// Token: 0x17000EF1 RID: 3825
		// (get) Token: 0x06004C5D RID: 19549 RVA: 0x00182E62 File Offset: 0x00181062
		public CampaignTime Duration { get; }

		// Token: 0x17000EF2 RID: 3826
		// (get) Token: 0x06004C5E RID: 19550 RVA: 0x00182E6A File Offset: 0x0018106A
		public override string StringID
		{
			get
			{
				return "peace_barterable";
			}
		}

		// Token: 0x06004C5F RID: 19551 RVA: 0x00182E71 File Offset: 0x00181071
		public PeaceBarterable(Hero owner, IFaction peaceOfferingFaction, IFaction offeredFaction, CampaignTime duration)
		{
			MobileParty partyBelongedTo = owner.PartyBelongedTo;
			base..ctor(owner, (partyBelongedTo != null) ? partyBelongedTo.Party : null);
			this.Duration = duration;
			this.PeaceOfferingFaction = peaceOfferingFaction;
			this.OfferedFaction = offeredFaction;
		}

		// Token: 0x06004C60 RID: 19552 RVA: 0x00182EA4 File Offset: 0x001810A4
		public PeaceBarterable(IFaction peaceOfferingFaction, IFaction offeredFaction, CampaignTime duration)
		{
			Hero leader = peaceOfferingFaction.Leader;
			Hero leader2 = peaceOfferingFaction.Leader;
			PartyBase originalParty;
			if (leader2 == null)
			{
				originalParty = null;
			}
			else
			{
				MobileParty partyBelongedTo = leader2.PartyBelongedTo;
				originalParty = ((partyBelongedTo != null) ? partyBelongedTo.Party : null);
			}
			base..ctor(leader, originalParty);
			this.Duration = duration;
			this.PeaceOfferingFaction = peaceOfferingFaction;
			this.OfferedFaction = offeredFaction;
		}

		// Token: 0x17000EF3 RID: 3827
		// (get) Token: 0x06004C61 RID: 19553 RVA: 0x00182EF0 File Offset: 0x001810F0
		public override TextObject Name
		{
			get
			{
				TextObject textObject = new TextObject("{=R0bJS0pn}Make peace with the {OTHER_FACTION}", null);
				textObject.SetTextVariable("OTHER_FACTION", this.OfferedFaction.InformalName);
				return textObject;
			}
		}

		// Token: 0x06004C62 RID: 19554 RVA: 0x00182F14 File Offset: 0x00181114
		public override int GetUnitValueForFaction(IFaction factionToEvaluateFor)
		{
			float num = 0f;
			IFaction faction = this.OfferedFaction;
			IFaction faction2 = this.PeaceOfferingFaction;
			if (factionToEvaluateFor.MapFaction == faction)
			{
				IFaction faction3 = faction2;
				IFaction faction4 = faction;
				faction = faction3;
				faction2 = faction4;
			}
			if (faction == null || faction2 == null)
			{
				return 0;
			}
			TextObject textObject;
			num = (float)((int)Campaign.Current.Models.DiplomacyModel.GetScoreOfDeclaringPeaceForClan(faction2, faction, factionToEvaluateFor.Leader.Clan, out textObject, false));
			if (factionToEvaluateFor.IsKingdomFaction)
			{
				float num2 = 0f;
				int num3 = 0;
				foreach (Clan clan in ((Kingdom)factionToEvaluateFor).Clans)
				{
					float num4 = (clan.Leader != null) ? ((clan.Leader.Gold < 50000) ? (1f + 0.5f * ((50000f - (float)clan.Leader.Gold) / 50000f)) : ((clan.Leader.Gold > 200000) ? MathF.Max(0.66f, MathF.Pow(200000f / (float)clan.Leader.Gold, 0.4f)) : 1f)) : 1f;
					num2 += num4;
					num3++;
				}
				float num5 = (num2 + 1f) / ((float)num3 + 1f);
				num /= num5;
			}
			return (int)num;
		}

		// Token: 0x06004C63 RID: 19555 RVA: 0x0018308C File Offset: 0x0018128C
		public override bool IsCompatible(Barterable barterable)
		{
			PeaceBarterable peaceBarterable = barterable as PeaceBarterable;
			return peaceBarterable == null || peaceBarterable.OfferedFaction != base.OriginalOwner.MapFaction;
		}

		// Token: 0x06004C64 RID: 19556 RVA: 0x001830BB File Offset: 0x001812BB
		public override ImageIdentifier GetVisualIdentifier()
		{
			return null;
		}

		// Token: 0x06004C65 RID: 19557 RVA: 0x001830BE File Offset: 0x001812BE
		public override string GetEncyclopediaLink()
		{
			return base.OriginalOwner.MapFaction.EncyclopediaLink;
		}

		// Token: 0x06004C66 RID: 19558 RVA: 0x001830D0 File Offset: 0x001812D0
		public override void Apply()
		{
			if (this.PeaceOfferingFaction.MapFaction.IsAtWarWith(this.OfferedFaction))
			{
				MakePeaceAction.Apply(this.PeaceOfferingFaction.MapFaction, this.OfferedFaction);
				if (PlayerEncounter.Current != null && Hero.OneToOneConversationHero == base.OriginalOwner)
				{
					PlayerEncounter.LeaveEncounter = true;
					PartyBase originalParty = base.OriginalParty;
					bool flag;
					if (originalParty == null)
					{
						flag = (null != null);
					}
					else
					{
						MobileParty mobileParty = originalParty.MobileParty;
						flag = (((mobileParty != null) ? mobileParty.Ai.AiBehaviorPartyBase : null) != null);
					}
					if (flag)
					{
						LocatableSearchData<MobileParty> locatableSearchData = Campaign.Current.MobilePartyLocator.StartFindingLocatablesAroundPosition(MobileParty.MainParty.Position.ToVec2(), 5f);
						for (MobileParty mobileParty2 = Campaign.Current.MobilePartyLocator.FindNextLocatable(ref locatableSearchData); mobileParty2 != null; mobileParty2 = Campaign.Current.MobilePartyLocator.FindNextLocatable(ref locatableSearchData))
						{
							if (!mobileParty2.IsMainParty && mobileParty2.MapFaction == base.OriginalOwner.MapFaction && (mobileParty2.TargetParty == MobileParty.MainParty || mobileParty2.Ai.AiBehaviorPartyBase == PartyBase.MainParty || mobileParty2.TargetSettlement == MobileParty.MainParty.TargetSettlement))
							{
								mobileParty2.SetMoveModeHold();
							}
						}
						if (base.OriginalParty.MobileParty.Army != null && MobileParty.MainParty.Army != base.OriginalParty.MobileParty.Army)
						{
							base.OriginalParty.MobileParty.Army.LeaderParty.SetMoveModeHold();
						}
					}
				}
			}
		}

		// Token: 0x06004C67 RID: 19559 RVA: 0x00183240 File Offset: 0x00181440
		internal static void AutoGeneratedStaticCollectObjectsPeaceBarterable(object o, List<object> collectedObjects)
		{
			((PeaceBarterable)o).AutoGeneratedInstanceCollectObjects(collectedObjects);
		}

		// Token: 0x06004C68 RID: 19560 RVA: 0x0018324E File Offset: 0x0018144E
		protected override void AutoGeneratedInstanceCollectObjects(List<object> collectedObjects)
		{
			base.AutoGeneratedInstanceCollectObjects(collectedObjects);
		}

		// Token: 0x04001535 RID: 5429
		public readonly IFaction PeaceOfferingFaction;

		// Token: 0x04001536 RID: 5430
		public readonly IFaction OfferedFaction;
	}
}
