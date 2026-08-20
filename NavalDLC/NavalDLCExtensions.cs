using System;
using System.Collections.Generic;
using NavalDLC.Settlements.Building;
using NavalDLC.Storyline;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace NavalDLC
{
	// Token: 0x0200001E RID: 30
	public static class NavalDLCExtensions
	{
		// Token: 0x06000136 RID: 310 RVA: 0x00008D07 File Offset: 0x00006F07
		public static bool IsFishingParty(this MobileParty party)
		{
			return party.PartyComponent is FishingPartyComponent;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00008D18 File Offset: 0x00006F18
		public static MBReadOnlyList<FishingPartyComponent> FishingParties(this Village village)
		{
			List<FishingPartyComponent> collection;
			if (!NavalDLCManager.Instance.FishingParties.TryGetValue(village, out collection))
			{
				collection = new List<FishingPartyComponent>();
			}
			return new MBReadOnlyList<FishingPartyComponent>(collection);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00008D45 File Offset: 0x00006F45
		public static bool IsPirate(this CharacterObject characterObject)
		{
			return characterObject.IsMariner && !characterObject.IsHero && characterObject.Occupation == Occupation.Bandit;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00008D64 File Offset: 0x00006F64
		public static Building GetShipyard(this Town town)
		{
			foreach (Building building in town.Buildings)
			{
				if (building.BuildingType == NavalBuildingTypes.SettlementShipyard)
				{
					return building;
				}
			}
			return null;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00008DC4 File Offset: 0x00006FC4
		public static List<ShipUpgradePiece> GetAvailableShipUpgradePieces(this Town town)
		{
			List<ShipUpgradePiece> list = new List<ShipUpgradePiece>();
			List<ShipUpgradePiece> objectTypeList = MBObjectManager.Instance.GetObjectTypeList<ShipUpgradePiece>();
			CultureObject culture = town.Culture;
			Building shipyard = town.GetShipyard();
			int num = (shipyard != null) ? shipyard.CurrentLevel : 0;
			foreach (ShipUpgradePiece shipUpgradePiece in objectTypeList)
			{
				if (!shipUpgradePiece.NotMerchandise && shipUpgradePiece.RequiredPortLevel <= num && ((shipUpgradePiece.RequiredCulture1 == null && shipUpgradePiece.RequiredCulture2 == null) || culture == shipUpgradePiece.RequiredCulture1 || culture == shipUpgradePiece.RequiredCulture2))
				{
					list.Add(shipUpgradePiece);
				}
			}
			return list;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00008E7C File Offset: 0x0000707C
		public static bool IsNavalStorylineQuestParty(this PartyBase party, out NavalStorylinePartyData partyData)
		{
			partyData = new NavalStorylinePartyData();
			NavalDLCEvents.Instance.IsNavalQuestParty(party, partyData);
			return partyData.IsQuestParty;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00008E9C File Offset: 0x0000709C
		public static bool IsNavalStorylineQuestParty(this PartyBase party)
		{
			NavalStorylinePartyData navalStorylinePartyData;
			return party.IsNavalStorylineQuestParty(out navalStorylinePartyData);
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00008EB1 File Offset: 0x000070B1
		public static bool IsNavalStorylineQuestParty(this MobileParty mobileParty, out NavalStorylinePartyData partyData)
		{
			return mobileParty.Party.IsNavalStorylineQuestParty(out partyData);
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00008EC0 File Offset: 0x000070C0
		public static bool IsNavalStorylineQuestParty(this MobileParty mobileParty)
		{
			NavalStorylinePartyData navalStorylinePartyData;
			return mobileParty.IsNavalStorylineQuestParty(out navalStorylinePartyData);
		}
	}
}
