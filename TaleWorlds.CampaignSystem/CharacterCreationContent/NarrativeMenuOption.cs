using System;
using System.Linq;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.CharacterCreationContent
{
	// Token: 0x02000223 RID: 547
	public sealed class NarrativeMenuOption
	{
		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x060020F7 RID: 8439 RVA: 0x00093DCA File Offset: 0x00091FCA
		public TextObject PositiveEffectText
		{
			get
			{
				return this.Args.PositiveEffectText;
			}
		}

		// Token: 0x060020F8 RID: 8440 RVA: 0x00093DD8 File Offset: 0x00091FD8
		public NarrativeMenuOption(string stringId, TextObject text, TextObject descriptionText, GetNarrativeMenuOptionArgsDelegate getNarrativeMenuOptionArgs, NarrativeMenuOptionOnConditionDelegate onCondition, NarrativeMenuOptionOnSelectDelegate onSelect, NarrativeMenuOptionOnConsequenceDelegate onConsequence)
		{
			this.StringId = stringId;
			this.Text = text;
			this.DescriptionText = descriptionText;
			this._onConditionInternal = onCondition;
			this._onSelectInternal = onSelect;
			this._onConsequenceInternal = onConsequence;
			this._getNarrativeMenuOptionArgs = getNarrativeMenuOptionArgs;
			this.Args = new NarrativeMenuOptionArgs();
		}

		// Token: 0x060020F9 RID: 8441 RVA: 0x00093E2B File Offset: 0x0009202B
		public bool OnCondition(CharacterCreationManager characterCreationManager)
		{
			return this._onConditionInternal == null || this._onConditionInternal(characterCreationManager);
		}

		// Token: 0x060020FA RID: 8442 RVA: 0x00093E44 File Offset: 0x00092044
		public void OnSelect(CharacterCreationManager characterCreationManager)
		{
			GetNarrativeMenuOptionArgsDelegate getNarrativeMenuOptionArgs = this._getNarrativeMenuOptionArgs;
			if (getNarrativeMenuOptionArgs != null)
			{
				getNarrativeMenuOptionArgs(this.Args);
			}
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.IsHuman)
				{
					narrativeMenuCharacter.SetRightHandItem("");
					narrativeMenuCharacter.SetLeftHandItem("");
					narrativeMenuCharacter.EquipLeftHandItemWithEquipmentIndex(EquipmentIndex.WeaponItemBeginSlot);
					narrativeMenuCharacter.EquipRightHandItemWithEquipmentIndex(EquipmentIndex.Weapon1);
				}
			}
			NarrativeMenuOptionOnSelectDelegate onSelectInternal = this._onSelectInternal;
			if (onSelectInternal == null)
			{
				return;
			}
			onSelectInternal(characterCreationManager);
		}

		// Token: 0x060020FB RID: 8443 RVA: 0x00093EEC File Offset: 0x000920EC
		public void OnConsequence(CharacterCreationManager characterCreationManager)
		{
			NarrativeMenuOptionOnConsequenceDelegate onConsequenceInternal = this._onConsequenceInternal;
			if (onConsequenceInternal == null)
			{
				return;
			}
			onConsequenceInternal(characterCreationManager);
		}

		// Token: 0x060020FC RID: 8444 RVA: 0x00093EFF File Offset: 0x000920FF
		public void SetOnCondition(NarrativeMenuOptionOnConditionDelegate onCondition)
		{
			this._onConditionInternal = onCondition;
		}

		// Token: 0x060020FD RID: 8445 RVA: 0x00093F08 File Offset: 0x00092108
		public void SetOnSelect(NarrativeMenuOptionOnSelectDelegate onSelect)
		{
			this._onSelectInternal = onSelect;
		}

		// Token: 0x060020FE RID: 8446 RVA: 0x00093F11 File Offset: 0x00092111
		public void SetOnConsequence(NarrativeMenuOptionOnConsequenceDelegate onConsequence)
		{
			this._onConsequenceInternal = onConsequence;
		}

		// Token: 0x060020FF RID: 8447 RVA: 0x00093F1C File Offset: 0x0009211C
		public void ApplyFinalEffects(CharacterCreationContent characterCreationContent)
		{
			characterCreationContent.ApplySkillAndAttributeEffects(this.Args.AffectedSkills.ToList<SkillObject>(), this.Args.FocusToAdd, this.Args.SkillLevelToAdd, this.Args.EffectedAttribute, this.Args.AttributeLevelToAdd, this.Args.AffectedTraits.ToList<TraitObject>(), this.Args.TraitLevelToAdd, this.Args.RenownToAdd, this.Args.GoldToAdd, this.Args.UnspentFocusToAdd, this.Args.UnspentAttributeToAdd);
		}

		// Token: 0x040009A3 RID: 2467
		public readonly string StringId;

		// Token: 0x040009A4 RID: 2468
		public readonly TextObject Text;

		// Token: 0x040009A5 RID: 2469
		public readonly TextObject DescriptionText;

		// Token: 0x040009A6 RID: 2470
		private NarrativeMenuOptionOnConditionDelegate _onConditionInternal;

		// Token: 0x040009A7 RID: 2471
		private NarrativeMenuOptionOnSelectDelegate _onSelectInternal;

		// Token: 0x040009A8 RID: 2472
		private NarrativeMenuOptionOnConsequenceDelegate _onConsequenceInternal;

		// Token: 0x040009A9 RID: 2473
		private readonly GetNarrativeMenuOptionArgsDelegate _getNarrativeMenuOptionArgs;

		// Token: 0x040009AA RID: 2474
		public readonly NarrativeMenuOptionArgs Args;
	}
}
