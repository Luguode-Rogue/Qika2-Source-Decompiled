using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x020003EE RID: 1006
	public class BattleCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06003D00 RID: 15616 RVA: 0x000FBE43 File Offset: 0x000FA043
		public override void RegisterEvents()
		{
			CampaignEvents.OnHeroCombatHitEvent.AddNonSerializedListener(this, new Action<CharacterObject, CharacterObject, PartyBase, WeaponComponentData, bool, int>(BattleCampaignBehavior.OnHeroCombatHit));
			CampaignEvents.OnCollectLootsItemsEvent.AddNonSerializedListener(this, new Action<PartyBase, ItemRoster>(BattleCampaignBehavior.OnCollectLootItems));
		}

		// Token: 0x06003D01 RID: 15617 RVA: 0x000FBE74 File Offset: 0x000FA074
		private static void OnCollectLootItems(PartyBase winnerParty, ItemRoster gainedLoots)
		{
			Hero hero = null;
			if (winnerParty.IsMobile && winnerParty.MobileParty.HasPerk(DefaultPerks.Engineering.Metallurgy, out hero, false))
			{
				foreach (ItemRosterElement itemRosterElement in gainedLoots.ToMBList<ItemRosterElement>())
				{
					ItemModifier itemModifier = itemRosterElement.EquipmentElement.ItemModifier;
					if (itemModifier != null && itemModifier.PriceMultiplier < 1f)
					{
						for (int i = 0; i < itemRosterElement.Amount; i++)
						{
							if (MBRandom.RandomFloat < DefaultPerks.Engineering.Metallurgy.PrimaryBonus)
							{
								gainedLoots.AddToCounts(itemRosterElement.EquipmentElement, -1);
								ItemRosterElement itemRosterElement2 = new ItemRosterElement(itemRosterElement.EquipmentElement.Item, 1, null);
								gainedLoots.Add(itemRosterElement2);
							}
						}
					}
				}
			}
		}

		// Token: 0x06003D02 RID: 15618 RVA: 0x000FBF68 File Offset: 0x000FA168
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06003D03 RID: 15619 RVA: 0x000FBF6C File Offset: 0x000FA16C
		private static void OnHeroCombatHit(CharacterObject attacker, CharacterObject attacked, PartyBase party, WeaponComponentData attackerWeapon, bool isFatal, int xpGained)
		{
			if (isFatal && attackerWeapon != null && party.MemberRoster.TotalRegulars > 0 && BattleCampaignBehavior.IsWeaponSuitableToGetBaptisedInBloodPerkBonus(attackerWeapon) && attacker.HeroObject.GetPerkValue(DefaultPerks.TwoHanded.BaptisedInBlood))
			{
				for (int i = 0; i < party.MemberRoster.Count; i++)
				{
					TroopRosterElement elementCopyAtIndex = party.MemberRoster.GetElementCopyAtIndex(i);
					if (!elementCopyAtIndex.Character.IsHero && elementCopyAtIndex.Character.IsInfantry)
					{
						int xpAmount = (int)DefaultPerks.TwoHanded.BaptisedInBlood.PrimaryBonus * elementCopyAtIndex.Number;
						party.MemberRoster.AddXpToTroopAtIndex(i, xpAmount);
					}
				}
			}
		}

		// Token: 0x06003D04 RID: 15620 RVA: 0x000FC00C File Offset: 0x000FA20C
		private static bool IsWeaponSuitableToGetBaptisedInBloodPerkBonus(WeaponComponentData attackerWeapon)
		{
			return attackerWeapon.WeaponClass == WeaponClass.TwoHandedSword || attackerWeapon.WeaponClass == WeaponClass.TwoHandedPolearm || attackerWeapon.WeaponClass == WeaponClass.TwoHandedAxe || attackerWeapon.WeaponClass == WeaponClass.TwoHandedMace;
		}
	}
}
