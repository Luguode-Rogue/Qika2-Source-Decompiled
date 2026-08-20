using System;
using NavalDLC.Storyline;
using TaleWorlds.CampaignSystem.BattleWreckages;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200010E RID: 270
	public class NavalDLCBattleWreckageModel : BattleWreckageModel
	{
		// Token: 0x060013DB RID: 5083 RVA: 0x0008FDE2 File Offset: 0x0008DFE2
		public override bool CanPlayerInteractWithWreckage(out TextObject explanation)
		{
			explanation = TextObject.GetEmpty();
			if (NavalStorylineData.IsNavalStoryLineActive())
			{
				explanation = new TextObject("{=sNjXlCkB}The seas are rough. It is unlikely that there are any survivors, and you risk damaging your ship by colliding with floating wreckage. Gunnar urges you not to risk going any closer.", null);
				return false;
			}
			return true;
		}

		// Token: 0x060013DC RID: 5084 RVA: 0x0008FE02 File Offset: 0x0008E002
		public override int GetMaxWreckageCountForMapEventType(MapEvent mapEvent)
		{
			if (mapEvent.IsNavalMapEvent)
			{
				return 50;
			}
			return base.BaseModel.GetMaxWreckageCountForMapEventType(mapEvent);
		}

		// Token: 0x060013DD RID: 5085 RVA: 0x0008FE1B File Offset: 0x0008E01B
		public override int GetWreckageCreationBattleSizeThreshold(MapEvent mapEvent)
		{
			if (mapEvent.IsNavalMapEvent)
			{
				return 20;
			}
			return base.BaseModel.GetWreckageCreationBattleSizeThreshold(mapEvent);
		}

		// Token: 0x060013DE RID: 5086 RVA: 0x0008FE34 File Offset: 0x0008E034
		public override BattleWreckage.WreckageType GetWreckageTypeForMapEvent(MapEvent mapEvent)
		{
			if (!mapEvent.IsNavalMapEvent)
			{
				return base.BaseModel.GetWreckageTypeForMapEvent(mapEvent);
			}
			int num = mapEvent.AttackerSide.Parties.SumQ((MapEventParty x) => x.WoundedInBattle.TotalRegulars + x.DiedInBattle.TotalRegulars) + mapEvent.DefenderSide.Parties.SumQ((MapEventParty x) => x.WoundedInBattle.TotalRegulars + x.DiedInBattle.TotalRegulars);
			if (num > 120)
			{
				PartyBase leaderParty = mapEvent.AttackerSide.LeaderParty;
				bool flag;
				if (leaderParty == null)
				{
					flag = false;
				}
				else
				{
					MobileParty mobileParty = leaderParty.MobileParty;
					bool? flag2 = (mobileParty != null) ? new bool?(mobileParty.IsLordParty) : null;
					bool flag3 = true;
					flag = (flag2.GetValueOrDefault() == flag3 & flag2 != null);
				}
				bool flag4;
				if (flag)
				{
					PartyBase leaderParty2 = mapEvent.DefenderSide.LeaderParty;
					if (leaderParty2 == null)
					{
						flag4 = false;
					}
					else
					{
						MobileParty mobileParty2 = leaderParty2.MobileParty;
						bool? flag2 = (mobileParty2 != null) ? new bool?(mobileParty2.IsLordParty) : null;
						bool flag3 = true;
						flag4 = (flag2.GetValueOrDefault() == flag3 & flag2 != null);
					}
				}
				else
				{
					flag4 = false;
				}
				if (flag4)
				{
					return BattleWreckage.WreckageType.Epic;
				}
				return BattleWreckage.WreckageType.Normal;
			}
			else
			{
				if (num > 100)
				{
					return BattleWreckage.WreckageType.Normal;
				}
				if (num >= 20)
				{
					return BattleWreckage.WreckageType.Small;
				}
				Debug.FailedAssert("This case for wreckage should not be possible, check this", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\GameComponents\\NavalDLCBattleWreckageModel.cs", "GetWreckageTypeForMapEvent", 85);
				return BattleWreckage.WreckageType.Invalid;
			}
		}

		// Token: 0x04000B16 RID: 2838
		private const int MaxNavalWreckageCount = 50;

		// Token: 0x04000B17 RID: 2839
		private const int NavalSmallWreckageBattleSizeThreshold = 20;

		// Token: 0x04000B18 RID: 2840
		private const int NavalNormalWreckageBattleSizeThreshold = 100;

		// Token: 0x04000B19 RID: 2841
		private const int NavalEpicWreckageBattleSizeThreshold = 120;
	}
}
