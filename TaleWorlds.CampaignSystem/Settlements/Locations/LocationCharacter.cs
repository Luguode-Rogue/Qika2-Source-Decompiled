using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.Settlements.Locations
{
	// Token: 0x020003E0 RID: 992
	public class LocationCharacter
	{
		// Token: 0x17000E40 RID: 3648
		// (get) Token: 0x06003BD9 RID: 15321 RVA: 0x000F29F9 File Offset: 0x000F0BF9
		public CharacterObject Character
		{
			get
			{
				return (CharacterObject)this.AgentData.AgentCharacter;
			}
		}

		// Token: 0x17000E41 RID: 3649
		// (get) Token: 0x06003BDA RID: 15322 RVA: 0x000F2A0B File Offset: 0x000F0C0B
		public IAgentOriginBase AgentOrigin
		{
			get
			{
				return this.AgentData.AgentOrigin;
			}
		}

		// Token: 0x17000E42 RID: 3650
		// (get) Token: 0x06003BDB RID: 15323 RVA: 0x000F2A18 File Offset: 0x000F0C18
		public AgentData AgentData { get; }

		// Token: 0x17000E43 RID: 3651
		// (get) Token: 0x06003BDC RID: 15324 RVA: 0x000F2A20 File Offset: 0x000F0C20
		public bool UseCivilianEquipment { get; }

		// Token: 0x17000E44 RID: 3652
		// (get) Token: 0x06003BDD RID: 15325 RVA: 0x000F2A28 File Offset: 0x000F0C28
		public string ActionSetCode { get; }

		// Token: 0x17000E45 RID: 3653
		// (get) Token: 0x06003BDE RID: 15326 RVA: 0x000F2A30 File Offset: 0x000F0C30
		public string AlarmedActionSetCode { get; }

		// Token: 0x17000E46 RID: 3654
		// (get) Token: 0x06003BDF RID: 15327 RVA: 0x000F2A38 File Offset: 0x000F0C38
		// (set) Token: 0x06003BE0 RID: 15328 RVA: 0x000F2A40 File Offset: 0x000F0C40
		public string SpecialTargetTag { get; set; }

		// Token: 0x17000E47 RID: 3655
		// (get) Token: 0x06003BE1 RID: 15329 RVA: 0x000F2A49 File Offset: 0x000F0C49
		// (set) Token: 0x06003BE2 RID: 15330 RVA: 0x000F2A51 File Offset: 0x000F0C51
		public bool ForceSpawnInSpecialTargetTag { get; set; }

		// Token: 0x17000E48 RID: 3656
		// (get) Token: 0x06003BE3 RID: 15331 RVA: 0x000F2A5A File Offset: 0x000F0C5A
		public LocationCharacter.AddBehaviorsDelegate AddBehaviors { get; }

		// Token: 0x17000E49 RID: 3657
		// (get) Token: 0x06003BE4 RID: 15332 RVA: 0x000F2A62 File Offset: 0x000F0C62
		public LocationCharacter.AfterAgentCreatedDelegate AfterAgentCreated { get; }

		// Token: 0x17000E4A RID: 3658
		// (get) Token: 0x06003BE5 RID: 15333 RVA: 0x000F2A6A File Offset: 0x000F0C6A
		public bool FixedLocation { get; }

		// Token: 0x17000E4B RID: 3659
		// (get) Token: 0x06003BE6 RID: 15334 RVA: 0x000F2A72 File Offset: 0x000F0C72
		// (set) Token: 0x06003BE7 RID: 15335 RVA: 0x000F2A7A File Offset: 0x000F0C7A
		public Alley MemberOfAlley { get; private set; }

		// Token: 0x17000E4C RID: 3660
		// (get) Token: 0x06003BE8 RID: 15336 RVA: 0x000F2A83 File Offset: 0x000F0C83
		public ItemObject SpecialItem { get; }

		// Token: 0x06003BE9 RID: 15337 RVA: 0x000F2A8C File Offset: 0x000F0C8C
		public LocationCharacter(AgentData agentData, LocationCharacter.AddBehaviorsDelegate addBehaviorsDelegate, string spawnTag, bool fixedLocation, LocationCharacter.CharacterRelations characterRelation, string actionSetCode, bool useCivilianEquipment, bool isFixedCharacter = false, ItemObject specialItem = null, bool isHidden = false, bool isVisualTracked = false, bool overrideBodyProperties = true, LocationCharacter.AfterAgentCreatedDelegate afterAgentCreated = null, bool forceSpawnOnSpecialTargetTag = false)
		{
			this.AgentData = agentData;
			if (Campaign.Current.GameMode == CampaignGameMode.Campaign)
			{
				int seed = -2;
				if (overrideBodyProperties)
				{
					seed = (isFixedCharacter ? (Settlement.CurrentSettlement.StringId + "_" + this.Character.StringId).GetDeterministicHashCode() : agentData.AgentEquipmentSeed);
				}
				this.AgentData.BodyProperties(this.Character.GetBodyProperties(this.Character.Equipment, seed));
			}
			this.AddBehaviors = addBehaviorsDelegate;
			this.SpecialTargetTag = spawnTag;
			this.FixedLocation = fixedLocation;
			this.ActionSetCode = (actionSetCode ?? TaleWorlds.Core.ActionSetCode.GenerateActionSetNameWithSuffix(this.AgentData.AgentMonster, this.AgentData.AgentCharacter.IsFemale, "_villager"));
			this.AlarmedActionSetCode = TaleWorlds.Core.ActionSetCode.GenerateActionSetNameWithSuffix(this.AgentData.AgentMonster, this.AgentData.AgentIsFemale, "_villager");
			this.PrefabNamesForBones = new Dictionary<sbyte, string>();
			this.CharacterRelation = characterRelation;
			this.SpecialItem = specialItem;
			this.UseCivilianEquipment = useCivilianEquipment;
			this.AfterAgentCreated = afterAgentCreated;
			this.IsVisualTracked = isVisualTracked;
			if (forceSpawnOnSpecialTargetTag)
			{
				this.ForceSpawnInSpecialTargetTag = true;
			}
		}

		// Token: 0x06003BEA RID: 15338 RVA: 0x000F2BB9 File Offset: 0x000F0DB9
		public void SetAlleyOfCharacter(Alley alley)
		{
			this.MemberOfAlley = alley;
		}

		// Token: 0x06003BEB RID: 15339 RVA: 0x000F2BC4 File Offset: 0x000F0DC4
		public static LocationCharacter CreateBodyguardHero(Hero hero, MobileParty party, LocationCharacter.AddBehaviorsDelegate addBehaviorsDelegate)
		{
			UniqueTroopDescriptor uniqueNo = new UniqueTroopDescriptor(FlattenedTroopRoster.GenerateUniqueNoFromParty(party, 0));
			Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(hero.CharacterObject.Race, "_settlement");
			return new LocationCharacter(new AgentData(new PartyAgentOrigin(PartyBase.MainParty, hero.CharacterObject, -1, uniqueNo, false, false)).Monster(monsterWithSuffix).NoHorses(true), addBehaviorsDelegate, "npc_common_limited", false, LocationCharacter.CharacterRelations.Friendly, null, !PlayerEncounter.LocationEncounter.Settlement.IsVillage, false, null, false, false, true, null, false);
		}

		// Token: 0x04001234 RID: 4660
		public bool IsVisualTracked;

		// Token: 0x0400123D RID: 4669
		public Dictionary<sbyte, string> PrefabNamesForBones;

		// Token: 0x0400123F RID: 4671
		public LocationCharacter.CharacterRelations CharacterRelation;

		// Token: 0x020007CD RID: 1997
		// (Invoke) Token: 0x06006604 RID: 26116
		public delegate void AddBehaviorsDelegate(IAgent agent);

		// Token: 0x020007CE RID: 1998
		// (Invoke) Token: 0x06006608 RID: 26120
		public delegate void AfterAgentCreatedDelegate(IAgent agent);

		// Token: 0x020007CF RID: 1999
		public enum CharacterRelations
		{
			// Token: 0x04002028 RID: 8232
			Neutral,
			// Token: 0x04002029 RID: 8233
			Friendly,
			// Token: 0x0400202A RID: 8234
			Enemy
		}
	}
}
