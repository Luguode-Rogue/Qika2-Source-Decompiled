using System;
using System.Linq;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x0200017B RID: 379
	public class SeaDamageCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06001914 RID: 6420 RVA: 0x000AE92C File Offset: 0x000ACB2C
		public override void RegisterEvents()
		{
			CampaignEvents.HourlyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.HourlyTickParty));
			CampaignEvents.TickEvent.AddNonSerializedListener(this, new Action<float>(this.Tick));
		}

		// Token: 0x06001915 RID: 6421 RVA: 0x000AE95C File Offset: 0x000ACB5C
		private void Tick(float dt)
		{
			if (SeaDamageCampaignBehavior.DebugSeaDamage)
			{
				foreach (MobileParty mobileParty in MobileParty.All)
				{
					if (mobileParty.IsVisible && mobileParty.CurrentSettlement == null && mobileParty.IsCurrentlyAtSea && mobileParty.Ships.Any<Ship>())
					{
						Ship ship = mobileParty.Ships[0];
						float maxHitPoints = ship.MaxHitPoints;
						float hitPoints = ship.HitPoints;
						(mobileParty.Position.AsVec3() + Vec3.Up * 3.75f).x -= 1f;
						int num = 0;
						float num2 = (float)Campaign.Current.Models.CampaignShipDamageModel.GetHourlyShipDamage(mobileParty, ship);
						if (num2 > 0f)
						{
							num = (int)(ship.HitPoints / ship.MaxHitPoints / num2);
						}
						TerrainType faceGroupIndex = (TerrainType)mobileParty.CurrentNavigationFace.FaceGroupIndex;
						string text = faceGroupIndex.ToString();
						string str = string.Format("Max Hitpoints: {0}\nHitpoints: {1}\nSeaworthiness: {2}\nTerrain: {3}\nEffected by: {4}", new object[]
						{
							maxHitPoints,
							hitPoints,
							ship.SeaWorthiness,
							text,
							Campaign.Current.Models.MapWeatherModel.GetWeatherEventInPosition(mobileParty.Position.ToVec2()).ToString()
						});
						if (num > 0)
						{
							str += string.Format("\nEstimated Hours: {0}", num);
						}
						else
						{
							str += "\nEstimated Hours: N/A";
						}
					}
				}
			}
		}

		// Token: 0x06001916 RID: 6422 RVA: 0x000AEB38 File Offset: 0x000ACD38
		private void HourlyTickParty(MobileParty party)
		{
			if (party.IsActive && party.IsCurrentlyAtSea && !party.IsInNavalAutoTravel && party.MapEvent == null)
			{
				for (int i = party.Ships.Count - 1; i >= 0; i--)
				{
					float num = (float)Campaign.Current.Models.CampaignShipDamageModel.GetHourlyShipDamage(party, party.Ships[i]);
					if (num > 0f)
					{
						float num2;
						party.Ships[i].OnShipDamaged(num, null, out num2);
					}
				}
				Hero hero = null;
				if (party.HasPerk(NavalPerks.Shipmaster.MasterAndCommander, out hero, false))
				{
					int amount = MathF.Round(NavalPerks.Shipmaster.MasterAndCommander.PrimaryBonus);
					SeaDamageCampaignBehavior.AddXpToTroops(party, amount);
				}
			}
		}

		// Token: 0x06001917 RID: 6423 RVA: 0x000AEBF4 File Offset: 0x000ACDF4
		private static void AddXpToTroops(MobileParty party, int amount)
		{
			TroopRoster memberRoster = party.MemberRoster;
			for (int i = 0; i < memberRoster.Count; i++)
			{
				TroopRosterElement elementCopyAtIndex = memberRoster.GetElementCopyAtIndex(i);
				int val;
				if (!elementCopyAtIndex.Character.IsHero && MobilePartyHelper.CanTroopGainXp(party.Party, elementCopyAtIndex.Character, out val))
				{
					int xpAmount = Math.Min(val, amount);
					memberRoster.AddXpToTroopAtIndex(i, xpAmount);
				}
			}
		}

		// Token: 0x06001918 RID: 6424 RVA: 0x000AEC55 File Offset: 0x000ACE55
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x04000C7C RID: 3196
		public static bool DebugSeaDamage;
	}
}
