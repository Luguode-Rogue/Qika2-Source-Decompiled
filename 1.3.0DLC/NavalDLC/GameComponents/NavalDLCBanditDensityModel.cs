using System;
using StoryMode;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200010C RID: 268
	public class NavalDLCBanditDensityModel : BanditDensityModel
	{
		// Token: 0x17000348 RID: 840
		// (get) Token: 0x060013AA RID: 5034 RVA: 0x0008ED59 File Offset: 0x0008CF59
		private Clan DeserterClan
		{
			get
			{
				if (this._deserterClan == null)
				{
					this._deserterClan = Clan.FindFirst((Clan x) => x.StringId == "deserters");
				}
				return this._deserterClan;
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x060013AB RID: 5035 RVA: 0x0008ED93 File Offset: 0x0008CF93
		public override int NumberOfMinimumBanditPartiesInAHideoutToInfestIt
		{
			get
			{
				return base.BaseModel.NumberOfMinimumBanditPartiesInAHideoutToInfestIt;
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x060013AC RID: 5036 RVA: 0x0008EDA0 File Offset: 0x0008CFA0
		public override int NumberOfMaximumBanditPartiesInEachHideout
		{
			get
			{
				return base.BaseModel.NumberOfMaximumBanditPartiesInEachHideout;
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x060013AD RID: 5037 RVA: 0x0008EDAD File Offset: 0x0008CFAD
		public override int NumberOfMaximumBanditPartiesAroundEachHideout
		{
			get
			{
				return base.BaseModel.NumberOfMaximumBanditPartiesAroundEachHideout;
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x060013AE RID: 5038 RVA: 0x0008EDBA File Offset: 0x0008CFBA
		public override int NumberOfMinimumBanditTroopsInHideoutMission
		{
			get
			{
				return base.BaseModel.NumberOfMinimumBanditTroopsInHideoutMission;
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x060013AF RID: 5039 RVA: 0x0008EDC8 File Offset: 0x0008CFC8
		public override int NumberOfInitialHideoutsAtEachBanditFaction
		{
			get
			{
				StoryModeManager storyModeManager = StoryModeManager.Current;
				bool flag;
				if (storyModeManager == null)
				{
					flag = false;
				}
				else
				{
					MainStoryLine mainStoryLine = storyModeManager.MainStoryLine;
					bool? flag2 = (mainStoryLine != null) ? new bool?(mainStoryLine.IsPlayerInteractionRestricted) : null;
					bool flag3 = true;
					flag = (flag2.GetValueOrDefault() == flag3 & flag2 != null);
				}
				if (flag)
				{
					return 0;
				}
				return base.BaseModel.NumberOfInitialHideoutsAtEachBanditFaction + 1;
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x060013B0 RID: 5040 RVA: 0x0008EE28 File Offset: 0x0008D028
		public override int NumberOfMaximumHideoutsAtEachBanditFaction
		{
			get
			{
				StoryModeManager storyModeManager = StoryModeManager.Current;
				bool flag;
				if (storyModeManager == null)
				{
					flag = false;
				}
				else
				{
					MainStoryLine mainStoryLine = storyModeManager.MainStoryLine;
					bool? flag2 = (mainStoryLine != null) ? new bool?(mainStoryLine.IsPlayerInteractionRestricted) : null;
					bool flag3 = true;
					flag = (flag2.GetValueOrDefault() == flag3 & flag2 != null);
				}
				if (flag)
				{
					return 0;
				}
				return base.BaseModel.NumberOfMaximumHideoutsAtEachBanditFaction + 1;
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x060013B1 RID: 5041 RVA: 0x0008EE85 File Offset: 0x0008D085
		public override int NumberOfMaximumTroopCountForFirstFightInHideout
		{
			get
			{
				return base.BaseModel.NumberOfMaximumTroopCountForFirstFightInHideout;
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x060013B2 RID: 5042 RVA: 0x0008EE92 File Offset: 0x0008D092
		public override int NumberOfMaximumTroopCountForBossFightInHideout
		{
			get
			{
				return base.BaseModel.NumberOfMaximumTroopCountForBossFightInHideout;
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x060013B3 RID: 5043 RVA: 0x0008EE9F File Offset: 0x0008D09F
		public override float SpawnPercentageForFirstFightInHideoutMission
		{
			get
			{
				return base.BaseModel.SpawnPercentageForFirstFightInHideoutMission;
			}
		}

		// Token: 0x060013B4 RID: 5044 RVA: 0x0008EEAC File Offset: 0x0008D0AC
		public override int GetMaximumTroopCountForHideoutMission(MobileParty party, bool isAssault)
		{
			return base.BaseModel.GetMaximumTroopCountForHideoutMission(party, isAssault);
		}

		// Token: 0x060013B5 RID: 5045 RVA: 0x0008EEBC File Offset: 0x0008D0BC
		public override bool IsPositionInsideNavalSafeZone(CampaignVec2 position)
		{
			if (position.IsValid() && !position.IsOnLand)
			{
				Settlement item = Campaign.Current.Models.MapDistanceModel.GetClosestEntranceToFace(position.Face, MobileParty.NavigationType.Naval).Item1;
				float distance = Campaign.Current.Models.MapDistanceModel.GetDistance(item, position, true, MobileParty.NavigationType.Naval);
				float num = item.IsVillage ? 7f : 15f;
				if (distance < num)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060013B6 RID: 5046 RVA: 0x0008EF30 File Offset: 0x0008D130
		public override int GetMaxSupportedNumberOfLootersForClan(Clan clan)
		{
			StoryModeManager storyModeManager = StoryModeManager.Current;
			bool flag;
			if (storyModeManager == null)
			{
				flag = false;
			}
			else
			{
				MainStoryLine mainStoryLine = storyModeManager.MainStoryLine;
				bool? flag2 = (mainStoryLine != null) ? new bool?(mainStoryLine.IsPlayerInteractionRestricted) : null;
				bool flag3 = true;
				flag = (flag2.GetValueOrDefault() == flag3 & flag2 != null);
			}
			if (flag)
			{
				return 0;
			}
			if (clan.HasNavalNavigationCapability)
			{
				return NavalDLCManager.Instance.NavalMapSceneWrapper.GetSpawnPoints(clan.StringId).Count;
			}
			if (clan.StringId == "looters")
			{
				return 300 - ((this.DeserterClan != null) ? this.DeserterClan.WarPartyComponents.Count : 0);
			}
			return base.BaseModel.GetMaxSupportedNumberOfLootersForClan(clan);
		}

		// Token: 0x060013B7 RID: 5047 RVA: 0x0008EFE3 File Offset: 0x0008D1E3
		public override int GetMinimumTroopCountForHideoutMission(MobileParty party, bool isAssault)
		{
			return base.BaseModel.GetMinimumTroopCountForHideoutMission(party, isAssault);
		}

		// Token: 0x04000B13 RID: 2835
		private const float GetNavalSafeZoneRadiusForFortificationPort = 15f;

		// Token: 0x04000B14 RID: 2836
		private const float GetNavalSafeZoneRadiusForVillagePort = 7f;

		// Token: 0x04000B15 RID: 2837
		private Clan _deserterClan;
	}
}
