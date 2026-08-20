using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using NavalDLC.Storyline;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000179 RID: 377
	public class PortCharactersCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x060018E5 RID: 6373 RVA: 0x000AD48B File Offset: 0x000AB68B
		public override void RegisterEvents()
		{
			CampaignEvents.OnAfterSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnAfterSessionLaunched));
			CampaignEvents.LocationCharactersAreReadyToSpawnEvent.AddNonSerializedListener(this, new Action<Dictionary<string, int>>(this.LocationCharactersAreReadyToSpawn));
		}

		// Token: 0x060018E6 RID: 6374 RVA: 0x000AD4BB File Offset: 0x000AB6BB
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x060018E7 RID: 6375 RVA: 0x000AD4BD File Offset: 0x000AB6BD
		private void OnAfterSessionLaunched(CampaignGameStarter campaignGameSystemStarter)
		{
			PortCharactersCampaignBehavior.AddDialogs(campaignGameSystemStarter);
		}

		// Token: 0x060018E8 RID: 6376 RVA: 0x000AD4C8 File Offset: 0x000AB6C8
		private void LocationCharactersAreReadyToSpawn(Dictionary<string, int> unusedUsablePointCount)
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			Location location = (currentSettlement != null) ? currentSettlement.LocationComplex.GetLocationWithId("port") : null;
			if (location != null && !NavalStorylineData.IsNavalStoryLineActive())
			{
				int num;
				if (unusedUsablePointCount.TryGetValue("sp_shipwright", out num))
				{
					location.AddLocationCharacters(new CreateLocationCharacterDelegate(PortCharactersCampaignBehavior.CreateShipWright), Settlement.CurrentSettlement.Culture, LocationCharacter.CharacterRelations.Neutral, 1);
				}
				if (unusedUsablePointCount.TryGetValue("merchant_carpenter", out num))
				{
					int count = 1 + (int)((float)num * 0.35f);
					location.AddLocationCharacters(new CreateLocationCharacterDelegate(PortCharactersCampaignBehavior.CreatePortMerchant), Settlement.CurrentSettlement.Culture, LocationCharacter.CharacterRelations.Neutral, count);
				}
				if (unusedUsablePointCount.TryGetValue("npc_common", out num))
				{
					float num2 = (float)num * 0.2f;
					location.AddLocationCharacters(new CreateLocationCharacterDelegate(PortCharactersCampaignBehavior.CreateTownsPeopleMale), Settlement.CurrentSettlement.Culture, LocationCharacter.CharacterRelations.Neutral, (int)num2);
					float num3 = (float)num * 0.1f;
					location.AddLocationCharacters(new CreateLocationCharacterDelegate(PortCharactersCampaignBehavior.CreateTownsPeopleFemale), Settlement.CurrentSettlement.Culture, LocationCharacter.CharacterRelations.Neutral, (int)num3);
				}
				if (unusedUsablePointCount.TryGetValue("npc_common_limited", out num))
				{
					float num4 = (float)num * 0.6f;
					location.AddLocationCharacters(new CreateLocationCharacterDelegate(PortCharactersCampaignBehavior.CreateTownsManCarryingStuff), Settlement.CurrentSettlement.Culture, LocationCharacter.CharacterRelations.Neutral, (int)num4);
				}
				if (unusedUsablePointCount.TryGetValue("shipyard_worker", out num))
				{
					float num5 = (float)num * 1f;
					location.AddLocationCharacters(new CreateLocationCharacterDelegate(PortCharactersCampaignBehavior.CreateShipyardWorker), Settlement.CurrentSettlement.Culture, LocationCharacter.CharacterRelations.Neutral, (int)num5);
				}
				if (unusedUsablePointCount.TryGetValue("market_worker", out num))
				{
					float num6 = (float)num * 0.75f;
					location.AddLocationCharacters(new CreateLocationCharacterDelegate(PortCharactersCampaignBehavior.CreatePortMarketWorker), Settlement.CurrentSettlement.Culture, LocationCharacter.CharacterRelations.Neutral, (int)num6);
				}
				if (unusedUsablePointCount.TryGetValue("static_npc", out num))
				{
					location.AddLocationCharacters(new CreateLocationCharacterDelegate(PortCharactersCampaignBehavior.CreateStaticTownsPeopleMale), Settlement.CurrentSettlement.Culture, LocationCharacter.CharacterRelations.Neutral, num);
				}
				if (unusedUsablePointCount.TryGetValue("musician", out num) && num > 0)
				{
					location.AddLocationCharacters(new CreateLocationCharacterDelegate(PortCharactersCampaignBehavior.CreateMusician), Settlement.CurrentSettlement.Culture, LocationCharacter.CharacterRelations.Neutral, num);
				}
			}
		}

		// Token: 0x060018E9 RID: 6377 RVA: 0x000AD6D4 File Offset: 0x000AB8D4
		private static LocationCharacter CreateTownsManCarryingStuff(CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject townsman = culture.Townsman;
			Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(townsman.Race, "_settlement_slow");
			ValueTuple<string, string, bool> randomActionSetSuffixAndItem = PortCharactersCampaignBehavior.GetRandomActionSetSuffixAndItem();
			string item = randomActionSetSuffixAndItem.Item1;
			string item2 = randomActionSetSuffixAndItem.Item2;
			bool item3 = randomActionSetSuffixAndItem.Item3;
			int minValue;
			int maxValue;
			Campaign.Current.Models.AgeModel.GetAgeLimitForLocation(townsman, out minValue, out maxValue, "TownsfolkCarryingStuff");
			AgentData agentData = new AgentData(new SimpleAgentOrigin(townsman, -1, null, default(UniqueTroopDescriptor))).Monster(monsterWithSuffix).Age(MBRandom.RandomInt(minValue, maxValue));
			ItemObject @object = Game.Current.ObjectManager.GetObject<ItemObject>(item2);
			LocationCharacter locationCharacter = new LocationCharacter(agentData, new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddWandererBehaviors), "npc_common_limited", false, relation, ActionSetCode.GenerateActionSetNameWithSuffix(agentData.AgentMonster, townsman.IsFemale, item), true, false, @object, false, false, true, null, false);
			if (@object == null)
			{
				locationCharacter.PrefabNamesForBones.Add(item3 ? agentData.AgentMonster.MainHandItemBoneIndex : agentData.AgentMonster.OffHandItemBoneIndex, item2);
			}
			return locationCharacter;
		}

		// Token: 0x060018EA RID: 6378 RVA: 0x000AD7E4 File Offset: 0x000AB9E4
		private static LocationCharacter CreateTownsPeopleMale(CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject townsman = culture.Townsman;
			Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(townsman.Race, "_settlement_slow");
			Tuple<string, Monster> tuple = new Tuple<string, Monster>(ActionSetCode.GenerateActionSetNameWithSuffix(monsterWithSuffix, false, "_villager_2"), monsterWithSuffix);
			int minValue;
			int maxValue;
			Campaign.Current.Models.AgeModel.GetAgeLimitForLocation(townsman, out minValue, out maxValue, "");
			return new LocationCharacter(new AgentData(new SimpleAgentOrigin(townsman, -1, null, default(UniqueTroopDescriptor))).Monster(tuple.Item2).Age(MBRandom.RandomInt(minValue, maxValue)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddIndoorWandererBehaviors), "npc_common", false, relation, tuple.Item1, true, false, null, false, false, true, null, false);
		}

		// Token: 0x060018EB RID: 6379 RVA: 0x000AD89C File Offset: 0x000ABA9C
		private static LocationCharacter CreateStaticTownsPeopleMale(CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject townsman = culture.Townsman;
			Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(townsman.Race, "_settlement_slow");
			Tuple<string, Monster> tuple = new Tuple<string, Monster>(ActionSetCode.GenerateActionSetNameWithSuffix(monsterWithSuffix, false, "_villager_2"), monsterWithSuffix);
			int minValue;
			int maxValue;
			Campaign.Current.Models.AgeModel.GetAgeLimitForLocation(townsman, out minValue, out maxValue, "");
			return new LocationCharacter(new AgentData(new SimpleAgentOrigin(townsman, -1, null, default(UniqueTroopDescriptor))).Monster(tuple.Item2).Age(MBRandom.RandomInt(minValue, maxValue)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddIndoorWandererBehaviors), "static_npc", false, relation, tuple.Item1, true, false, null, false, false, true, null, false);
		}

		// Token: 0x060018EC RID: 6380 RVA: 0x000AD954 File Offset: 0x000ABB54
		private static LocationCharacter CreateTownsPeopleFemale(CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject townswoman = culture.Townswoman;
			Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(townswoman.Race, "_settlement_slow");
			Tuple<string, Monster> tuple = new Tuple<string, Monster>(ActionSetCode.GenerateActionSetNameWithSuffix(monsterWithSuffix, true, "_villager_2"), monsterWithSuffix);
			int minValue;
			int maxValue;
			Campaign.Current.Models.AgeModel.GetAgeLimitForLocation(townswoman, out minValue, out maxValue, "");
			return new LocationCharacter(new AgentData(new SimpleAgentOrigin(townswoman, -1, null, default(UniqueTroopDescriptor))).Monster(tuple.Item2).Age(MBRandom.RandomInt(minValue, maxValue)).IsFemale(true), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddIndoorWandererBehaviors), "npc_common", false, relation, tuple.Item1, true, false, null, false, false, true, null, false);
		}

		// Token: 0x060018ED RID: 6381 RVA: 0x000ADA10 File Offset: 0x000ABC10
		private static LocationCharacter CreateShipyardWorker(CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject shipyardWorker = culture.ShipyardWorker;
			Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(shipyardWorker.Race, "_settlement_slow");
			Tuple<string, Monster> tuple = new Tuple<string, Monster>(ActionSetCode.GenerateActionSetNameWithSuffix(monsterWithSuffix, false, "_villager_2"), monsterWithSuffix);
			int minValue;
			int maxValue;
			Campaign.Current.Models.AgeModel.GetAgeLimitForLocation(shipyardWorker, out minValue, out maxValue, "");
			return new LocationCharacter(new AgentData(new SimpleAgentOrigin(shipyardWorker, -1, null, default(UniqueTroopDescriptor))).Monster(tuple.Item2).Age(MBRandom.RandomInt(minValue, maxValue)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddIndoorWandererBehaviors), "shipyard_worker", true, relation, tuple.Item1, true, false, null, false, false, true, null, false);
		}

		// Token: 0x060018EE RID: 6382 RVA: 0x000ADAC8 File Offset: 0x000ABCC8
		private static LocationCharacter CreatePortMarketWorker(CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject shipyardWorker = culture.ShipyardWorker;
			Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(shipyardWorker.Race, "_settlement_slow");
			Tuple<string, Monster> tuple = new Tuple<string, Monster>(ActionSetCode.GenerateActionSetNameWithSuffix(monsterWithSuffix, false, "_villager_2"), monsterWithSuffix);
			int minValue;
			int maxValue;
			Campaign.Current.Models.AgeModel.GetAgeLimitForLocation(shipyardWorker, out minValue, out maxValue, "");
			return new LocationCharacter(new AgentData(new SimpleAgentOrigin(shipyardWorker, -1, null, default(UniqueTroopDescriptor))).Monster(tuple.Item2).Age(MBRandom.RandomInt(minValue, maxValue)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddIndoorWandererBehaviors), "market_worker", true, relation, tuple.Item1, true, false, null, false, false, true, null, false);
		}

		// Token: 0x060018EF RID: 6383 RVA: 0x000ADB80 File Offset: 0x000ABD80
		private static LocationCharacter CreatePortMerchant(CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject merchant = culture.Merchant;
			Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(merchant.Race, "_settlement_slow");
			Tuple<string, Monster> tuple = new Tuple<string, Monster>(ActionSetCode.GenerateActionSetNameWithSuffix(monsterWithSuffix, false, "_villager_2"), monsterWithSuffix);
			int minValue;
			int maxValue;
			Campaign.Current.Models.AgeModel.GetAgeLimitForLocation(merchant, out minValue, out maxValue, "");
			return new LocationCharacter(new AgentData(new SimpleAgentOrigin(merchant, -1, null, default(UniqueTroopDescriptor))).Monster(tuple.Item2).Age(MBRandom.RandomInt(minValue, maxValue)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddFixedCharacterBehaviors), "shipyard_shop_worker", false, relation, tuple.Item1, true, false, null, false, false, true, null, false);
		}

		// Token: 0x060018F0 RID: 6384 RVA: 0x000ADC38 File Offset: 0x000ABE38
		private static LocationCharacter CreateMusician(CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject musician = culture.Musician;
			Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(musician.Race, "_settlement");
			int minValue;
			int maxValue;
			Campaign.Current.Models.AgeModel.GetAgeLimitForLocation(musician, out minValue, out maxValue, "");
			AgentData agentData = new AgentData(new SimpleAgentOrigin(musician, -1, null, default(UniqueTroopDescriptor))).Monster(monsterWithSuffix).Age(MBRandom.RandomInt(minValue, maxValue));
			return new LocationCharacter(agentData, new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddWandererBehaviors), "musician", true, relation, ActionSetCode.GenerateActionSetNameWithSuffix(agentData.AgentMonster, agentData.AgentIsFemale, "_musician"), true, false, null, false, false, true, null, false);
		}

		// Token: 0x060018F1 RID: 6385 RVA: 0x000ADCEC File Offset: 0x000ABEEC
		private static LocationCharacter CreateShipWright(CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject shipwright = culture.Shipwright;
			Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(shipwright.Race, "_settlement_slow");
			Tuple<string, Monster> tuple = new Tuple<string, Monster>(ActionSetCode.GenerateActionSetNameWithSuffix(monsterWithSuffix, false, "_villager_2"), monsterWithSuffix);
			int minValue;
			int maxValue;
			Campaign.Current.Models.AgeModel.GetAgeLimitForLocation(shipwright, out minValue, out maxValue, "");
			return new LocationCharacter(new AgentData(new SimpleAgentOrigin(shipwright, -1, null, default(UniqueTroopDescriptor))).Monster(tuple.Item2).Age(MBRandom.RandomInt(minValue, maxValue)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddFixedCharacterBehaviors), "sp_shipwright", true, relation, tuple.Item1, true, false, null, false, false, true, null, false);
		}

		// Token: 0x060018F2 RID: 6386 RVA: 0x000ADDA4 File Offset: 0x000ABFA4
		public static ValueTuple<string, string, bool> GetRandomActionSetSuffixAndItem()
		{
			string item = PortCharactersCampaignBehavior._itemToCarryAndIsMainHandData.GetRandomElement<ValueTuple<string, bool>>().Item1;
			if (item == "wood_load")
			{
				return new ValueTuple<string, string, bool>("_worker_carry_wood_on_shoulder", item, true);
			}
			if (item == "bucket_filled")
			{
				return new ValueTuple<string, string, bool>("_villager_carry_bucket_on_lefthand", item, false);
			}
			if (!(item == "carry_fish_stick"))
			{
				return new ValueTuple<string, string, bool>("_worker_carry_wood_on_shoulder", item, true);
			}
			return new ValueTuple<string, string, bool>("_villager_carry_fish_buckets", item, false);
		}

		// Token: 0x060018F3 RID: 6387 RVA: 0x000ADE20 File Offset: 0x000AC020
		private static void AddDialogs(CampaignGameStarter campaignGameSystemStarter)
		{
			campaignGameSystemStarter.AddDialogLine("shipwright_dialog_start", "start", "close_window", "{=PZk5f99h}Greetings, {?PLAYER.GENDER}madam{?}sir{\\?}. This is where we lay the keels, fit the planks, and nail them all together.", new ConversationSentence.OnConditionDelegate(PortCharactersCampaignBehavior.shipwright_default_dialog_start), null, 100, null);
			campaignGameSystemStarter.AddDialogLine("shipyard_market_worker", "start", "close_window", "{=!}Greetings, {?PLAYER.GENDER}madam{?}sir{\\?}. This is where we pack the stores for all those sailors and travelers about to put to sea.", new ConversationSentence.OnConditionDelegate(PortCharactersCampaignBehavior.shipyard_marker_worker_default_dialog_start), null, 100, null);
		}

		// Token: 0x060018F4 RID: 6388 RVA: 0x000ADE84 File Offset: 0x000AC084
		[return: TupleElementNames(new string[]
		{
			"ConversationCharacterOccupation",
			"ConversationCharacterSpecialTag"
		})]
		private static ValueTuple<Occupation, string> GetConversationCharacterInfo()
		{
			if (Campaign.Current.ConversationManager.OneToOneConversationCharacter != null && Campaign.Current.ConversationManager.OneToOneConversationAgent != null && Settlement.CurrentSettlement != null && Settlement.CurrentSettlement.LocationComplex != null)
			{
				CharacterObject oneToOneConversationCharacter = Campaign.Current.ConversationManager.OneToOneConversationCharacter;
				IAgent oneToOneConversationAgent = Campaign.Current.ConversationManager.OneToOneConversationAgent;
				LocationCharacter locationCharacter = Settlement.CurrentSettlement.LocationComplex.FindCharacter(oneToOneConversationAgent);
				string item = (locationCharacter != null) ? locationCharacter.SpecialTargetTag : null;
				return new ValueTuple<Occupation, string>(oneToOneConversationCharacter.Occupation, item);
			}
			return new ValueTuple<Occupation, string>(Occupation.NotAssigned, string.Empty);
		}

		// Token: 0x060018F5 RID: 6389 RVA: 0x000ADF1C File Offset: 0x000AC11C
		private static bool shipwright_default_dialog_start()
		{
			ValueTuple<Occupation, string> conversationCharacterInfo = PortCharactersCampaignBehavior.GetConversationCharacterInfo();
			return conversationCharacterInfo.Item1 == Occupation.ShipWright && (conversationCharacterInfo.Item2 == "shipyard_worker" || conversationCharacterInfo.Item2 == "sp_shipwright");
		}

		// Token: 0x060018F6 RID: 6390 RVA: 0x000ADF60 File Offset: 0x000AC160
		private static bool shipyard_marker_worker_default_dialog_start()
		{
			ValueTuple<Occupation, string> conversationCharacterInfo = PortCharactersCampaignBehavior.GetConversationCharacterInfo();
			return conversationCharacterInfo.Item1 == Occupation.ShipWright && conversationCharacterInfo.Item2 == "market_worker";
		}

		// Token: 0x04000C75 RID: 3189
		private const float PortTownsmanCarryingStuffSpawnPercentage = 0.6f;

		// Token: 0x04000C76 RID: 3190
		private const float PortTownsmanSpawnPercentageMale = 0.2f;

		// Token: 0x04000C77 RID: 3191
		private const float PortTownsmanSpawnPercentageFemale = 0.1f;

		// Token: 0x04000C78 RID: 3192
		private const float ShipyardWorkerSpawnPercentage = 1f;

		// Token: 0x04000C79 RID: 3193
		private const float MarketWorkerSpawnPercentage = 0.75f;

		// Token: 0x04000C7A RID: 3194
		private const float CarpenterSpawnPercentage = 0.35f;

		// Token: 0x04000C7B RID: 3195
		private static List<ValueTuple<string, bool>> _itemToCarryAndIsMainHandData = new List<ValueTuple<string, bool>>
		{
			new ValueTuple<string, bool>("wood_load", true),
			new ValueTuple<string, bool>("bucket_filled", false),
			new ValueTuple<string, bool>("carry_fish_stick", false)
		};
	}
}
