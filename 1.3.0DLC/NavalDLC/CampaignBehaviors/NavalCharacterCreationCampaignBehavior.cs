using System;
using System.Collections.Generic;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000169 RID: 361
	public class NavalCharacterCreationCampaignBehavior : CampaignBehaviorBase, ICharacterCreationContentHandler
	{
		// Token: 0x06001780 RID: 6016 RVA: 0x000A0824 File Offset: 0x0009EA24
		private string GetMotherEquipmentId(CharacterCreationManager characterCreationManager, string occupationType, string cultureId)
		{
			string str;
			characterCreationManager.CharacterCreationContent.TryGetEquipmentToUse(occupationType, out str);
			return "mother_char_creation_" + str + "_" + cultureId;
		}

		// Token: 0x06001781 RID: 6017 RVA: 0x000A0854 File Offset: 0x0009EA54
		private string GetFatherEquipmentId(CharacterCreationManager characterCreationManager, string occupationType, string cultureId)
		{
			string str;
			characterCreationManager.CharacterCreationContent.TryGetEquipmentToUse(occupationType, out str);
			return "father_char_creation_" + str + "_" + cultureId;
		}

		// Token: 0x06001782 RID: 6018 RVA: 0x000A0884 File Offset: 0x0009EA84
		private string GetPlayerEquipmentId(CharacterCreationManager characterCreationManager, string occupationType, string cultureId, bool isFemale)
		{
			string text;
			characterCreationManager.CharacterCreationContent.TryGetEquipmentToUse(occupationType, out text);
			return string.Concat(new string[]
			{
				"player_char_creation_",
				cultureId,
				"_",
				text,
				"_",
				isFemale ? "f" : "m"
			});
		}

		// Token: 0x06001783 RID: 6019 RVA: 0x000A08DE File Offset: 0x0009EADE
		public override void RegisterEvents()
		{
			CampaignEvents.OnCharacterCreationInitializedEvent.AddNonSerializedListener(this, new Action<CharacterCreationManager>(this.OnCharacterCreationInitialized));
		}

		// Token: 0x06001784 RID: 6020 RVA: 0x000A08F7 File Offset: 0x0009EAF7
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06001785 RID: 6021 RVA: 0x000A08FC File Offset: 0x0009EAFC
		private void OnCharacterCreationInitialized(CharacterCreationManager characterCreationManager)
		{
			this._focusToAdd = characterCreationManager.CharacterCreationContent.FocusToAdd;
			this._skillLevelToAdd = characterCreationManager.CharacterCreationContent.SkillLevelToAdd;
			this._attributeLevelToAdd = characterCreationManager.CharacterCreationContent.AttributeLevelToAdd;
			characterCreationManager.CharacterCreationContent.DefaultSelectedTitleType = "guard";
			characterCreationManager.RegisterCharacterCreationContentHandler(this, 1000);
		}

		// Token: 0x06001786 RID: 6022 RVA: 0x000A0958 File Offset: 0x0009EB58
		void ICharacterCreationContentHandler.InitializeContent(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.AddEquipmentToUseGetter(delegate(string occupationId, out string equipmentId)
			{
				return this._occupationToEquipmentMapping.TryGetValue(occupationId, out equipmentId);
			});
			this.InitializeCharacterCreationCultures(characterCreationManager);
			this.InitializeData(characterCreationManager);
		}

		// Token: 0x06001787 RID: 6023 RVA: 0x000A097F File Offset: 0x0009EB7F
		void ICharacterCreationContentHandler.AfterInitializeContent(CharacterCreationManager characterCreationManager)
		{
		}

		// Token: 0x06001788 RID: 6024 RVA: 0x000A0981 File Offset: 0x0009EB81
		void ICharacterCreationContentHandler.OnStageCompleted(CharacterCreationStageBase stage)
		{
		}

		// Token: 0x06001789 RID: 6025 RVA: 0x000A0983 File Offset: 0x0009EB83
		void ICharacterCreationContentHandler.OnCharacterCreationFinalize(CharacterCreationManager characterCreationManager)
		{
		}

		// Token: 0x0600178A RID: 6026 RVA: 0x000A0985 File Offset: 0x0009EB85
		public void InitializeCharacterCreationCultures(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.AddCharacterCreationCulture(Game.Current.ObjectManager.GetObject<CultureObject>("nord"), 1, 10);
		}

		// Token: 0x0600178B RID: 6027 RVA: 0x000A09AC File Offset: 0x0009EBAC
		public void InitializeData(CharacterCreationManager characterCreationManager)
		{
			this.AddVlandiaParentMenuOptions(characterCreationManager);
			this.AddSturgiaParentMenuOptions(characterCreationManager);
			this.AddAseraiParentMenuOptions(characterCreationManager);
			this.AddBattaniaParentMenuOptions(characterCreationManager);
			this.AddKhuzaitParentMenuOptions(characterCreationManager);
			this.AddEmpireParentMenuOptions(characterCreationManager);
			this.AddNordParentMenuOptions(characterCreationManager);
			this.AddEarlyChildhoodMenuOptions(characterCreationManager);
			this.AddEducationMenuOptions(characterCreationManager);
			this.AddYouthMenuOptions(characterCreationManager);
		}

		// Token: 0x0600178C RID: 6028 RVA: 0x000A0A00 File Offset: 0x0009EC00
		private void AddVlandiaParentMenuOptions(CharacterCreationManager characterCreationManager)
		{
			NarrativeMenu narrativeMenuWithId = characterCreationManager.GetNarrativeMenuWithId("narrative_parent_menu");
			NarrativeMenuOption narrativeMenuOption = new NarrativeMenuOption("vlandia_coastal_fisherman_option", new TextObject("{=MPaZbhRc}Coastal fisherman", null), new TextObject("{=VBy8WxVw}Your family has been fishing these waters for generations, struggling to make a living off the unpredictable sea. You grew up mending nets, hauling in catches, and dreaming of a life beyond the constant struggle for survival.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetVlandiaCoastalFishermanNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.VlandiaCoastalFishermanNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.VlandiaCoastalFishermanNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption);
			NarrativeMenuOption narrativeMenuOption2 = new NarrativeMenuOption("vlandia_dockers_option", new TextObject("{=rsUCF3H8}Dockers", null), new TextObject("{=OyIKF2r6}Your family toiled on the docks, their hands calloused from hauling the endless flow of goods from the sea. A vital but often thankless task that kept Vlandia's ports alive. You learned the rhythm of the tides and the languages of foreign sailors before you learned to read.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetVlandiaDockersNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.VlandiaDockersNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.GetVlandiaDockersNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption2);
		}

		// Token: 0x0600178D RID: 6029 RVA: 0x000A0AB4 File Offset: 0x0009ECB4
		private void GetVlandiaCoastalFishermanNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Boatswain,
				DefaultSkills.Scouting
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Endurance, this._attributeLevelToAdd);
		}

		// Token: 0x0600178E RID: 6030 RVA: 0x000A0B08 File Offset: 0x0009ED08
		private bool VlandiaCoastalFishermanNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "vlandia";
		}

		// Token: 0x0600178F RID: 6031 RVA: 0x000A0B24 File Offset: 0x0009ED24
		private void VlandiaCoastalFishermanNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("seafarer");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_vlandia_fisherman_mother";
			string fatherAnimation = "act_character_creation_vlandia_fisherman_father";
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "mother_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_vlandia_fisherman_mother");
					narrativeMenuCharacter.SetLeftHandItem("fishnet_char_creation");
				}
				if (narrativeMenuCharacter.StringId == "father_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_vlandia_fisherman_father");
					narrativeMenuCharacter.SetRightHandItem("fishing_rod_s");
				}
			}
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x06001790 RID: 6032 RVA: 0x000A0C60 File Offset: 0x0009EE60
		private void GetVlandiaDockersNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Shipmaster,
				DefaultSkills.Athletics
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Vigor, this._attributeLevelToAdd);
		}

		// Token: 0x06001791 RID: 6033 RVA: 0x000A0CB4 File Offset: 0x0009EEB4
		private bool VlandiaDockersNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "vlandia";
		}

		// Token: 0x06001792 RID: 6034 RVA: 0x000A0CD0 File Offset: 0x0009EED0
		private void GetVlandiaDockersNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("shipmaster_urban");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_vlandia_dockers_mother";
			string fatherAnimation = "act_character_creation_vlandia_dockers_father";
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "mother_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_vlandia_dockers_mother");
					narrativeMenuCharacter.SetRightHandItem("sack_s");
				}
				if (narrativeMenuCharacter.StringId == "father_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_vlandia_dockers_father");
					narrativeMenuCharacter.SetRightHandItem("sack");
				}
			}
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x06001793 RID: 6035 RVA: 0x000A0E0C File Offset: 0x0009F00C
		private void AddSturgiaParentMenuOptions(CharacterCreationManager characterCreationManager)
		{
			NarrativeMenu narrativeMenuWithId = characterCreationManager.GetNarrativeMenuWithId("narrative_parent_menu");
			NarrativeMenuOption narrativeMenuOption = new NarrativeMenuOption("sturgia_river_fisherman_option", new TextObject("{=iuAi8rZ4}River Fisherman", null), new TextObject("{=gpNBMzW8}Your family lived by the water, skilled in casting nets, setting lines, and mending the wear and tear of daily fishing. You understood the currents, the seasons of the fish, and the importance of a good catch for your community. Life was dictated by the river's flow and its bounty.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetSturgiaRiverFishermanNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.SturgiaRiverFishermanNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.GetSturgiaRiverFishermanNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption);
			NarrativeMenuOption narrativeMenuOption2 = new NarrativeMenuOption("sturgia_shipbuilders_option", new TextObject("{=V0GSUvaU}Shipbuilders", null), new TextObject("{=9XmQrI23}Your family builded longships for the Sturgian river lords. You grew up amidst the sounds of hammering and the smell of tar, learning the craft of shipbuilding from your father and uncles.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetSturgiaShipbuildersNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.SturgiaShipbuildersNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.GetSturgiaShipbuildersNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption2);
		}

		// Token: 0x06001794 RID: 6036 RVA: 0x000A0EC0 File Offset: 0x0009F0C0
		private void GetSturgiaRiverFishermanNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Boatswain,
				DefaultSkills.Throwing
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Control, this._attributeLevelToAdd);
		}

		// Token: 0x06001795 RID: 6037 RVA: 0x000A0F14 File Offset: 0x0009F114
		private bool SturgiaRiverFishermanNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "sturgia";
		}

		// Token: 0x06001796 RID: 6038 RVA: 0x000A0F30 File Offset: 0x0009F130
		private void GetSturgiaRiverFishermanNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("seafarer");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_sturgia_riverfisherman_mother";
			string fatherAnimation = "act_character_creation_sturgia_riverfisherman_father";
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "mother_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_sturgia_riverfisherman_mother");
				}
				if (narrativeMenuCharacter.StringId == "father_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_sturgia_riverfisherman_father");
					narrativeMenuCharacter.SetLeftHandItem("fishnet");
				}
			}
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x06001797 RID: 6039 RVA: 0x000A1060 File Offset: 0x0009F260
		private void GetSturgiaShipbuildersNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Shipmaster,
				DefaultSkills.Engineering
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Intelligence, this._attributeLevelToAdd);
		}

		// Token: 0x06001798 RID: 6040 RVA: 0x000A10B4 File Offset: 0x0009F2B4
		private bool SturgiaShipbuildersNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "sturgia";
		}

		// Token: 0x06001799 RID: 6041 RVA: 0x000A10D0 File Offset: 0x0009F2D0
		private void GetSturgiaShipbuildersNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("shipmaster_urban");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_sturgia_shipbuilder_mother";
			string fatherAnimation = "act_character_creation_sturgia_shipbuilder_father";
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "mother_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_sturgia_shipbuilder_mother");
				}
				if (narrativeMenuCharacter.StringId == "father_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_sturgia_shipbuilder_father");
					narrativeMenuCharacter.SetLeftHandItem("blacksmith_hammer");
				}
			}
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x0600179A RID: 6042 RVA: 0x000A1200 File Offset: 0x0009F400
		private void AddAseraiParentMenuOptions(CharacterCreationManager characterCreationManager)
		{
			NarrativeMenu narrativeMenuWithId = characterCreationManager.GetNarrativeMenuWithId("narrative_parent_menu");
			NarrativeMenuOption narrativeMenuOption = new NarrativeMenuOption("aserai_ferryman_option", new TextObject("{=PaXaNLrb}Ferryman", null), new TextObject("{=LtOCnEC8}Your family are from a small rural community along a river bank where they operated a small ferry to transport goods and people across the river, connecting rural communities. You learned about boats and ebbs and flows of the river navigation.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetAseraiFerrymanNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.AseraiFerrymanNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.GetAseraiFerrymanNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption);
			NarrativeMenuOption narrativeMenuOption2 = new NarrativeMenuOption("aserai_corsair_traders_option", new TextObject("{=V0IGaFFn}Corsair Traders", null), new TextObject("{=Gl5CFpEM}Raised on Aserai dhows, your father thought you about the trade winds and routes. The ship you were raised in made long and tedious voyages, smuggling silks and spices or ambushing Vlandian ships when profits dwindled.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetAseraiCorsairTradersNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.AseraiCorsairTradersNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.GetAseraiCorsairTradersNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption2);
		}

		// Token: 0x0600179B RID: 6043 RVA: 0x000A12B4 File Offset: 0x0009F4B4
		private void GetAseraiFerrymanNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Boatswain,
				DefaultSkills.Trade
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Cunning, this._attributeLevelToAdd);
		}

		// Token: 0x0600179C RID: 6044 RVA: 0x000A1308 File Offset: 0x0009F508
		private bool AseraiFerrymanNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "aserai";
		}

		// Token: 0x0600179D RID: 6045 RVA: 0x000A1324 File Offset: 0x0009F524
		private void GetAseraiFerrymanNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("seafarer");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_aserai_ferryman_mother";
			string fatherAnimation = "act_character_creation_aserai_ferryman_father";
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "mother_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_aserai_ferryman_mother");
				}
				if (narrativeMenuCharacter.StringId == "father_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_aserai_ferryman_father");
					narrativeMenuCharacter.SetRightHandItem("shovel_right_hand");
				}
			}
			foreach (NarrativeMenuCharacter narrativeMenuCharacter2 in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter2.StringId == "mother_character")
				{
					narrativeMenuCharacter2.SetAnimationId("act_character_creation_aserai_ferryman_mother");
				}
				if (narrativeMenuCharacter2.StringId == "father_character")
				{
					narrativeMenuCharacter2.SetAnimationId("act_character_creation_aserai_ferryman_father");
					narrativeMenuCharacter2.SetRightHandItem("shovel_right_hand");
				}
			}
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x0600179E RID: 6046 RVA: 0x000A14E0 File Offset: 0x0009F6E0
		private void GetAseraiCorsairTradersNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Boatswain,
				NavalSkills.Mariner
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Vigor, this._attributeLevelToAdd);
		}

		// Token: 0x0600179F RID: 6047 RVA: 0x000A1534 File Offset: 0x0009F734
		private bool AseraiCorsairTradersNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "aserai";
		}

		// Token: 0x060017A0 RID: 6048 RVA: 0x000A1550 File Offset: 0x0009F750
		private void GetAseraiCorsairTradersNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("shipmaster_urban");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_aserai_corsair_trader_mother";
			string fatherAnimation = "act_character_creation_aserai_corsair_trader_father";
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x060017A1 RID: 6049 RVA: 0x000A15F0 File Offset: 0x0009F7F0
		private void AddBattaniaParentMenuOptions(CharacterCreationManager characterCreationManager)
		{
			NarrativeMenu narrativeMenuWithId = characterCreationManager.GetNarrativeMenuWithId("narrative_parent_menu");
			NarrativeMenuOption narrativeMenuOption = new NarrativeMenuOption("battania_currach_sailors_option", new TextObject("{=4zNU0J1S}Currach Sailors", null), new TextObject("{=bnrmJHc6}Your kin braved the lakes and rivers in hide-covered currachs, fishing icy waters and facing the dangers of strong currents and occasional banditry. You grew up learning to navigate the treacherous waters and to defend yourself from those who would prey on the river traffic.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetBattaniaCurrachSailorsNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.BattaniaCurrachSailorsNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.GetBattaniaCurrachSailorsNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption);
			NarrativeMenuOption narrativeMenuOption2 = new NarrativeMenuOption("battania_guardian_of_the_lake_option", new TextObject("{=o7BFw2WW}Guardian of the Lake", null), new TextObject("{=ydyaMa6E}Your kin were part of a group of warriors tasked with maintaining small boats for defense or patrol of vital waterways, protecting it from raiders or invaders. While they weren't around much while you were growing up, you still earned some riverine navigation and combat skills.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetBattaniaGuardianOfTheLakeNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.BattaniaGuardianOfTheLakeNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.GetBattaniaGuardianOfTheLakeNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption2);
		}

		// Token: 0x060017A2 RID: 6050 RVA: 0x000A16A4 File Offset: 0x0009F8A4
		private void GetBattaniaCurrachSailorsNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Boatswain,
				DefaultSkills.Bow
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Control, this._attributeLevelToAdd);
		}

		// Token: 0x060017A3 RID: 6051 RVA: 0x000A16F8 File Offset: 0x0009F8F8
		private bool BattaniaCurrachSailorsNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "battania";
		}

		// Token: 0x060017A4 RID: 6052 RVA: 0x000A1714 File Offset: 0x0009F914
		private void GetBattaniaCurrachSailorsNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("seafarer");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_battania_currach_sailors_mother";
			string fatherAnimation = "act_character_creation_battania_currach_sailors_father";
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "mother_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_battania_currach_sailors_mother");
					narrativeMenuCharacter.SetLeftHandItem("bow");
				}
				if (narrativeMenuCharacter.StringId == "father_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_battania_currach_sailors_father");
					narrativeMenuCharacter.SetRightHandItem("battle_axe");
				}
			}
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x060017A5 RID: 6053 RVA: 0x000A1850 File Offset: 0x0009FA50
		private void GetBattaniaGuardianOfTheLakeNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Mariner,
				DefaultSkills.Polearm
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Vigor, this._attributeLevelToAdd);
		}

		// Token: 0x060017A6 RID: 6054 RVA: 0x000A18A4 File Offset: 0x0009FAA4
		private bool BattaniaGuardianOfTheLakeNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "battania";
		}

		// Token: 0x060017A7 RID: 6055 RVA: 0x000A18C0 File Offset: 0x0009FAC0
		private void GetBattaniaGuardianOfTheLakeNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("shipmaster_urban");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_battania_guardian_of_the_lake_mother";
			string fatherAnimation = "act_character_creation_battania_guardian_of_the_lake_father";
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "mother_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_battania_guardian_of_the_lake_mother");
					narrativeMenuCharacter.SetRightHandItem("javelin_a");
				}
				if (narrativeMenuCharacter.StringId == "father_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_battania_guardian_of_the_lake_father");
					narrativeMenuCharacter.SetLeftHandItem("heater_shield");
					narrativeMenuCharacter.SetRightHandItem("blacksmith_sword");
				}
			}
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x060017A8 RID: 6056 RVA: 0x000A1A08 File Offset: 0x0009FC08
		private void AddKhuzaitParentMenuOptions(CharacterCreationManager characterCreationManager)
		{
			NarrativeMenu narrativeMenuWithId = characterCreationManager.GetNarrativeMenuWithId("narrative_parent_menu");
			NarrativeMenuOption narrativeMenuOption = new NarrativeMenuOption("khuzait_river_foragers_option", new TextObject("{=fEIzJtSF}River Foragers", null), new TextObject("{=2rNqqZnm}Along the winding veins of a major river that cuts through the steppe, your family carved a life from the water's edge. Using small, makeshift rafts and boats, they developed a keen eye for the river's bounty, gathering specific plants from its banks and fishing in its shallows. From your humble parents, you inherited a deep well of knowledge.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetKhuzaitRiverForagersNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.KhuzaitRiverForagersNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.GetKhuzaitRiverForagersNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption);
			NarrativeMenuOption narrativeMenuOption2 = new NarrativeMenuOption("khuzait_river_traders_option", new TextObject("{=DQQogYtq}River Traders", null), new TextObject("{=enS8isiB}Your family transports goods and people along the river, facing the dangers of strong currents and occasional banditry. You grew up learning to navigate the treacherous waters and to defend yourself from those who would prey on the river traffic.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetKhuzaitRiverTradersNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.KhuzaitRiverTradersNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.GetKhuzaitRiverTradersNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption2);
		}

		// Token: 0x060017A9 RID: 6057 RVA: 0x000A1ABC File Offset: 0x0009FCBC
		private void GetKhuzaitRiverForagersNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Boatswain,
				NavalSkills.Shipmaster
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Endurance, this._attributeLevelToAdd);
		}

		// Token: 0x060017AA RID: 6058 RVA: 0x000A1B10 File Offset: 0x0009FD10
		private bool KhuzaitRiverForagersNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "khuzait";
		}

		// Token: 0x060017AB RID: 6059 RVA: 0x000A1B2C File Offset: 0x0009FD2C
		private void GetKhuzaitRiverForagersNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("seafarer");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_khuzait_river_foragers_mother";
			string fatherAnimation = "act_character_creation_khuzait_river_foragers_father";
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "mother_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_khuzait_river_foragers_mother");
				}
				if (narrativeMenuCharacter.StringId == "father_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_khuzait_river_foragers_father");
					narrativeMenuCharacter.SetLeftHandItem("fish_stick");
				}
			}
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x060017AC RID: 6060 RVA: 0x000A1C5C File Offset: 0x0009FE5C
		private void GetKhuzaitRiverTradersNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Bow,
				NavalSkills.Mariner
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Cunning, this._attributeLevelToAdd);
		}

		// Token: 0x060017AD RID: 6061 RVA: 0x000A1CB0 File Offset: 0x0009FEB0
		private bool KhuzaitRiverTradersNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "khuzait";
		}

		// Token: 0x060017AE RID: 6062 RVA: 0x000A1CCC File Offset: 0x0009FECC
		private void GetKhuzaitRiverTradersNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("shipmaster_urban");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_khuzait_river_traders_mother";
			string fatherAnimation = "act_character_creation_khuzait_river_traders_father";
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "mother_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_khuzait_river_foragers_mother");
				}
				if (narrativeMenuCharacter.StringId == "father_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_khuzait_river_foragers_father");
					narrativeMenuCharacter.SetLeftHandItem("stick");
				}
			}
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x060017AF RID: 6063 RVA: 0x000A1DFC File Offset: 0x0009FFFC
		private void AddEmpireParentMenuOptions(CharacterCreationManager characterCreationManager)
		{
			NarrativeMenu narrativeMenuWithId = characterCreationManager.GetNarrativeMenuWithId("narrative_parent_menu");
			NarrativeMenuOption narrativeMenuOption = new NarrativeMenuOption("empire_small_boat_fisherman_option", new TextObject("{=e1aebAAL}Small Boat Fisherman", null), new TextObject("{=nBr0jL3X}Your family inhabited a small, relatively isolated coastal village within the Empire. They foraged along the shoreline for fish using small boats. You grew up with the smell of salt and the rhythm of the tides, learning to navigate close to shore and brave the smaller waves in your sturdy little vessel.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetEmpireSmallBoatFishermanNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.EmpireSmallBoatFishermanNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.GetEmpireSmallBoatFishermanNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption);
			NarrativeMenuOption narrativeMenuOption2 = new NarrativeMenuOption("empire_imperial_fleet_option", new TextObject("{=LdCQfaUi}Imperial Fleet", null), new TextObject("{=N6o7Gnpz}Your father served in one the Imperial Navy's liburna as a quartermaster. He bought supplies for the crew and basically kept the ship running. He wanted the same path for you so you were schooled in trading and ship maintenance.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetEmpireImperialFleetNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.EmpireImperialFleetNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.GetEmpireImperialFleetNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption2);
		}

		// Token: 0x060017B0 RID: 6064 RVA: 0x000A1EB0 File Offset: 0x000A00B0
		private void GetEmpireSmallBoatFishermanNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Boatswain,
				DefaultSkills.Throwing
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Control, this._attributeLevelToAdd);
		}

		// Token: 0x060017B1 RID: 6065 RVA: 0x000A1F04 File Offset: 0x000A0104
		private bool EmpireSmallBoatFishermanNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "empire";
		}

		// Token: 0x060017B2 RID: 6066 RVA: 0x000A1F20 File Offset: 0x000A0120
		private void GetEmpireSmallBoatFishermanNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("seafarer");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_empire_smallboatfisherman_mother";
			string fatherAnimation = "act_character_creation_empire_smallboatfisherman_father";
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "mother_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_empire_smallboatfisherman_mother");
				}
				if (narrativeMenuCharacter.StringId == "father_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_empire_smallboatfisherman_father");
					narrativeMenuCharacter.SetLeftHandItem("hanging_fishes");
					narrativeMenuCharacter.SetRightHandItem("hanging_fishes");
				}
			}
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x060017B3 RID: 6067 RVA: 0x000A205C File Offset: 0x000A025C
		private void GetEmpireImperialFleetNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Trade,
				NavalSkills.Shipmaster
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Social, this._attributeLevelToAdd);
		}

		// Token: 0x060017B4 RID: 6068 RVA: 0x000A20B0 File Offset: 0x000A02B0
		private bool EmpireImperialFleetNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "empire";
		}

		// Token: 0x060017B5 RID: 6069 RVA: 0x000A20CC File Offset: 0x000A02CC
		private void GetEmpireImperialFleetNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("shipmaster_urban");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_empire_imperial_fleet_mother";
			string fatherAnimation = "act_character_creation_empire_imperial_fleet_father";
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "mother_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_empire_imperial_fleet_mother");
				}
				if (narrativeMenuCharacter.StringId == "father_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_empire_imperial_fleet_father");
					narrativeMenuCharacter.SetRightHandItem("book_right_hand");
				}
			}
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x060017B6 RID: 6070 RVA: 0x000A21FC File Offset: 0x000A03FC
		private void AddNordParentMenuOptions(CharacterCreationManager characterCreationManager)
		{
			NarrativeMenu narrativeMenuWithId = characterCreationManager.GetNarrativeMenuWithId("narrative_parent_menu");
			NarrativeMenuOption narrativeMenuOption = new NarrativeMenuOption("nord_hersir_option", new TextObject("{=DRC5bTE5}Hersir", null), new TextObject("{=w3AI4lwM}Your family's loyalty ran deep, not in sprawling lands or grand titles, but in service. For generations, they'd served as hersirs, the trusted retainers, for a minor Jarl who kept watch over a windswept corner of the Nord territory.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetNordHersirNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.NordHersirNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.NordHersirNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption);
			NarrativeMenuOption narrativeMenuOption2 = new NarrativeMenuOption("nord_market_trader_option", new TextObject("{=uqpHfuZV}Peddler", null), new TextObject("{=DvgmjoCE}You grew up amidst the bustling chaos of a Norse market town, a hub of trade where goods from across the known world exchanged hands. Your family were established traders, perhaps dealing in furs, amber, crafted goods, or even imported luxuries. You learned the art of negotiation, the value of different commodities, and the diverse languages and customs of the merchants who passed through. The market was your school, and shrewd dealing your lesson.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetNordMarketTraderNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.NordMarketTraderNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.NordMarketTraderNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption2);
			NarrativeMenuOption narrativeMenuOption3 = new NarrativeMenuOption("nord_skald_option", new TextObject("{=1lX8eks5}Travelling skalds", null), new TextObject("{=KtucaHqd}Your family's voices carried the tales of the North. Not grand courtly Skalds, but traveling storytellers with weathered cloaks and worn lutes. They wandered from village to village, weaving tales of heroes and hearth into songs and sagas. You grew up surrounded by the rhythmic strum of their instruments and the flickering firelight reflecting off their eyes as they spun fantastical yarns. These weren't just stories - they were the beating heart of Nord culture, passed down from generation to generation by your family's calloused hands and booming voices.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetNordSkaldNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.NordSkaldNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.NordSkaldNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption3);
			NarrativeMenuOption narrativeMenuOption4 = new NarrativeMenuOption("nord_blacksmith_option", new TextObject("{=v48N6h1t}Urban artisans", null), new TextObject("{=AAHhp1ly}The clang of hammer on hot iron was the defining sound of your upbringing. Your family were more than mere smiths; they were artisans who coaxed wonders from limited resources, shaping valuable iron into formidable weapons and treasured tools. From the forge, you learned to work with what little you had, understanding the unique properties of each piece and the almost magical skill required to transform it.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetNordBlacksmithNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.NordBlacksmithNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.NordBlacksmithNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption4);
			NarrativeMenuOption narrativeMenuOption5 = new NarrativeMenuOption("nord_hunter_option", new TextObject("{=izTHRXo5}Hunters", null), new TextObject("{=rdRamFhv}You were born into a family of foresters living off the land. You learned to track prey, hunt for sustenance and gathering herbs and mushrooms from a young age. The forest provided, but it also demanded respect. You learned the medicinal properties of plants and mushrooms for the inevitable scrapes and ailments that came with life in the wild. The harsh environment became your teacher, and survival your greatest lesson.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetNordHunterNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.NordHunterNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.NordHunterNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption5);
			NarrativeMenuOption narrativeMenuOption6 = new NarrativeMenuOption("nord_vagabonds_option", new TextObject("{=TPoK3GSj}Vagabonds", null), new TextObject("{=nrtrMbLx}You were part of a tight-knit family scraping by on the fringes of a bustling Nord port. Hard work wasn't always an option, and your kin did what they had to - unloading ships one day, \"borrowing\" a stray coin the next. Life was rough, lessons learned on cobblestone streets, but the fierce loyalty that bound your family together was stronger than any harbor wall.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetNordVagabondNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.NordVagabondNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.NordVagabondNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption6);
			NarrativeMenuOption narrativeMenuOption7 = new NarrativeMenuOption("nord_sailors_option", new TextObject("{=6aKaV4ua}Sailors", null), new TextObject("{=BbOM3F8H}Your family was a tight-knit crew on a sturdy fishing vessel. They weren't charting uncharted seas, but venturing just beyond the familiar fjords, bartering with coastal settlements for smoked fish and bragging rights about the biggest catch. Tales of faraway lands might have been spun under flickering lanterns, but the reality was weathered sails, calloused hands, and a knack for reading the temperamental sea.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetNordSailorsNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.NordSailorsNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.GetNordSailorsNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption7);
			NarrativeMenuOption narrativeMenuOption8 = new NarrativeMenuOption("nord_shipwrights_option", new TextObject("{=WYS68dRq}Shipwrights", null), new TextObject("{=qUwVnncn}Your kin weren't grand shipwrights building mighty drakkars, but a family of skilled boatbuilders crafting sturdy vessels. Their longships weren't feared in battle, but prized for braving the treacherous coasts. Each plank and sail held the legacy of generations, passed down through calloused hands and the rhythmic tap of the hammer.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetNordShipwrightsNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.NordShipwrightsNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.GetNordShipwrightsNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption8);
		}

		// Token: 0x060017B7 RID: 6071 RVA: 0x000A2484 File Offset: 0x000A0684
		private void GetNordHersirNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Steward,
				DefaultSkills.OneHanded
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Vigor, this._attributeLevelToAdd);
		}

		// Token: 0x060017B8 RID: 6072 RVA: 0x000A24D8 File Offset: 0x000A06D8
		private bool NordHersirNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x060017B9 RID: 6073 RVA: 0x000A24F4 File Offset: 0x000A06F4
		private void NordHersirNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("retainer");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_female_default_side_to_side_1";
			string fatherAnimation = "act_character_creation_male_default_side_to_side_1";
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x060017BA RID: 6074 RVA: 0x000A2594 File Offset: 0x000A0794
		private void GetNordMarketTraderNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Trade,
				DefaultSkills.Charm
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Social, this._attributeLevelToAdd);
		}

		// Token: 0x060017BB RID: 6075 RVA: 0x000A25E8 File Offset: 0x000A07E8
		private bool NordMarketTraderNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x060017BC RID: 6076 RVA: 0x000A2604 File Offset: 0x000A0804
		private void NordMarketTraderNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("merchant_urban");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_female_default_side_to_side_2";
			string fatherAnimation = "act_character_creation_male_default_side_to_side_2";
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x060017BD RID: 6077 RVA: 0x000A26A4 File Offset: 0x000A08A4
		private void GetNordSkaldNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Scouting,
				DefaultSkills.Charm
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Intelligence, this._attributeLevelToAdd);
		}

		// Token: 0x060017BE RID: 6078 RVA: 0x000A26F8 File Offset: 0x000A08F8
		private bool NordSkaldNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x060017BF RID: 6079 RVA: 0x000A2714 File Offset: 0x000A0914
		private void NordSkaldNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("bard");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_female_default_father_sitting";
			string fatherAnimation = "act_character_creation_male_default_father_sitting";
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x060017C0 RID: 6080 RVA: 0x000A27B4 File Offset: 0x000A09B4
		private void GetNordBlacksmithNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Crafting,
				DefaultSkills.Engineering
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Intelligence, this._attributeLevelToAdd);
		}

		// Token: 0x060017C1 RID: 6081 RVA: 0x000A2808 File Offset: 0x000A0A08
		private bool NordBlacksmithNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x060017C2 RID: 6082 RVA: 0x000A2824 File Offset: 0x000A0A24
		private void NordBlacksmithNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("artisan_urban");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_female_default_mother_front";
			string fatherAnimation = "act_character_creation_male_default_mother_front";
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x060017C3 RID: 6083 RVA: 0x000A28C4 File Offset: 0x000A0AC4
		private void GetNordHunterNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Bow,
				DefaultSkills.Medicine
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Control, this._attributeLevelToAdd);
		}

		// Token: 0x060017C4 RID: 6084 RVA: 0x000A2918 File Offset: 0x000A0B18
		private bool NordHunterNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x060017C5 RID: 6085 RVA: 0x000A2934 File Offset: 0x000A0B34
		private void NordHunterNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("hunter");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_female_default_side_to_side_3";
			string fatherAnimation = "act_character_creation_male_default_side_to_side_3";
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x060017C6 RID: 6086 RVA: 0x000A29D4 File Offset: 0x000A0BD4
		private void GetNordVagabondNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Throwing,
				DefaultSkills.Roguery
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Cunning, this._attributeLevelToAdd);
		}

		// Token: 0x060017C7 RID: 6087 RVA: 0x000A2A28 File Offset: 0x000A0C28
		private bool NordVagabondNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x060017C8 RID: 6088 RVA: 0x000A2A44 File Offset: 0x000A0C44
		private void NordVagabondNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("vagabond_urban");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_female_default_hugging";
			string fatherAnimation = "act_character_creation_male_default_hugging";
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x060017C9 RID: 6089 RVA: 0x000A2AE4 File Offset: 0x000A0CE4
		private void GetNordSailorsNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Trade,
				NavalSkills.Boatswain
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Social, this._attributeLevelToAdd);
		}

		// Token: 0x060017CA RID: 6090 RVA: 0x000A2B38 File Offset: 0x000A0D38
		private bool NordSailorsNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x060017CB RID: 6091 RVA: 0x000A2B54 File Offset: 0x000A0D54
		private void GetNordSailorsNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("seafarer");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_nord_sailors_mother";
			string fatherAnimation = "act_character_creation_nord_sailors_father";
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "mother_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_nord_sailors_mother");
					narrativeMenuCharacter.SetRightHandItem("fish_basket");
				}
				if (narrativeMenuCharacter.StringId == "father_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_nord_sailors_father");
					narrativeMenuCharacter.SetLeftHandItem("fish_left_hand");
				}
			}
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x060017CC RID: 6092 RVA: 0x000A2C90 File Offset: 0x000A0E90
		private void GetNordShipwrightsNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Engineering,
				NavalSkills.Shipmaster
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Endurance, this._attributeLevelToAdd);
		}

		// Token: 0x060017CD RID: 6093 RVA: 0x000A2CE4 File Offset: 0x000A0EE4
		private bool NordShipwrightsNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x060017CE RID: 6094 RVA: 0x000A2D00 File Offset: 0x000A0F00
		private void GetNordShipwrightsNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("shipmaster_urban");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_nord_shipwrights_mother";
			string fatherAnimation = "act_character_creation_nord_shipwrights_father";
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "mother_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_nord_shipwrights_mother");
				}
				if (narrativeMenuCharacter.StringId == "father_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_nord_shipwrights_father");
					narrativeMenuCharacter.SetRightHandItem("blacksmith_hammer");
				}
			}
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x060017CF RID: 6095 RVA: 0x000A2E30 File Offset: 0x000A1030
		private void UpdateParentEquipment(CharacterCreationManager characterCreationManager, MBEquipmentRoster motherEquipment, MBEquipmentRoster fatherEquipment, string motherAnimation, string fatherAnimation)
		{
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId.Equals("mother_character"))
				{
					narrativeMenuCharacter.SetEquipment(motherEquipment);
					narrativeMenuCharacter.SetAnimationId(motherAnimation);
				}
				if (narrativeMenuCharacter.StringId.Equals("father_character"))
				{
					narrativeMenuCharacter.SetEquipment(fatherEquipment);
					narrativeMenuCharacter.SetAnimationId(fatherAnimation);
				}
			}
		}

		// Token: 0x060017D0 RID: 6096 RVA: 0x000A2EC4 File Offset: 0x000A10C4
		private void AddEarlyChildhoodMenuOptions(CharacterCreationManager characterCreationManager)
		{
			NarrativeMenu narrativeMenuWithId = characterCreationManager.GetNarrativeMenuWithId("narrative_childhood_menu");
			NarrativeMenuOption narrativeMenuOption = new NarrativeMenuOption("childhood_predict_weather_option", new TextObject("{=cYIB0838}your uncanny ability to predict the weather.", null), new TextObject("{=w77I1ijB}You were fascinated with clouds and patterns and always observed weather, often warning your family of impending storms with uncanny accuracy.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetChildhoodPredictWeatherOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.ChildhoodPredictWeatherOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.ChildhoodPredictWeatherOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption);
		}

		// Token: 0x060017D1 RID: 6097 RVA: 0x000A2F28 File Offset: 0x000A1128
		private void GetChildhoodPredictWeatherOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Boatswain,
				DefaultSkills.Scouting
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Intelligence, this._attributeLevelToAdd);
		}

		// Token: 0x060017D2 RID: 6098 RVA: 0x000A2F7C File Offset: 0x000A117C
		private bool ChildhoodPredictWeatherOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return true;
		}

		// Token: 0x060017D3 RID: 6099 RVA: 0x000A2F80 File Offset: 0x000A1180
		private void ChildhoodPredictWeatherOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_childhood_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_childhood_memory");
				}
			}
		}

		// Token: 0x060017D4 RID: 6100 RVA: 0x000A2FF0 File Offset: 0x000A11F0
		private void AddEducationMenuOptions(CharacterCreationManager characterCreationManager)
		{
			NarrativeMenu narrativeMenuWithId = characterCreationManager.GetNarrativeMenuWithId("narrative_education_menu");
			NarrativeMenuOption narrativeMenuOption = new NarrativeMenuOption("education_fishing_boat", new TextObject("{=MHXeREoc}worked as a deckhand on a fishing boat.", null), new TextObject("{=3H4sk6zN}You spent your adolescence helping your uncle with his fishing business, learning the ropes (literally!) of seamanship, from mending nets to hauling in the catch.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetEducationFishingBoatOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.EducationFishingBoatOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.EducationFishingBoatOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption);
			NarrativeMenuOption narrativeMenuOption2 = new NarrativeMenuOption("education_docks", new TextObject("{=eTXb0QYP}worked at the docks.", null), new TextObject("{=EDwrct2r}You spent your adolescence helping out at the bustling docks, assisting with the loading and unloading of ships, and learning the ins and outs of maritime trade. You witnessed the arrival and departure of exotic goods and people from far-off lands, fueling your dreams of adventure on the high seas.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetEducationDocksOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.EducationDocksOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.EducationDocksOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption2);
		}

		// Token: 0x060017D5 RID: 6101 RVA: 0x000A30A4 File Offset: 0x000A12A4
		private void GetEducationFishingBoatOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Boatswain,
				DefaultSkills.Athletics
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Endurance, this._attributeLevelToAdd);
		}

		// Token: 0x060017D6 RID: 6102 RVA: 0x000A30F8 File Offset: 0x000A12F8
		private bool EducationFishingBoatOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return !NavalCharacterCreationCampaignBehavior.NavalCharacterOccupationTypes.IsUrbanOccupation(characterCreationManager.CharacterCreationContent.SelectedParentOccupation);
		}

		// Token: 0x060017D7 RID: 6103 RVA: 0x000A3110 File Offset: 0x000A1310
		private void EducationFishingBoatOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_education_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_childhood_athlete");
					break;
				}
			}
		}

		// Token: 0x060017D8 RID: 6104 RVA: 0x000A3180 File Offset: 0x000A1380
		private void GetEducationDocksOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Shipmaster,
				DefaultSkills.Trade
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Social, this._attributeLevelToAdd);
		}

		// Token: 0x060017D9 RID: 6105 RVA: 0x000A31D4 File Offset: 0x000A13D4
		private bool EducationDocksOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return NavalCharacterCreationCampaignBehavior.NavalCharacterOccupationTypes.IsUrbanOccupation(characterCreationManager.CharacterCreationContent.SelectedParentOccupation);
		}

		// Token: 0x060017DA RID: 6106 RVA: 0x000A31E8 File Offset: 0x000A13E8
		private void EducationDocksOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_education_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_childhood_tough");
					break;
				}
			}
		}

		// Token: 0x060017DB RID: 6107 RVA: 0x000A3258 File Offset: 0x000A1458
		private void AddYouthMenuOptions(CharacterCreationManager characterCreationManager)
		{
			NarrativeMenu narrativeMenuWithId = characterCreationManager.GetNarrativeMenuWithId("narrative_youth_menu");
			NarrativeMenuOption narrativeMenuOption = new NarrativeMenuOption("youth_nord_guard_option", new TextObject("{=I23UbK4E}served as a shieldbearer to a huscarl.", null), new TextObject("{=Rffyscuk}War was a constant presence in your village. You served as a shieldbearer to a renowned Huscarl, a veteran Nord warrior. Witnessing countless battles and learning the art of defense from a master, you yearn to prove yourself worthy of wielding a weapon in the front lines.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetYouthNordGuardOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.YouthNordGuardOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.YouthNordGuardOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption);
			NarrativeMenuOption narrativeMenuOption2 = new NarrativeMenuOption("youth_nord_skirmisher_option", new TextObject("{=8c7mwLQQ}joined the raiders as a lookout.", null), new TextObject("{=6X2hZY6z}Growing up on the harsh Nordic coast, you were trained from a young age to spot enemy sails and signal incoming raids. Agile and quick-witted, you honed your skills with a throwing axe and learned to fight in skirmishes. You dream of joining a raiding party and tasting the glory of conquest.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetYouthNordSkirmisherOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.YouthNordSkirmisherOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.YouthNordSkirmisherOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption2);
			NarrativeMenuOption narrativeMenuOption3 = new NarrativeMenuOption("youth_nord_vagabond_option", new TextObject("{=T7B4KmHz}drafted to war as a thrall.", null), new TextObject("{=lilGmaCg}Thrown into servitude to a Jarl, war ripped through your village. Drafted alongside other thralls, you were thrown into battle with minimal training and a simple spear. Though fear grips you, a deep loyalty to your Jarl and a desperate will to survive drive you forward.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetYouthNordVagabondOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.YouthNordVagabondOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.YouthNordVagabondOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption3);
			NarrativeMenuOption narrativeMenuOption4 = new NarrativeMenuOption("youth_nord_artisan_option", new TextObject("{=qJweXkmJ}stood sentry at the Walls of the Hold.", null), new TextObject("{=XpiyI865}With enemy forces constantly threatening your village, you spent your youth helping fortify the local hold. You became skilled in basic construction, learned to use a pickaxe and shovel, and assisted in defending the walls during sieges. Now, you yearn to be part of the offensive and take the fight to the enemy.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetYouthNordArtisanOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.YouthNordArtisanOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.YouthNordArtisanOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption4);
			NarrativeMenuOption narrativeMenuOption5 = new NarrativeMenuOption("youth_nord_infantry_option", new TextObject("{=ZfaBIuFL}scavenged the battlefields for scraps.", null), new TextObject("{=unIV7bqB}Born into a Calradia perpetually at war, you didn't know playgrounds, you knew battlefields. Survival as a youngster meant picking through the battlefields. You learned to be self-sufficient, sometimes tending to wounds amidst the carnage. The law of the battlefield was simple: take what you can, and don't get caught.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetYouthNordInfantryOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.YouthNordInfantryOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.YouthNordInfantryOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption5);
			NarrativeMenuOption narrativeMenuOption6 = new NarrativeMenuOption("youth_nord_mercenary_option", new TextObject("{=On8SIR0J}became a warchild of the North.", null), new TextObject("{=La4V8zQn}War ravaged your village, leaving you orphaned and hardened by hardship. You scavenged for scraps, learning to fight for survival in the harsh wilderness. Now, driven by a thirst for vengeance and a desire to carve your own path, you seek to join a warband and prove your worth.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetYouthNordMercenaryOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.YouthNordMercenaryOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.YouthNordMercenaryOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption6);
			NarrativeMenuOption narrativeMenuOption7 = new NarrativeMenuOption("youth_crewed_a_galley_option", new TextObject("{=Hhkt6gtQ}crewed a galley in the coastal raids.", null), new TextObject("{=KWI2QOAO}You spent your youth participating in coastal raids, learning the skills of a rower, a lookout, and a boarding party. You witnessed the thrill of naval combat firsthand, experiencing the fear and the glory of maritime warfare.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetYouthCrewedAGalleyNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.YouthCrewedAGalleyNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.YouthCrewedAGalleyNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption7);
			NarrativeMenuOption narrativeMenuOption8 = new NarrativeMenuOption("youth_rowed_river_trader_option", new TextObject("{=BRcMIDYK}rowed on a river trader.", null), new TextObject("{=urpdbYXl}You spent your youth helping your family transport goods along the river, learning to navigate the treacherous currents and to defend yourselves from raiders. You witnessed the bustling trade centers and encountered a diverse array of cultures.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetYouthRowedRiverTraderNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.YouthRowedRiverTraderNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.YouthRowedRiverTraderNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption8);
			NarrativeMenuOption narrativeMenuOption9 = new NarrativeMenuOption("youth_deckhand_corsair_option", new TextObject("{=h0h4abww}served as a deckhand on a corsair.", null), new TextObject("{=LVxRFT5b}Growing up in a coastal town, you were drawn to the allure of the sea and the thrill of adventure. You joined a corsair crew as a deckhand, learning the ropes seamanship and witnessing the brutality of pirate raids firsthand.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetYouthDeckhandCorsairNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.YouthDeckhandCorsairNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.YouthDeckhandCorsairNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption9);
			NarrativeMenuOption narrativeMenuOption10 = new NarrativeMenuOption("youth_raided_river_traffic_option", new TextObject("{=C04DgO2S}raided river traffic.", null), new TextObject("{=lHd0H3jg}You grew up along the great rivers, learning to navigate the treacherous currents and to fight from swift riverboats. You learned to raid rival clans and extort tribute from wealthy merchants, honing your skills as a river pirate.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetYouthRaidedRiverTrafficNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.YouthRaidedRiverTrafficNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.YouthRaidedRiverTrafficNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption10);
			NarrativeMenuOption narrativeMenuOption11 = new NarrativeMenuOption("youth_coastal_defender_option", new TextObject("{=OMnJGBCR}served as a coastal defender.", null), new TextObject("{=gvp4AsMQ}You grew up amidst tales of legendary sea battles and legendary heroes, destined to carry on the proud traditions of your seafaring ancestors and defend your coastal towns just like them. You learned the skills of a mariner, a rower, and a warrior.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetYouthCoastalDefenderNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.YouthCoastalDefenderNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.YouthCoastalDefenderNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption11);
			NarrativeMenuOption narrativeMenuOption12 = new NarrativeMenuOption("youth_serve_raider_ship_option", new TextObject("{=8GnOKv5r}went serving on a raider ship.", null), new TextObject("{=Xclr9fU3}You grew up in a coastal village, surrounded by tales of legendary Viking warriors and their daring voyages. As a youth, you learned the skills of a sailor, a warrior, and a raider, preparing for the day when you would join your kin on a voyage of exploration and conquest.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetYouthServeRaiderShipNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.YouthServeRaiderShipNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.YouthServeRaiderShipNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption12);
		}

		// Token: 0x060017DC RID: 6108 RVA: 0x000A361C File Offset: 0x000A181C
		private void GetYouthNordGuardOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Charm,
				DefaultSkills.Scouting
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Social, this._attributeLevelToAdd);
		}

		// Token: 0x060017DD RID: 6109 RVA: 0x000A3670 File Offset: 0x000A1870
		private bool YouthNordGuardOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x060017DE RID: 6110 RVA: 0x000A368C File Offset: 0x000A188C
		private void YouthNordGuardOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SelectedTitleType = "guard";
			string playerEquipmentId = this.GetPlayerEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedTitleType, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId, Hero.MainHero.IsFemale);
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_youth_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_nord_served_as_a_shieldbearer");
					narrativeMenuCharacter.SetEquipment(Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(playerEquipmentId));
				}
			}
		}

		// Token: 0x060017DF RID: 6111 RVA: 0x000A3750 File Offset: 0x000A1950
		private void GetYouthNordSkirmisherOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Throwing,
				DefaultSkills.Tactics
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Cunning, this._attributeLevelToAdd);
		}

		// Token: 0x060017E0 RID: 6112 RVA: 0x000A37A4 File Offset: 0x000A19A4
		private bool YouthNordSkirmisherOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x060017E1 RID: 6113 RVA: 0x000A37C0 File Offset: 0x000A19C0
		private void YouthNordSkirmisherOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SelectedTitleType = "skirmisher";
			string playerEquipmentId = this.GetPlayerEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedTitleType, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId, Hero.MainHero.IsFemale);
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_youth_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_childhood_fox");
					narrativeMenuCharacter.SetEquipment(Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(playerEquipmentId));
				}
			}
		}

		// Token: 0x060017E2 RID: 6114 RVA: 0x000A3884 File Offset: 0x000A1A84
		private void GetYouthNordVagabondOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.OneHanded,
				DefaultSkills.Polearm
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Endurance, this._attributeLevelToAdd);
		}

		// Token: 0x060017E3 RID: 6115 RVA: 0x000A38D8 File Offset: 0x000A1AD8
		private bool YouthNordVagabondOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x060017E4 RID: 6116 RVA: 0x000A38F4 File Offset: 0x000A1AF4
		private void YouthNordVagabondOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SelectedTitleType = "vagabond";
			string playerEquipmentId = this.GetPlayerEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedTitleType, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId, Hero.MainHero.IsFemale);
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_youth_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_drafted_to_war_pose");
					narrativeMenuCharacter.SetEquipment(Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(playerEquipmentId));
				}
			}
		}

		// Token: 0x060017E5 RID: 6117 RVA: 0x000A39B8 File Offset: 0x000A1BB8
		private void GetYouthNordArtisanOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Engineering,
				DefaultSkills.Bow
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Intelligence, this._attributeLevelToAdd);
		}

		// Token: 0x060017E6 RID: 6118 RVA: 0x000A3A0C File Offset: 0x000A1C0C
		private bool YouthNordArtisanOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x060017E7 RID: 6119 RVA: 0x000A3A28 File Offset: 0x000A1C28
		private void YouthNordArtisanOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SelectedTitleType = "artisan";
			string playerEquipmentId = this.GetPlayerEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedTitleType, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId, Hero.MainHero.IsFemale);
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_youth_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_childhood_decisive");
					narrativeMenuCharacter.SetEquipment(Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(playerEquipmentId));
				}
			}
		}

		// Token: 0x060017E8 RID: 6120 RVA: 0x000A3AEC File Offset: 0x000A1CEC
		private void GetYouthNordInfantryOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Roguery,
				DefaultSkills.Medicine
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Cunning, this._attributeLevelToAdd);
		}

		// Token: 0x060017E9 RID: 6121 RVA: 0x000A3B40 File Offset: 0x000A1D40
		private bool YouthNordInfantryOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x060017EA RID: 6122 RVA: 0x000A3B5C File Offset: 0x000A1D5C
		private void YouthNordInfantryOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SelectedTitleType = "infantry";
			string playerEquipmentId = this.GetPlayerEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedTitleType, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId, Hero.MainHero.IsFemale);
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_youth_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_nord_served_as_a_shieldbearer");
					narrativeMenuCharacter.SetEquipment(Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(playerEquipmentId));
				}
			}
		}

		// Token: 0x060017EB RID: 6123 RVA: 0x000A3C20 File Offset: 0x000A1E20
		private void GetYouthNordMercenaryOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Throwing,
				DefaultSkills.OneHanded
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Control, this._attributeLevelToAdd);
		}

		// Token: 0x060017EC RID: 6124 RVA: 0x000A3C74 File Offset: 0x000A1E74
		private bool YouthNordMercenaryOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x060017ED RID: 6125 RVA: 0x000A3C90 File Offset: 0x000A1E90
		private void YouthNordMercenaryOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SelectedTitleType = "mercenary";
			string playerEquipmentId = this.GetPlayerEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedTitleType, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId, Hero.MainHero.IsFemale);
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_youth_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_childhood_decisive");
					narrativeMenuCharacter.SetEquipment(Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(playerEquipmentId));
				}
			}
		}

		// Token: 0x060017EE RID: 6126 RVA: 0x000A3D54 File Offset: 0x000A1F54
		private void GetYouthCrewedAGalleyNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Mariner,
				DefaultSkills.OneHanded
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Vigor, this._attributeLevelToAdd);
		}

		// Token: 0x060017EF RID: 6127 RVA: 0x000A3DA8 File Offset: 0x000A1FA8
		private bool YouthCrewedAGalleyNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "vlandia" || characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "empire";
		}

		// Token: 0x060017F0 RID: 6128 RVA: 0x000A3DE4 File Offset: 0x000A1FE4
		private void YouthCrewedAGalleyNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SelectedTitleType = "seafarer";
			string playerEquipmentId = this.GetPlayerEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedTitleType, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId, Hero.MainHero.IsFemale);
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_youth_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_childhood_athlete");
					narrativeMenuCharacter.SetEquipment(Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(playerEquipmentId));
				}
			}
		}

		// Token: 0x060017F1 RID: 6129 RVA: 0x000A3EA8 File Offset: 0x000A20A8
		private void GetYouthRowedRiverTraderNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Boatswain,
				DefaultSkills.TwoHanded
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Endurance, this._attributeLevelToAdd);
		}

		// Token: 0x060017F2 RID: 6130 RVA: 0x000A3EFC File Offset: 0x000A20FC
		private bool YouthRowedRiverTraderNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "sturgia";
		}

		// Token: 0x060017F3 RID: 6131 RVA: 0x000A3F18 File Offset: 0x000A2118
		private void YouthRowedRiverTraderNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SelectedTitleType = "seafarer";
			string playerEquipmentId = this.GetPlayerEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedTitleType, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId, Hero.MainHero.IsFemale);
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_youth_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_childhood_athlete");
					narrativeMenuCharacter.SetEquipment(Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(playerEquipmentId));
				}
			}
		}

		// Token: 0x060017F4 RID: 6132 RVA: 0x000A3FDC File Offset: 0x000A21DC
		private void GetYouthDeckhandCorsairNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Mariner,
				DefaultSkills.OneHanded
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Cunning, this._attributeLevelToAdd);
		}

		// Token: 0x060017F5 RID: 6133 RVA: 0x000A4030 File Offset: 0x000A2230
		private bool YouthDeckhandCorsairNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "aserai";
		}

		// Token: 0x060017F6 RID: 6134 RVA: 0x000A404C File Offset: 0x000A224C
		private void YouthDeckhandCorsairNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SelectedTitleType = "seafarer";
			string playerEquipmentId = this.GetPlayerEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedTitleType, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId, Hero.MainHero.IsFemale);
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_youth_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_childhood_athlete");
					narrativeMenuCharacter.SetEquipment(Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(playerEquipmentId));
				}
			}
		}

		// Token: 0x060017F7 RID: 6135 RVA: 0x000A4110 File Offset: 0x000A2310
		private void GetYouthRaidedRiverTrafficNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Mariner,
				DefaultSkills.Charm
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Social, this._attributeLevelToAdd);
		}

		// Token: 0x060017F8 RID: 6136 RVA: 0x000A4164 File Offset: 0x000A2364
		private bool YouthRaidedRiverTrafficNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "khuzait";
		}

		// Token: 0x060017F9 RID: 6137 RVA: 0x000A4180 File Offset: 0x000A2380
		private void YouthRaidedRiverTrafficNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SelectedTitleType = "seafarer";
			string playerEquipmentId = this.GetPlayerEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedTitleType, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId, Hero.MainHero.IsFemale);
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_youth_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_childhood_athlete");
					narrativeMenuCharacter.SetEquipment(Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(playerEquipmentId));
				}
			}
		}

		// Token: 0x060017FA RID: 6138 RVA: 0x000A4244 File Offset: 0x000A2444
		private void GetYouthCoastalDefenderNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Bow,
				NavalSkills.Boatswain
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Vigor, this._attributeLevelToAdd);
		}

		// Token: 0x060017FB RID: 6139 RVA: 0x000A4298 File Offset: 0x000A2498
		private bool YouthCoastalDefenderNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "battania";
		}

		// Token: 0x060017FC RID: 6140 RVA: 0x000A42B4 File Offset: 0x000A24B4
		private void YouthCoastalDefenderNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SelectedTitleType = "seafarer";
			string playerEquipmentId = this.GetPlayerEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedTitleType, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId, Hero.MainHero.IsFemale);
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_youth_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_childhood_athlete");
					narrativeMenuCharacter.SetEquipment(Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(playerEquipmentId));
				}
			}
		}

		// Token: 0x060017FD RID: 6141 RVA: 0x000A4378 File Offset: 0x000A2578
		private void GetYouthServeRaiderShipNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Mariner,
				DefaultSkills.OneHanded
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Vigor, this._attributeLevelToAdd);
		}

		// Token: 0x060017FE RID: 6142 RVA: 0x000A43CC File Offset: 0x000A25CC
		private bool YouthServeRaiderShipNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x060017FF RID: 6143 RVA: 0x000A43E8 File Offset: 0x000A25E8
		private void YouthServeRaiderShipNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SelectedTitleType = "seafarer";
			string playerEquipmentId = this.GetPlayerEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedTitleType, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId, Hero.MainHero.IsFemale);
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_youth_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_childhood_athlete");
					narrativeMenuCharacter.SetEquipment(Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(playerEquipmentId));
				}
			}
		}

		// Token: 0x04000C41 RID: 3137
		private readonly IReadOnlyDictionary<string, string> _occupationToEquipmentMapping = new Dictionary<string, string>
		{
			{
				"retainer",
				"retainer"
			},
			{
				"bard",
				"bard"
			},
			{
				"hunter",
				"hunter"
			},
			{
				"mercenary",
				"mercenary"
			},
			{
				"infantry",
				"infantry"
			},
			{
				"skirmisher",
				"skirmisher"
			},
			{
				"artisan",
				"artisan"
			},
			{
				"vagabond",
				"vagabond"
			},
			{
				"guard",
				"guard"
			},
			{
				"artisan_urban",
				"artisan"
			},
			{
				"mercenary_urban",
				"artisan"
			},
			{
				"merchant_urban",
				"merchant"
			},
			{
				"vagabond_urban",
				"vagabond"
			},
			{
				"seafarer",
				"seafarer"
			},
			{
				"shipmaster_urban",
				"shipmaster"
			}
		};

		// Token: 0x04000C42 RID: 3138
		public const string MotherNarrativeCharacterStringId = "mother_character";

		// Token: 0x04000C43 RID: 3139
		public const string FatherNarrativeCharacterStringId = "father_character";

		// Token: 0x04000C44 RID: 3140
		public const string PlayerChildhoodCharacterStringId = "player_childhood_character";

		// Token: 0x04000C45 RID: 3141
		public const string PlayerEducationCharacterStringId = "player_education_character";

		// Token: 0x04000C46 RID: 3142
		public const string PlayerYouthCharacterStringId = "player_youth_character";

		// Token: 0x04000C47 RID: 3143
		private int _focusToAdd;

		// Token: 0x04000C48 RID: 3144
		private int _skillLevelToAdd;

		// Token: 0x04000C49 RID: 3145
		private int _attributeLevelToAdd;

		// Token: 0x020002A8 RID: 680
		private static class NavalCharacterOccupationTypes
		{
			// Token: 0x06001D8F RID: 7567 RVA: 0x000C28B8 File Offset: 0x000C0AB8
			public static bool IsUrbanOccupation(string occupation)
			{
				return occupation == "mercenary_urban" || occupation == "merchant_urban" || occupation == "vagabond_urban" || occupation == "artisan_urban" || occupation == "shipmaster_urban" || occupation == "retainer_urban" || occupation == "physician_urban" || occupation == "healer_urban" || occupation == "bard_urban";
			}

			// Token: 0x040011AE RID: 4526
			public const string Retainer = "retainer";

			// Token: 0x040011AF RID: 4527
			public const string Bard = "bard";

			// Token: 0x040011B0 RID: 4528
			public const string Hunter = "hunter";

			// Token: 0x040011B1 RID: 4529
			public const string Mercenary = "mercenary";

			// Token: 0x040011B2 RID: 4530
			public const string Infantry = "infantry";

			// Token: 0x040011B3 RID: 4531
			public const string Skirmisher = "skirmisher";

			// Token: 0x040011B4 RID: 4532
			public const string Artisan = "artisan";

			// Token: 0x040011B5 RID: 4533
			public const string Vagabond = "vagabond";

			// Token: 0x040011B6 RID: 4534
			public const string Guard = "guard";

			// Token: 0x040011B7 RID: 4535
			public const string ArtisanUrban = "artisan_urban";

			// Token: 0x040011B8 RID: 4536
			public const string MercenaryUrban = "mercenary_urban";

			// Token: 0x040011B9 RID: 4537
			public const string MerchantUrban = "merchant_urban";

			// Token: 0x040011BA RID: 4538
			public const string VagabondUrban = "vagabond_urban";

			// Token: 0x040011BB RID: 4539
			public const string RetainerUrban = "retainer_urban";

			// Token: 0x040011BC RID: 4540
			public const string PhysicianUrban = "physician_urban";

			// Token: 0x040011BD RID: 4541
			public const string HealerUrban = "healer_urban";

			// Token: 0x040011BE RID: 4542
			public const string BardUrban = "bard_urban";

			// Token: 0x040011BF RID: 4543
			public const string Seafarer = "seafarer";

			// Token: 0x040011C0 RID: 4544
			public const string ShipmasterUrban = "shipmaster_urban";
		}
	}
}
