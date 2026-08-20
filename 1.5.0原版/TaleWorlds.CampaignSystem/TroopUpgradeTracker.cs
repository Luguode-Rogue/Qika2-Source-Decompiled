using System;
using System.Collections.Generic;
using Helpers;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem
{
	// Token: 0x020000B3 RID: 179
	public class TroopUpgradeTracker
	{
		// Token: 0x060013FF RID: 5119 RVA: 0x0005DE49 File Offset: 0x0005C049
		public void AddParty(MapEventParty mapEventParty)
		{
			this._mapEventParties.Add(mapEventParty);
		}

		// Token: 0x06001400 RID: 5120 RVA: 0x0005DE57 File Offset: 0x0005C057
		public void RemoveParty(MapEventParty mapEventParty)
		{
			this._mapEventParties.Add(mapEventParty);
		}

		// Token: 0x06001401 RID: 5121 RVA: 0x0005DE68 File Offset: 0x0005C068
		public void AddTrackedTroop(PartyBase party, CharacterObject character)
		{
			if (character.IsHero)
			{
				int count = Skills.All.Count;
				int[] array = new int[count];
				for (int i = 0; i < count; i++)
				{
					array[i] = character.GetSkillValue(Skills.All[i]);
				}
				this._heroSkills[character.HeroObject] = array;
				return;
			}
			int num = party.MemberRoster.FindIndexOfTroop(character);
			if (num >= 0)
			{
				TroopRosterElement elementCopyAtIndex = party.MemberRoster.GetElementCopyAtIndex(num);
				int value = this.CalculateReadyToUpgradeSafe(ref elementCopyAtIndex, party);
				this._upgradedRegulars[new Tuple<PartyBase, CharacterObject>(party, character)] = value;
			}
		}

		// Token: 0x06001402 RID: 5122 RVA: 0x0005DF00 File Offset: 0x0005C100
		public IEnumerable<SkillObject> CheckSkillUpgrades(Hero hero)
		{
			if (!this._heroSkills.IsEmpty<KeyValuePair<Hero, int[]>>() && this._heroSkills.ContainsKey(hero))
			{
				int[] oldSkillLevels = this._heroSkills[hero];
				int num;
				for (int i = 0; i < Skills.All.Count; i = num)
				{
					SkillObject skill = Skills.All[i];
					int newSkillLevel = hero.CharacterObject.GetSkillValue(skill);
					while (newSkillLevel > oldSkillLevels[i])
					{
						oldSkillLevels[i]++;
						yield return skill;
					}
					skill = null;
					num = i + 1;
				}
				oldSkillLevels = null;
			}
			yield break;
		}

		// Token: 0x06001403 RID: 5123 RVA: 0x0005DF18 File Offset: 0x0005C118
		public int CheckUpgradedCount(PartyBase party, CharacterObject character)
		{
			int result = 0;
			if (!character.IsHero && party != null)
			{
				int num = party.MemberRoster.FindIndexOfTroop(character);
				int num4;
				if (num >= 0)
				{
					TroopRosterElement elementCopyAtIndex = party.MemberRoster.GetElementCopyAtIndex(num);
					int num2 = this.CalculateReadyToUpgradeSafe(ref elementCopyAtIndex, party);
					int num3;
					if (this._upgradedRegulars.TryGetValue(new Tuple<PartyBase, CharacterObject>(party, character), out num3) && num2 > num3)
					{
						num3 = MathF.Min(elementCopyAtIndex.Number, num3);
						result = num2 - num3;
						this._upgradedRegulars[new Tuple<PartyBase, CharacterObject>(party, character)] = num2;
					}
				}
				else if (this._upgradedRegulars.TryGetValue(new Tuple<PartyBase, CharacterObject>(party, character), out num4) && num4 > 0)
				{
					result = -num4;
				}
			}
			return result;
		}

		// Token: 0x06001404 RID: 5124 RVA: 0x0005DFC8 File Offset: 0x0005C1C8
		private int CalculateReadyToUpgradeSafe(ref TroopRosterElement el, PartyBase owner)
		{
			int b = 0;
			CharacterObject character = el.Character;
			int num;
			if (!character.IsHero && character.UpgradeTargets.Length != 0 && MobilePartyHelper.CanTroopGainXp(owner, el.Character, out num))
			{
				int num2 = 0;
				for (int i = 0; i < character.UpgradeTargets.Length; i++)
				{
					int upgradeXpCost = character.GetUpgradeXpCost(owner, i);
					if (num2 < upgradeXpCost)
					{
						num2 = upgradeXpCost;
					}
				}
				if (num2 > 0)
				{
					MapEventParty mapEventParty = this._mapEventParties.Find((MapEventParty p) => p.Party == owner);
					int num3 = el.Xp;
					foreach (FlattenedTroopRosterElement flattenedTroopRosterElement in mapEventParty.Troops)
					{
						if (flattenedTroopRosterElement.Troop == el.Character && !flattenedTroopRosterElement.IsKilled)
						{
							num3 += flattenedTroopRosterElement.XpGained;
						}
					}
					b = num3 / num2;
				}
			}
			return MathF.Max(MathF.Min(el.Number, b), 0);
		}

		// Token: 0x0400067C RID: 1660
		private Dictionary<Tuple<PartyBase, CharacterObject>, int> _upgradedRegulars = new Dictionary<Tuple<PartyBase, CharacterObject>, int>();

		// Token: 0x0400067D RID: 1661
		private List<MapEventParty> _mapEventParties = new List<MapEventParty>();

		// Token: 0x0400067E RID: 1662
		private Dictionary<Hero, int[]> _heroSkills = new Dictionary<Hero, int[]>();
	}
}
