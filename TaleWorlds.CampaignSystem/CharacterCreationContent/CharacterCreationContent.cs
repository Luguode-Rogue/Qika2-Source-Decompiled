using System;
using System.Collections.Generic;
using Helpers;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.CharacterCreationContent
{
	// Token: 0x02000210 RID: 528
	public sealed class CharacterCreationContent
	{
		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x06002063 RID: 8291 RVA: 0x00092B41 File Offset: 0x00090D41
		// (set) Token: 0x06002064 RID: 8292 RVA: 0x00092B49 File Offset: 0x00090D49
		public string SelectedTitleType { get; set; }

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x06002065 RID: 8293 RVA: 0x00092B52 File Offset: 0x00090D52
		// (set) Token: 0x06002066 RID: 8294 RVA: 0x00092B5A File Offset: 0x00090D5A
		public string SelectedParentOccupation { get; private set; }

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x06002067 RID: 8295 RVA: 0x00092B63 File Offset: 0x00090D63
		// (set) Token: 0x06002068 RID: 8296 RVA: 0x00092B6B File Offset: 0x00090D6B
		public string DefaultSelectedTitleType { get; set; }

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x06002069 RID: 8297 RVA: 0x00092B74 File Offset: 0x00090D74
		// (set) Token: 0x0600206A RID: 8298 RVA: 0x00092B7C File Offset: 0x00090D7C
		public TextObject ReviewPageDescription { get; private set; }

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x0600206B RID: 8299 RVA: 0x00092B85 File Offset: 0x00090D85
		// (set) Token: 0x0600206C RID: 8300 RVA: 0x00092B8D File Offset: 0x00090D8D
		public string MainCharacterName { get; private set; }

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x0600206D RID: 8301 RVA: 0x00092B96 File Offset: 0x00090D96
		// (set) Token: 0x0600206E RID: 8302 RVA: 0x00092B9E File Offset: 0x00090D9E
		public CultureObject SelectedCulture { get; private set; }

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x0600206F RID: 8303 RVA: 0x00092BA7 File Offset: 0x00090DA7
		// (set) Token: 0x06002070 RID: 8304 RVA: 0x00092BAF File Offset: 0x00090DAF
		public Banner SelectedBanner { get; private set; }

		// Token: 0x06002071 RID: 8305 RVA: 0x00092BB8 File Offset: 0x00090DB8
		public CharacterCreationContent()
		{
			this.SetMainHeroInitialStats();
		}

		// Token: 0x06002072 RID: 8306 RVA: 0x00092C05 File Offset: 0x00090E05
		public void AddCharacterCreationCulture(CultureObject culture, int focusToAddByCulture, int skillLevelToAddByCulture)
		{
			if (!this._characterCreationCultures.ContainsKey(culture))
			{
				this._characterCreationCultures.Add(culture, new KeyValuePair<int, int>(focusToAddByCulture, skillLevelToAddByCulture));
				return;
			}
			this._characterCreationCultures[culture] = new KeyValuePair<int, int>(focusToAddByCulture, skillLevelToAddByCulture);
		}

		// Token: 0x06002073 RID: 8307 RVA: 0x00092C3C File Offset: 0x00090E3C
		public int GetFocusToAddByCulture(CultureObject culture)
		{
			return this._characterCreationCultures[culture].Key;
		}

		// Token: 0x06002074 RID: 8308 RVA: 0x00092C60 File Offset: 0x00090E60
		public int GetSkillLevelToAddByCulture(CultureObject culture)
		{
			return this._characterCreationCultures[culture].Value;
		}

		// Token: 0x06002075 RID: 8309 RVA: 0x00092C81 File Offset: 0x00090E81
		public void ChangeReviewPageDescription(TextObject reviewPageDescription)
		{
			this.ReviewPageDescription = reviewPageDescription;
		}

		// Token: 0x06002076 RID: 8310 RVA: 0x00092C8A File Offset: 0x00090E8A
		public void SetMainCharacterName(string name)
		{
			this.MainCharacterName = name;
		}

		// Token: 0x06002077 RID: 8311 RVA: 0x00092C93 File Offset: 0x00090E93
		public void SetParentOccupation(string occupationType)
		{
			this.SelectedParentOccupation = occupationType;
		}

		// Token: 0x06002078 RID: 8312 RVA: 0x00092C9C File Offset: 0x00090E9C
		public void ApplySkillAndAttributeEffects(List<SkillObject> skills, int focusToAdd, int skillLevelToAdd, CharacterAttribute attribute, int attributeLevelToAdd, List<TraitObject> traits = null, int traitLevelToAdd = 0, int renownToAdd = 0, int goldToAdd = 0, int unspentFocusPoints = 0, int unspentAttributePoints = 0)
		{
			foreach (SkillObject skill in skills)
			{
				Hero.MainHero.HeroDeveloper.AddFocus(skill, focusToAdd, false);
				if (Hero.MainHero.GetSkillValue(skill) == 1)
				{
					Hero.MainHero.HeroDeveloper.ChangeSkillLevel(skill, skillLevelToAdd - 1, false);
				}
				else
				{
					Hero.MainHero.HeroDeveloper.ChangeSkillLevel(skill, skillLevelToAdd, false);
				}
			}
			Hero.MainHero.HeroDeveloper.UnspentFocusPoints += unspentFocusPoints;
			Hero.MainHero.HeroDeveloper.UnspentAttributePoints += unspentAttributePoints;
			if (attribute != null)
			{
				Hero.MainHero.HeroDeveloper.AddAttribute(attribute, attributeLevelToAdd, false);
			}
			if (traits != null && traitLevelToAdd > 0 && traits.Count > 0)
			{
				foreach (TraitObject trait in traits)
				{
					Hero.MainHero.SetTraitLevel(trait, Hero.MainHero.GetTraitLevel(trait) + traitLevelToAdd);
				}
			}
			if (renownToAdd > 0)
			{
				GainRenownAction.Apply(Hero.MainHero, (float)renownToAdd, true);
			}
			if (goldToAdd > 0)
			{
				GiveGoldAction.ApplyBetweenCharacters(null, Hero.MainHero, goldToAdd, true);
			}
			Hero.MainHero.HeroDeveloper.ResetTotalXpForPlayerCharacter();
		}

		// Token: 0x06002079 RID: 8313 RVA: 0x00092E0C File Offset: 0x0009100C
		public void SetMainClanBanner(Banner banner)
		{
			this.SelectedBanner = banner;
		}

		// Token: 0x0600207A RID: 8314 RVA: 0x00092E18 File Offset: 0x00091018
		public void SetSelectedCulture(CultureObject culture, CharacterCreationManager characterCreationManager)
		{
			this.SelectedCulture = culture;
			characterCreationManager.ResetMenuOptions();
			this.SelectedTitleType = this.DefaultSelectedTitleType;
			TextObject textObject = FactionHelper.GenerateClanNameforPlayer();
			Clan.PlayerClan.ChangeClanName(textObject, textObject);
		}

		// Token: 0x0600207B RID: 8315 RVA: 0x00092E50 File Offset: 0x00091050
		public void ApplyCulture(CharacterCreationManager characterCreationManager)
		{
			Hero.MainHero.Culture = this.SelectedCulture;
			Clan.PlayerClan.Culture = this.SelectedCulture;
			Clan.PlayerClan.ResetPlayerHomeAndFactionMidSettlement();
			Hero.MainHero.BornSettlement = Clan.PlayerClan.HomeSettlement;
		}

		// Token: 0x0600207C RID: 8316 RVA: 0x00092E90 File Offset: 0x00091090
		public IEnumerable<CultureObject> GetCultures()
		{
			foreach (KeyValuePair<CultureObject, KeyValuePair<int, int>> keyValuePair in this._characterCreationCultures)
			{
				yield return keyValuePair.Key;
			}
			Dictionary<CultureObject, KeyValuePair<int, int>>.Enumerator enumerator = default(Dictionary<CultureObject, KeyValuePair<int, int>>.Enumerator);
			yield break;
			yield break;
		}

		// Token: 0x0600207D RID: 8317 RVA: 0x00092EA0 File Offset: 0x000910A0
		private void SetMainHeroInitialStats()
		{
			Hero.MainHero.HeroDeveloper.ClearHero();
			Hero.MainHero.HitPoints = 100;
			foreach (SkillObject skill in Skills.All)
			{
				Hero.MainHero.HeroDeveloper.InitializeSkillXp(skill);
			}
			foreach (CharacterAttribute attrib in Attributes.All)
			{
				Hero.MainHero.HeroDeveloper.AddAttribute(attrib, 2, false);
			}
		}

		// Token: 0x0600207E RID: 8318 RVA: 0x00092F64 File Offset: 0x00091164
		public void AddEquipmentToUseGetter(CharacterCreationContent.TryGetEquipmentIdDelegate tryGetEquipmentIdDelegate)
		{
			this._tryGetEquipmentIdDelegates.Add(tryGetEquipmentIdDelegate);
		}

		// Token: 0x0600207F RID: 8319 RVA: 0x00092F74 File Offset: 0x00091174
		public bool TryGetEquipmentToUse(string occupationId, out string equipmentId)
		{
			for (int i = this._tryGetEquipmentIdDelegates.Count - 1; i >= 0; i--)
			{
				if (this._tryGetEquipmentIdDelegates[i](occupationId, out equipmentId))
				{
					return true;
				}
			}
			equipmentId = null;
			return false;
		}

		// Token: 0x04000969 RID: 2409
		public int FocusToAdd = 1;

		// Token: 0x0400096A RID: 2410
		public int SkillLevelToAdd = 10;

		// Token: 0x0400096B RID: 2411
		public int AttributeLevelToAdd = 1;

		// Token: 0x04000973 RID: 2419
		public int StartingAge = 20;

		// Token: 0x04000974 RID: 2420
		private readonly Dictionary<CultureObject, KeyValuePair<int, int>> _characterCreationCultures = new Dictionary<CultureObject, KeyValuePair<int, int>>();

		// Token: 0x04000975 RID: 2421
		private readonly List<CharacterCreationContent.TryGetEquipmentIdDelegate> _tryGetEquipmentIdDelegates = new List<CharacterCreationContent.TryGetEquipmentIdDelegate>();

		// Token: 0x02000632 RID: 1586
		// (Invoke) Token: 0x0600531D RID: 21277
		public delegate bool TryGetEquipmentIdDelegate(string occupationId, out string equipmentId);
	}
}
