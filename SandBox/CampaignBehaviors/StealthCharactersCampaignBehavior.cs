using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace SandBox.CampaignBehaviors
{
	// Token: 0x020000E5 RID: 229
	public class StealthCharactersCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000B10 RID: 2832 RVA: 0x00051994 File Offset: 0x0004FB94
		public override void RegisterEvents()
		{
			CampaignEvents.LocationCharactersAreReadyToSpawnEvent.AddNonSerializedListener(this, new Action<Dictionary<string, int>>(this.LocationCharactersAreReadyToSpawn));
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x000519B0 File Offset: 0x0004FBB0
		private void LocationCharactersAreReadyToSpawn(Dictionary<string, int> unusedPoints)
		{
			Settlement settlement = PlayerEncounter.LocationEncounter.Settlement;
			if (settlement.IsHideout)
			{
				return;
			}
			Location location = settlement.LocationComplex.GetListOfLocations().First<Location>();
			int num;
			if (unusedPoints.TryGetValue("stealth_agent", out num) && num > 0)
			{
				location.AddLocationCharacters(new CreateLocationCharacterDelegate(this.CreateStealthCharacter), settlement.Culture, LocationCharacter.CharacterRelations.Enemy, num);
			}
			if (unusedPoints.TryGetValue("stealth_agent_forced", out num) && num > 0)
			{
				location.AddLocationCharacters(new CreateLocationCharacterDelegate(this.CreteForcedStealthCharacter), settlement.Culture, LocationCharacter.CharacterRelations.Enemy, num);
			}
			if (unusedPoints.TryGetValue("disguise_default_agent", out num) && num > 0)
			{
				location.AddLocationCharacters(new CreateLocationCharacterDelegate(this.CreateDisguiseDefaultCharacter), settlement.Culture, LocationCharacter.CharacterRelations.Enemy, num);
			}
			if (unusedPoints.TryGetValue("disguise_officer_agent", out num) && num > 0)
			{
				location.AddLocationCharacters(new CreateLocationCharacterDelegate(this.CreateDisguiseOfficerCharacter), settlement.Culture, LocationCharacter.CharacterRelations.Enemy, num);
			}
			if (unusedPoints.TryGetValue("disguise_shadow_agent", out num) && num > 0)
			{
				location.AddLocationCharacters(new CreateLocationCharacterDelegate(this.CreateDisguiseShadowTargetCharacter), settlement.Culture, LocationCharacter.CharacterRelations.Enemy, num);
			}
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x00051AC3 File Offset: 0x0004FCC3
		private LocationCharacter CreateStealthCharacter(CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			return this.CreateStealthAgentInternal("stealth_agent", "stealth_character");
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x00051AD5 File Offset: 0x0004FCD5
		private LocationCharacter CreteForcedStealthCharacter(CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			LocationCharacter locationCharacter = this.CreateStealthAgentInternal("stealth_agent_forced", "stealth_character");
			locationCharacter.ForceSpawnInSpecialTargetTag = true;
			return locationCharacter;
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x00051AEE File Offset: 0x0004FCEE
		private LocationCharacter CreateDisguiseDefaultCharacter(CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			return this.CreateStealthAgentInternal("disguise_default_agent", "disguise_default_character");
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x00051B00 File Offset: 0x0004FD00
		private LocationCharacter CreateDisguiseOfficerCharacter(CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			return this.CreateStealthAgentInternal("disguise_officer_agent", "disguise_officer_character");
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x00051B12 File Offset: 0x0004FD12
		private LocationCharacter CreateDisguiseShadowTargetCharacter(CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			return this.CreateStealthAgentInternal("disguise_shadow_agent", "disguise_shadow_target");
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x00051B24 File Offset: 0x0004FD24
		private LocationCharacter CreateStealthAgentInternal(string spawnTag, string characterId)
		{
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>(characterId);
			int minValue;
			int maxValue;
			Campaign.Current.Models.AgeModel.GetAgeLimitForLocation(@object, out minValue, out maxValue, "");
			return new LocationCharacter(new AgentData(new SimpleAgentOrigin(@object, -1, null, default(UniqueTroopDescriptor))).Monster(FaceGen.GetMonsterWithSuffix(@object.Race, "_settlement_slow")).Age(MBRandom.RandomInt(minValue, maxValue)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddStealthAgentBehaviors), spawnTag, true, LocationCharacter.CharacterRelations.Enemy, null, true, false, null, false, false, true, null, false);
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x00051BB9 File Offset: 0x0004FDB9
		public override void SyncData(IDataStore dataStore)
		{
		}
	}
}
