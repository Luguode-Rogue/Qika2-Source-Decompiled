using System;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x0200011C RID: 284
	public class DefaultEquipmentSelectionModel : EquipmentSelectionModel
	{
		// Token: 0x0600188A RID: 6282 RVA: 0x00076964 File Offset: 0x00074B64
		public override Equipment GetEquipmentForHeroComeOfAge(Hero hero, Equipment.EquipmentType equipmentType)
		{
			EquipmentCategories customFlags = EquipmentCategories.IsLordTemplate;
			return this.GetSuitableEquipmentSet(hero, customFlags, equipmentType);
		}

		// Token: 0x0600188B RID: 6283 RVA: 0x0007697C File Offset: 0x00074B7C
		public override Equipment GetEquipmentForHeroReachesTeenAge(Hero hero)
		{
			EquipmentCategories customFlags = EquipmentCategories.IsLordTemplate | EquipmentCategories.IsTeenagerEquipmentTemplate;
			return this.GetSuitableEquipmentSet(hero, customFlags, Equipment.EquipmentType.Civilian);
		}

		// Token: 0x0600188C RID: 6284 RVA: 0x00076998 File Offset: 0x00074B98
		public override Equipment GetEquipmentForDeliveredOffspring(Hero hero)
		{
			EquipmentCategories customFlags = EquipmentCategories.IsLordTemplate | EquipmentCategories.IsChildEquipmentTemplate;
			return this.GetSuitableEquipmentSet(hero, customFlags, Equipment.EquipmentType.Civilian);
		}

		// Token: 0x0600188D RID: 6285 RVA: 0x000769B0 File Offset: 0x00074BB0
		public override Equipment GetEquipmentForCompanionWhenTurningToLord(Hero companionHero, Equipment.EquipmentType equipmentType)
		{
			EquipmentCategories customFlags = EquipmentCategories.IsLordTemplate;
			return this.GetSuitableEquipmentSet(companionHero, customFlags, equipmentType);
		}

		// Token: 0x0600188E RID: 6286 RVA: 0x000769C8 File Offset: 0x00074BC8
		public override Equipment GetEquipmentForInitialChildrenGeneration(Hero hero)
		{
			bool flag = hero.Age < (float)Campaign.Current.Models.AgeModel.BecomeTeenagerAge;
			EquipmentCategories equipmentCategories = EquipmentCategories.IsLordTemplate;
			if (flag)
			{
				equipmentCategories |= EquipmentCategories.IsChildEquipmentTemplate;
			}
			else
			{
				equipmentCategories |= EquipmentCategories.IsTeenagerEquipmentTemplate;
			}
			return this.GetSuitableEquipmentSet(hero, equipmentCategories, Equipment.EquipmentType.Civilian);
		}

		// Token: 0x0600188F RID: 6287 RVA: 0x00076A0C File Offset: 0x00074C0C
		public override ValueTuple<Equipment, Equipment> GetEquipmentsForChangingRuler(Hero newRuler, Hero oldRuler, Equipment.EquipmentType equipmentType)
		{
			Equipment item = null;
			Equipment item2 = null;
			if (newRuler != Hero.MainHero)
			{
				item = this.GetSuitableEquipmentSet(newRuler, EquipmentCategories.IsKingdomRulerTemplate, equipmentType);
			}
			if (oldRuler != null && oldRuler.IsActive && oldRuler != Hero.MainHero)
			{
				item2 = this.GetSuitableEquipmentSet(oldRuler, EquipmentCategories.IsLordTemplate, equipmentType);
			}
			return new ValueTuple<Equipment, Equipment>(item, item2);
		}

		// Token: 0x06001890 RID: 6288 RVA: 0x00076A54 File Offset: 0x00074C54
		private bool IsRosterAppropriateForHeroAsTemplate(MBEquipmentRoster equipmentRoster, CultureObject culture, EquipmentCategories customFlags)
		{
			bool result = false;
			if (equipmentRoster.EquipmentCulture == culture && equipmentRoster.EquipmentCategories == customFlags)
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06001891 RID: 6289 RVA: 0x00076A78 File Offset: 0x00074C78
		private Equipment GetSuitableEquipmentSet(Hero hero, EquipmentCategories customFlags, Equipment.EquipmentType equipmentType)
		{
			MBList<Equipment> mblist = new MBList<Equipment>();
			if (hero.IsFemale)
			{
				customFlags |= EquipmentCategories.IsFemaleTemplate;
			}
			foreach (MBEquipmentRoster mbequipmentRoster in MBEquipmentRosterExtensions.All)
			{
				if (this.IsRosterAppropriateForHeroAsTemplate(mbequipmentRoster, hero.Culture, customFlags))
				{
					foreach (Equipment equipment in mbequipmentRoster.AllEquipments)
					{
						if (equipment.ItemEquipmentType == equipmentType)
						{
							mblist.Add(equipment);
						}
					}
				}
			}
			return mblist.GetRandomElement<Equipment>();
		}
	}
}
