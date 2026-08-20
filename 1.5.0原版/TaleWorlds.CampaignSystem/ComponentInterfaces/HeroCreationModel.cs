using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x02000205 RID: 517
	public abstract class HeroCreationModel : MBGameModel<HeroCreationModel>
	{
		// Token: 0x06002022 RID: 8226
		[return: TupleElementNames(new string[]
		{
			"birthDay",
			"deathDay"
		})]
		public abstract ValueTuple<CampaignTime, CampaignTime> GetBirthAndDeathDay(CharacterObject character, bool createAlive, int age);

		// Token: 0x06002023 RID: 8227
		public abstract Settlement GetBornSettlement(Hero character);

		// Token: 0x06002024 RID: 8228
		public abstract StaticBodyProperties GetStaticBodyProperties(Hero character, bool isOffspring, float variationAmount = 0.2f);

		// Token: 0x06002025 RID: 8229
		public abstract FormationClass GetPreferredUpgradeFormation(Hero character);

		// Token: 0x06002026 RID: 8230
		public abstract Clan GetClan(Hero character);

		// Token: 0x06002027 RID: 8231
		public abstract CultureObject GetCulture(Hero hero, Settlement bornSettlement, Clan clan);

		// Token: 0x06002028 RID: 8232
		public abstract CharacterObject GetRandomTemplateByOccupation(Occupation occupation, Settlement settlement = null);

		// Token: 0x06002029 RID: 8233
		[return: TupleElementNames(new string[]
		{
			"trait",
			"level"
		})]
		public abstract List<ValueTuple<TraitObject, int>> GetTraitsForHero(Hero hero);

		// Token: 0x0600202A RID: 8234
		public abstract Equipment GetCivilianEquipment(Hero hero);

		// Token: 0x0600202B RID: 8235
		public abstract Equipment GetBattleEquipment(Hero hero);

		// Token: 0x0600202C RID: 8236
		public abstract CharacterObject GetCharacterTemplateForOffspring(Hero mother, Hero father, bool isOffspringFemale);

		// Token: 0x0600202D RID: 8237
		[return: TupleElementNames(new string[]
		{
			"firstName",
			"name"
		})]
		public abstract ValueTuple<TextObject, TextObject> GenerateFirstAndFullName(Hero hero);

		// Token: 0x0600202E RID: 8238
		public abstract List<ValueTuple<SkillObject, int>> GetDefaultSkillsForHero(Hero hero);

		// Token: 0x0600202F RID: 8239
		public abstract List<ValueTuple<SkillObject, int>> GetInheritedSkillsForHero(Hero hero);

		// Token: 0x06002030 RID: 8240
		public abstract bool IsHeroCombatant(Hero hero);
	}
}
