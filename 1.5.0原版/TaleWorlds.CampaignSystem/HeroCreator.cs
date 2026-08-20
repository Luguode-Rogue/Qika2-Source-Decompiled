using System;
using Helpers;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem
{
	// Token: 0x02000093 RID: 147
	public static class HeroCreator
	{
		// Token: 0x060012C9 RID: 4809 RVA: 0x00057040 File Offset: 0x00055240
		public static Hero CreateNotable(Occupation occupation, Settlement settlement = null)
		{
			CharacterObject randomTemplateByOccupation = Campaign.Current.Models.HeroCreationModel.GetRandomTemplateByOccupation(occupation, settlement);
			ValueTuple<CampaignTime, CampaignTime> birthAndDeathDay = Campaign.Current.Models.HeroCreationModel.GetBirthAndDeathDay(randomTemplateByOccupation, true, -1);
			CampaignTime item = birthAndDeathDay.Item1;
			CampaignTime item2 = birthAndDeathDay.Item2;
			Hero hero = HeroCreator.CreateHero(randomTemplateByOccupation, true, item, item2);
			HeroCreator.HeroInitializationArgs heroInitializationArgs = new HeroCreator.HeroInitializationArgs(hero, false).SetGenerateFirstAndFullName(true);
			if (settlement != null)
			{
				heroInitializationArgs.SetBornSettlement(settlement);
			}
			heroInitializationArgs.SetAppearance(new StaticBodyProperties?(Campaign.Current.Models.HeroCreationModel.GetStaticBodyProperties(hero, false, 0f)), -1f, -1f, -1, -1, -1);
			HeroCreator.InitializeHeroFromSettings(heroInitializationArgs.Hero, heroInitializationArgs);
			return hero;
		}

		// Token: 0x060012CA RID: 4810 RVA: 0x000570F4 File Offset: 0x000552F4
		public static Hero CreateSpecialHero(CharacterObject template, Settlement bornSettlement = null, Clan faction = null, Clan supporterOfClan = null, int age = -1)
		{
			ValueTuple<CampaignTime, CampaignTime> birthAndDeathDay = Campaign.Current.Models.HeroCreationModel.GetBirthAndDeathDay(template, true, age);
			CampaignTime item = birthAndDeathDay.Item1;
			CampaignTime item2 = birthAndDeathDay.Item2;
			Hero hero = HeroCreator.CreateHero(template, true, item, item2);
			HeroCreator.HeroInitializationArgs heroInitializationArgs = new HeroCreator.HeroInitializationArgs(hero, false).SetGenerateFirstAndFullName(true);
			if (bornSettlement != null)
			{
				heroInitializationArgs.SetBornSettlement(bornSettlement);
			}
			if (faction != null)
			{
				heroInitializationArgs.SetClan(faction);
			}
			if (supporterOfClan != null)
			{
				heroInitializationArgs.SetSupporterOf(supporterOfClan);
			}
			HeroCreator.InitializeHeroFromSettings(heroInitializationArgs.Hero, heroInitializationArgs);
			return hero;
		}

		// Token: 0x060012CB RID: 4811 RVA: 0x0005716C File Offset: 0x0005536C
		public static Hero CreateChild(CharacterObject template, Settlement bornSettlement, Clan clan, int age)
		{
			ValueTuple<CampaignTime, CampaignTime> birthAndDeathDay = Campaign.Current.Models.HeroCreationModel.GetBirthAndDeathDay(template, true, age);
			CampaignTime item = birthAndDeathDay.Item1;
			CampaignTime item2 = birthAndDeathDay.Item2;
			Hero hero = HeroCreator.CreateHero(template, true, item, item2);
			HeroCreator.HeroInitializationArgs heroInitializationArgs = new HeroCreator.HeroInitializationArgs(hero, false).SetGenerateFirstAndFullName(true).SetBornSettlement(bornSettlement).SetClan(clan).SetLevel(1);
			HeroCreator.InitializeHeroFromSettings(heroInitializationArgs.Hero, heroInitializationArgs);
			return hero;
		}

		// Token: 0x060012CC RID: 4812 RVA: 0x000571D4 File Offset: 0x000553D4
		public static Hero CreateRelativeNotableHero(Hero relative)
		{
			CharacterObject randomTemplateByOccupation = Campaign.Current.Models.HeroCreationModel.GetRandomTemplateByOccupation(relative.Occupation, relative.HomeSettlement);
			ValueTuple<CampaignTime, CampaignTime> birthAndDeathDay = Campaign.Current.Models.HeroCreationModel.GetBirthAndDeathDay(randomTemplateByOccupation, true, -1);
			CampaignTime item = birthAndDeathDay.Item1;
			CampaignTime item2 = birthAndDeathDay.Item2;
			Hero hero = HeroCreator.CreateHero(randomTemplateByOccupation, true, item, item2);
			BodyProperties bodyPropertiesMin = relative.CharacterObject.GetBodyPropertiesMin(false);
			BodyProperties bodyPropertiesMin2 = randomTemplateByOccupation.GetBodyPropertiesMin(false);
			int defaultFaceSeed = relative.CharacterObject.GetDefaultFaceSeed(1);
			MBBodyProperty bodyPropertyRange = hero.CharacterObject.BodyPropertyRange;
			BodyProperties randomBodyProperties = BodyProperties.GetRandomBodyProperties(randomTemplateByOccupation.Race, randomTemplateByOccupation.IsFemale, bodyPropertiesMin, bodyPropertiesMin2, 1, defaultFaceSeed, bodyPropertyRange.HairTags, bodyPropertyRange.BeardTags, bodyPropertyRange.TattooTags, 0f);
			HeroCreator.HeroInitializationArgs heroInitializationArgs = new HeroCreator.HeroInitializationArgs(hero, false).SetBornSettlement(relative.HomeSettlement).SetCulture(relative.Culture).SetAppearance(new StaticBodyProperties?(randomBodyProperties.StaticProperties), -1f, -1f, -1, -1, -1).SetGenerateFirstAndFullName(true);
			HeroCreator.InitializeHeroFromSettings(heroInitializationArgs.Hero, heroInitializationArgs);
			return hero;
		}

		// Token: 0x060012CD RID: 4813 RVA: 0x000572E4 File Offset: 0x000554E4
		public static bool CreateBasicHero(string stringId, CharacterObject character, out Hero hero, bool isAlive = true)
		{
			hero = Campaign.Current.CampaignObjectManager.Find<Hero>(stringId);
			if (hero == null)
			{
				ValueTuple<CampaignTime, CampaignTime> birthAndDeathDay = Campaign.Current.Models.HeroCreationModel.GetBirthAndDeathDay(character, isAlive, (int)character.Age);
				CampaignTime item = birthAndDeathDay.Item1;
				CampaignTime item2 = birthAndDeathDay.Item2;
				hero = HeroCreator.CreateHero(character, false, item, item2);
				HeroCreator.HeroInitializationArgs heroInitializationArgs = new HeroCreator.HeroInitializationArgs(hero, false);
				HeroCreator.InitializeHeroFromSettings(heroInitializationArgs.Hero, heroInitializationArgs);
				return true;
			}
			return false;
		}

		// Token: 0x060012CE RID: 4814 RVA: 0x00057354 File Offset: 0x00055554
		public static Hero DeliverOffSpring(Hero mother, Hero father, bool isOffspringFemale)
		{
			Debug.SilentAssert(mother.CharacterObject.Race == father.CharacterObject.Race, "", false, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem\\HeroCreator.cs", "DeliverOffSpring", 272);
			CharacterObject characterTemplateForOffspring = Campaign.Current.Models.HeroCreationModel.GetCharacterTemplateForOffspring(mother, father, isOffspringFemale);
			ValueTuple<CampaignTime, CampaignTime> birthAndDeathDay = Campaign.Current.Models.HeroCreationModel.GetBirthAndDeathDay(characterTemplateForOffspring, true, 0);
			CampaignTime item = birthAndDeathDay.Item1;
			CampaignTime item2 = birthAndDeathDay.Item2;
			Hero hero = HeroCreator.CreateHero(characterTemplateForOffspring, true, item, item2);
			HeroCreator.HeroInitializationArgs heroInitializationArgs = new HeroCreator.HeroInitializationArgs(hero, true).SetMother(mother).SetFather(father).SetIsFemale(isOffspringFemale).SetOccupation(isOffspringFemale ? mother.Occupation : father.Occupation).SetLevel(1).SetGenerateFirstAndFullName(true);
			if (mother == Hero.MainHero || father == Hero.MainHero)
			{
				heroInitializationArgs.SetClan(Hero.MainHero.Clan).SetCulture(Hero.MainHero.Culture);
			}
			else
			{
				CultureObject culture = (MBRandom.RandomFloat < 0.5f) ? father.Culture : mother.Culture;
				heroInitializationArgs.SetClan(father.Clan).SetCulture(culture);
			}
			HeroCreator.InitializeHeroFromSettings(heroInitializationArgs.Hero, heroInitializationArgs);
			return hero;
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x00057484 File Offset: 0x00055684
		private static Hero CreateHero(CharacterObject character, bool useCharacterAsTemplate, CampaignTime birthDay, CampaignTime deathDay)
		{
			if (useCharacterAsTemplate)
			{
				Debug.Print("creating hero from template with id: " + character.StringId, 0, Debug.DebugColor.White, 17592186044416UL);
				character = CharacterObject.CreateFrom(character, null);
			}
			else
			{
				Debug.Print("creating hero for character with id: " + character.StringId, 0, Debug.DebugColor.White, 17592186044416UL);
			}
			return new Hero(character.StringId, character, birthDay, deathDay);
		}

		// Token: 0x060012D0 RID: 4816 RVA: 0x000574F8 File Offset: 0x000556F8
		private static void InitializeHeroFromSettings(Hero hero, HeroCreator.HeroInitializationArgs initializationArgs)
		{
			hero.Mother = initializationArgs.Mother;
			hero.Father = initializationArgs.Father;
			hero.IsFemale = initializationArgs.IsFemale;
			hero.BornSettlement = (initializationArgs.HasBornSettlementBeenSet ? initializationArgs.BornSettlement : Campaign.Current.Models.HeroCreationModel.GetBornSettlement(hero));
			hero.PreferredUpgradeFormation = (initializationArgs.PreferredUpgradeFormation ?? Campaign.Current.Models.HeroCreationModel.GetPreferredUpgradeFormation(hero));
			hero.Clan = (initializationArgs.HasClanBeenSet ? initializationArgs.Clan : Campaign.Current.Models.HeroCreationModel.GetClan(hero));
			hero.Culture = (initializationArgs.Culture ?? Campaign.Current.Models.HeroCreationModel.GetCulture(hero, hero.BornSettlement, hero.Clan));
			hero.StaticBodyProperties = (initializationArgs.StaticBodyProperties ?? Campaign.Current.Models.HeroCreationModel.GetStaticBodyProperties(hero, initializationArgs.IsOffspring, 0.2f));
			hero.SupporterOf = initializationArgs.SupporterOf;
			hero.Level = initializationArgs.Level;
			hero.Weight = initializationArgs.Weight;
			hero.Build = initializationArgs.Build;
			if (initializationArgs.GenerateFirstAndFullName)
			{
				ValueTuple<TextObject, TextObject> valueTuple = Campaign.Current.Models.HeroCreationModel.GenerateFirstAndFullName(hero);
				TextObject item = valueTuple.Item1;
				TextObject item2 = valueTuple.Item2;
				hero.SetName(item2, item);
			}
			else
			{
				hero.SetName(initializationArgs.Name, initializationArgs.FirstName);
			}
			if (initializationArgs.Occupation != hero.Occupation)
			{
				hero.SetNewOccupation(initializationArgs.Occupation);
			}
			foreach (ValueTuple<TraitObject, int> valueTuple2 in Campaign.Current.Models.HeroCreationModel.GetTraitsForHero(hero))
			{
				TraitObject item3 = valueTuple2.Item1;
				int item4 = valueTuple2.Item2;
				hero.SetTraitLevel(item3, item4);
			}
			foreach (ValueTuple<SkillObject, int> valueTuple3 in Campaign.Current.Models.HeroCreationModel.GetDefaultSkillsForHero(hero))
			{
				SkillObject item5 = valueTuple3.Item1;
				int item6 = valueTuple3.Item2;
				hero.SetSkillValue(item5, item6);
			}
			if (initializationArgs.IsOffspring)
			{
				hero.HeroDeveloper.InitializeHeroDeveloper(true);
				hero.ClearTraits();
			}
			else if (hero.Age >= (float)Campaign.Current.Models.AgeModel.HeroComesOfAge)
			{
				hero.HeroDeveloper.InitializeHeroDeveloper(true);
			}
			Equipment civilianEquipment = Campaign.Current.Models.HeroCreationModel.GetCivilianEquipment(hero);
			EquipmentHelper.AssignHeroEquipmentFromEquipment(hero, civilianEquipment);
			Equipment battleEquipment = Campaign.Current.Models.HeroCreationModel.GetBattleEquipment(hero);
			EquipmentHelper.AssignHeroEquipmentFromEquipment(hero, battleEquipment);
			CampaignEventDispatcher.Instance.OnHeroCreated(initializationArgs.Hero, initializationArgs.IsOffspring);
		}

		// Token: 0x0200056E RID: 1390
		private class HeroInitializationArgs
		{
			// Token: 0x17000F5E RID: 3934
			// (get) Token: 0x0600500E RID: 20494 RVA: 0x0018E202 File Offset: 0x0018C402
			public Hero Hero { get; }

			// Token: 0x17000F5F RID: 3935
			// (get) Token: 0x0600500F RID: 20495 RVA: 0x0018E20A File Offset: 0x0018C40A
			// (set) Token: 0x06005010 RID: 20496 RVA: 0x0018E212 File Offset: 0x0018C412
			public TextObject Name { get; private set; }

			// Token: 0x17000F60 RID: 3936
			// (get) Token: 0x06005011 RID: 20497 RVA: 0x0018E21B File Offset: 0x0018C41B
			// (set) Token: 0x06005012 RID: 20498 RVA: 0x0018E223 File Offset: 0x0018C423
			public TextObject FirstName { get; private set; }

			// Token: 0x17000F61 RID: 3937
			// (get) Token: 0x06005013 RID: 20499 RVA: 0x0018E22C File Offset: 0x0018C42C
			// (set) Token: 0x06005014 RID: 20500 RVA: 0x0018E234 File Offset: 0x0018C434
			public Hero Mother { get; private set; }

			// Token: 0x17000F62 RID: 3938
			// (get) Token: 0x06005015 RID: 20501 RVA: 0x0018E23D File Offset: 0x0018C43D
			// (set) Token: 0x06005016 RID: 20502 RVA: 0x0018E245 File Offset: 0x0018C445
			public Hero Father { get; private set; }

			// Token: 0x17000F63 RID: 3939
			// (get) Token: 0x06005017 RID: 20503 RVA: 0x0018E24E File Offset: 0x0018C44E
			// (set) Token: 0x06005018 RID: 20504 RVA: 0x0018E256 File Offset: 0x0018C456
			public bool IsFemale { get; private set; }

			// Token: 0x17000F64 RID: 3940
			// (get) Token: 0x06005019 RID: 20505 RVA: 0x0018E25F File Offset: 0x0018C45F
			// (set) Token: 0x0600501A RID: 20506 RVA: 0x0018E267 File Offset: 0x0018C467
			public Settlement BornSettlement { get; private set; }

			// Token: 0x17000F65 RID: 3941
			// (get) Token: 0x0600501B RID: 20507 RVA: 0x0018E270 File Offset: 0x0018C470
			// (set) Token: 0x0600501C RID: 20508 RVA: 0x0018E278 File Offset: 0x0018C478
			public int Level { get; private set; }

			// Token: 0x17000F66 RID: 3942
			// (get) Token: 0x0600501D RID: 20509 RVA: 0x0018E281 File Offset: 0x0018C481
			// (set) Token: 0x0600501E RID: 20510 RVA: 0x0018E289 File Offset: 0x0018C489
			public float Weight { get; private set; }

			// Token: 0x17000F67 RID: 3943
			// (get) Token: 0x0600501F RID: 20511 RVA: 0x0018E292 File Offset: 0x0018C492
			// (set) Token: 0x06005020 RID: 20512 RVA: 0x0018E29A File Offset: 0x0018C49A
			public float Build { get; private set; }

			// Token: 0x17000F68 RID: 3944
			// (get) Token: 0x06005021 RID: 20513 RVA: 0x0018E2A3 File Offset: 0x0018C4A3
			// (set) Token: 0x06005022 RID: 20514 RVA: 0x0018E2AB File Offset: 0x0018C4AB
			public StaticBodyProperties? StaticBodyProperties { get; private set; }

			// Token: 0x17000F69 RID: 3945
			// (get) Token: 0x06005023 RID: 20515 RVA: 0x0018E2B4 File Offset: 0x0018C4B4
			// (set) Token: 0x06005024 RID: 20516 RVA: 0x0018E2BC File Offset: 0x0018C4BC
			public FormationClass? PreferredUpgradeFormation { get; private set; }

			// Token: 0x17000F6A RID: 3946
			// (get) Token: 0x06005025 RID: 20517 RVA: 0x0018E2C5 File Offset: 0x0018C4C5
			// (set) Token: 0x06005026 RID: 20518 RVA: 0x0018E2CD File Offset: 0x0018C4CD
			public Clan Clan { get; private set; }

			// Token: 0x17000F6B RID: 3947
			// (get) Token: 0x06005027 RID: 20519 RVA: 0x0018E2D6 File Offset: 0x0018C4D6
			// (set) Token: 0x06005028 RID: 20520 RVA: 0x0018E2DE File Offset: 0x0018C4DE
			public CultureObject Culture { get; private set; }

			// Token: 0x17000F6C RID: 3948
			// (get) Token: 0x06005029 RID: 20521 RVA: 0x0018E2E7 File Offset: 0x0018C4E7
			// (set) Token: 0x0600502A RID: 20522 RVA: 0x0018E2EF File Offset: 0x0018C4EF
			public Clan SupporterOf { get; private set; }

			// Token: 0x17000F6D RID: 3949
			// (get) Token: 0x0600502B RID: 20523 RVA: 0x0018E2F8 File Offset: 0x0018C4F8
			// (set) Token: 0x0600502C RID: 20524 RVA: 0x0018E300 File Offset: 0x0018C500
			public Occupation Occupation { get; private set; }

			// Token: 0x17000F6E RID: 3950
			// (get) Token: 0x0600502D RID: 20525 RVA: 0x0018E309 File Offset: 0x0018C509
			// (set) Token: 0x0600502E RID: 20526 RVA: 0x0018E311 File Offset: 0x0018C511
			public bool IsOffspring { get; private set; }

			// Token: 0x17000F6F RID: 3951
			// (get) Token: 0x0600502F RID: 20527 RVA: 0x0018E31A File Offset: 0x0018C51A
			// (set) Token: 0x06005030 RID: 20528 RVA: 0x0018E322 File Offset: 0x0018C522
			public bool GenerateFirstAndFullName { get; private set; }

			// Token: 0x17000F70 RID: 3952
			// (get) Token: 0x06005031 RID: 20529 RVA: 0x0018E32B File Offset: 0x0018C52B
			// (set) Token: 0x06005032 RID: 20530 RVA: 0x0018E333 File Offset: 0x0018C533
			public bool HasBornSettlementBeenSet { get; private set; }

			// Token: 0x17000F71 RID: 3953
			// (get) Token: 0x06005033 RID: 20531 RVA: 0x0018E33C File Offset: 0x0018C53C
			// (set) Token: 0x06005034 RID: 20532 RVA: 0x0018E344 File Offset: 0x0018C544
			public bool HasClanBeenSet { get; private set; }

			// Token: 0x06005035 RID: 20533 RVA: 0x0018E350 File Offset: 0x0018C550
			public HeroInitializationArgs(Hero hero, bool isOffspring)
			{
				DynamicBodyProperties dynamicBodyPropertiesBetweenMinMaxRange = CharacterHelper.GetDynamicBodyPropertiesBetweenMinMaxRange(hero.CharacterObject);
				this.Hero = hero;
				this.IsOffspring = isOffspring;
				this.Name = hero.Name;
				this.FirstName = hero.FirstName;
				this.Mother = hero.Mother;
				this.Father = hero.Father;
				this.IsFemale = hero.IsFemale;
				this.BornSettlement = null;
				this.Level = hero.Level;
				this.Weight = dynamicBodyPropertiesBetweenMinMaxRange.Weight;
				this.Build = dynamicBodyPropertiesBetweenMinMaxRange.Build;
				this.StaticBodyProperties = null;
				this.PreferredUpgradeFormation = null;
				this.Clan = null;
				this.SupporterOf = hero.SupporterOf;
				this.Occupation = hero.Occupation;
				this.Culture = null;
			}

			// Token: 0x06005036 RID: 20534 RVA: 0x0018E428 File Offset: 0x0018C628
			public HeroCreator.HeroInitializationArgs SetGenerateFirstAndFullName(bool value)
			{
				this.GenerateFirstAndFullName = value;
				return this;
			}

			// Token: 0x06005037 RID: 20535 RVA: 0x0018E432 File Offset: 0x0018C632
			public HeroCreator.HeroInitializationArgs SetName(TextObject name)
			{
				this.Name = name;
				return this;
			}

			// Token: 0x06005038 RID: 20536 RVA: 0x0018E43C File Offset: 0x0018C63C
			public HeroCreator.HeroInitializationArgs SetFirstName(TextObject firstName)
			{
				this.FirstName = firstName;
				return this;
			}

			// Token: 0x06005039 RID: 20537 RVA: 0x0018E446 File Offset: 0x0018C646
			public HeroCreator.HeroInitializationArgs SetMother(Hero mother)
			{
				this.Mother = mother;
				return this;
			}

			// Token: 0x0600503A RID: 20538 RVA: 0x0018E450 File Offset: 0x0018C650
			public HeroCreator.HeroInitializationArgs SetFather(Hero father)
			{
				this.Father = father;
				return this;
			}

			// Token: 0x0600503B RID: 20539 RVA: 0x0018E45A File Offset: 0x0018C65A
			public HeroCreator.HeroInitializationArgs SetIsFemale(bool isFemale)
			{
				this.IsFemale = isFemale;
				return this;
			}

			// Token: 0x0600503C RID: 20540 RVA: 0x0018E464 File Offset: 0x0018C664
			public HeroCreator.HeroInitializationArgs SetBornSettlement(Settlement bornSettlement)
			{
				this.BornSettlement = bornSettlement;
				this.HasBornSettlementBeenSet = true;
				return this;
			}

			// Token: 0x0600503D RID: 20541 RVA: 0x0018E475 File Offset: 0x0018C675
			public HeroCreator.HeroInitializationArgs SetLevel(int level)
			{
				this.Level = level;
				return this;
			}

			// Token: 0x0600503E RID: 20542 RVA: 0x0018E480 File Offset: 0x0018C680
			public HeroCreator.HeroInitializationArgs SetAppearance(StaticBodyProperties? staticBodyProperties, float weight = -1f, float build = -1f, int hair = -1, int beard = -1, int tattoo = -1)
			{
				if (weight > 0f)
				{
					this.Weight = weight;
				}
				if (build > 0f)
				{
					this.Build = build;
				}
				BodyProperties bodyProperties = new BodyProperties(new DynamicBodyProperties(this.Hero.Age, this.Weight, this.Build), staticBodyProperties ?? default(StaticBodyProperties));
				FaceGen.SetHair(ref bodyProperties, hair, beard, tattoo);
				this.StaticBodyProperties = new StaticBodyProperties?(bodyProperties.StaticProperties);
				return this;
			}

			// Token: 0x0600503F RID: 20543 RVA: 0x0018E50B File Offset: 0x0018C70B
			public HeroCreator.HeroInitializationArgs SetPreferredUpgradeFormation(FormationClass preferredUpgradeFormation)
			{
				this.PreferredUpgradeFormation = new FormationClass?(preferredUpgradeFormation);
				return this;
			}

			// Token: 0x06005040 RID: 20544 RVA: 0x0018E51A File Offset: 0x0018C71A
			public HeroCreator.HeroInitializationArgs SetClan(Clan clan)
			{
				this.Clan = clan;
				this.HasClanBeenSet = true;
				return this;
			}

			// Token: 0x06005041 RID: 20545 RVA: 0x0018E52B File Offset: 0x0018C72B
			public HeroCreator.HeroInitializationArgs SetCulture(CultureObject culture)
			{
				this.Culture = culture;
				return this;
			}

			// Token: 0x06005042 RID: 20546 RVA: 0x0018E535 File Offset: 0x0018C735
			public HeroCreator.HeroInitializationArgs SetSupporterOf(Clan supporterOf)
			{
				this.SupporterOf = supporterOf;
				return this;
			}

			// Token: 0x06005043 RID: 20547 RVA: 0x0018E53F File Offset: 0x0018C73F
			public HeroCreator.HeroInitializationArgs SetOccupation(Occupation occupation)
			{
				this.Occupation = occupation;
				return this;
			}
		}
	}
}
