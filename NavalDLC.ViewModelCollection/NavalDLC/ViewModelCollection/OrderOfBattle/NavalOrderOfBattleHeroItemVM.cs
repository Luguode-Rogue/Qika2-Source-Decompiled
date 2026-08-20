using System;
using System.Collections.Generic;
using System.Linq;
using SandBox.ViewModelCollection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.ViewModelCollection.OrderOfBattle
{
	// Token: 0x02000028 RID: 40
	public class NavalOrderOfBattleHeroItemVM : ViewModel
	{
		// Token: 0x06000359 RID: 857 RVA: 0x000106B0 File Offset: 0x0000E8B0
		public NavalOrderOfBattleHeroItemVM(IAgentOriginBase agentOrigin, Action<NavalOrderOfBattleHeroItemVM, bool> onSelected)
		{
			this._onSelected = onSelected;
			this.AgentOrigin = agentOrigin;
			this.ImageIdentifier = new CharacterImageIdentifierVM(CharacterCode.CreateFrom(agentOrigin.Troop));
			this.IsMainHero = agentOrigin.Troop.IsPlayerCharacter;
			this.Tooltip = new BasicTooltipViewModel(() => this._cachedTooltipProperties);
			this.RefreshValues();
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00010775 File Offset: 0x0000E975
		public override void RefreshValues()
		{
			base.RefreshValues();
			this._cachedTooltipProperties = this.GetTooltip();
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00010789 File Offset: 0x0000E989
		public void ExecuteSelect()
		{
			if (!this.IsDisabled)
			{
				Action<NavalOrderOfBattleHeroItemVM, bool> onSelected = this._onSelected;
				if (onSelected == null)
				{
					return;
				}
				onSelected(this, true);
			}
		}

		// Token: 0x0600035C RID: 860 RVA: 0x000107A5 File Offset: 0x0000E9A5
		public void ExecuteToggleSelect()
		{
			if (!this.IsDisabled)
			{
				Action<NavalOrderOfBattleHeroItemVM, bool> onSelected = this._onSelected;
				if (onSelected == null)
				{
					return;
				}
				onSelected(this, !this.IsSelected);
			}
		}

		// Token: 0x0600035D RID: 861 RVA: 0x000107C9 File Offset: 0x0000E9C9
		public void ExecuteDeselect()
		{
			if (!this.IsDisabled)
			{
				Action<NavalOrderOfBattleHeroItemVM, bool> onSelected = this._onSelected;
				if (onSelected == null)
				{
					return;
				}
				onSelected(this, false);
			}
		}

		// Token: 0x0600035E RID: 862 RVA: 0x000107E8 File Offset: 0x0000E9E8
		private List<TooltipProperty> GetTooltip()
		{
			CharacterObject characterObject = this.AgentOrigin.Troop as CharacterObject;
			Hero hero = (characterObject != null) ? characterObject.HeroObject : null;
			List<TooltipProperty> list = new List<TooltipProperty>
			{
				new TooltipProperty(((hero != null) ? hero.Name.ToString() : null) ?? this.AgentOrigin.Troop.Name.ToString(), string.Empty, 0, false, TooltipProperty.TooltipPropertyFlags.Title)
			};
			if (this.IsMainHero)
			{
				list.Add(new TooltipProperty(string.Empty, new TextObject("{=9y7LtTLf}Main hero is always assigned to the first formation.", null).ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None));
				list.Add(new TooltipProperty(string.Empty, string.Empty, 0, false, TooltipProperty.TooltipPropertyFlags.None));
			}
			else if (this.IsDisabled)
			{
				list.Add(new TooltipProperty(string.Empty, new TextObject("{=3XlyBbSE}You cannot move heroes when you are not the general.", null).ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None));
				list.Add(new TooltipProperty(string.Empty, string.Empty, 0, false, TooltipProperty.TooltipPropertyFlags.None));
			}
			if (((hero != null) ? hero.PartyBelongedTo : null) != null)
			{
				list.Add(new TooltipProperty(GameTexts.FindText("str_party", null).ToString(), hero.PartyBelongedTo.Name.ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None));
			}
			if (hero != null)
			{
				foreach (SkillObject skillObject in Skills.All)
				{
					if (skillObject.StringId == "Mariner" || skillObject.StringId == "Boatswain" || skillObject.StringId == "Shipmaster")
					{
						list.Add(new TooltipProperty(skillObject.Name.ToString(), hero.GetSkillValue(skillObject).ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None)
						{
							OnlyShowWhenNotExtended = true
						});
					}
				}
				list.Add(new TooltipProperty(string.Empty, string.Empty, 0, false, TooltipProperty.TooltipPropertyFlags.DefaultSeperator)
				{
					OnlyShowWhenNotExtended = true
				});
				List<PerkObject> first;
				float captainRatingForTroopUsages = Campaign.Current.Models.BattleCaptainModel.GetCaptainRatingForTroopUsages(hero, FormationClass.Infantry.GetTroopUsageFlags(), BattleEnvironment.Naval, out first);
				List<PerkObject> second;
				float captainRatingForTroopUsages2 = Campaign.Current.Models.BattleCaptainModel.GetCaptainRatingForTroopUsages(hero, FormationClass.Ranged.GetTroopUsageFlags(), BattleEnvironment.Naval, out second);
				list.Add(new TooltipProperty(this._infantryInfluenceText.ToString(), ((int)(captainRatingForTroopUsages * 100f)).ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None)
				{
					OnlyShowWhenNotExtended = true
				});
				list.Add(new TooltipProperty(this._rangedInfluenceText.ToString(), ((int)(captainRatingForTroopUsages2 * 100f)).ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None)
				{
					OnlyShowWhenNotExtended = true
				});
				list.Add(new TooltipProperty(string.Empty, string.Empty, 0, false, TooltipProperty.TooltipPropertyFlags.None)
				{
					OnlyShowWhenNotExtended = true
				});
				List<PerkObject> list2 = first.Union(second).ToList<PerkObject>();
				list2.Sort(this._perkComparer);
				if (list2.Count != 0)
				{
					list.Add(new TooltipProperty(this._captainPerksText.ToString(), string.Empty, 0, true, TooltipProperty.TooltipPropertyFlags.Title));
					using (List<PerkObject>.Enumerator enumerator2 = list2.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							PerkObject perkObject = enumerator2.Current;
							if (perkObject.PrimaryRole == PartyRole.Captain || perkObject.SecondaryRole == PartyRole.Captain)
							{
								TextObject textObject = (perkObject.PrimaryRole == PartyRole.Captain) ? perkObject.PrimaryDescription : perkObject.SecondaryDescription;
								string genericImageText = HyperlinkTexts.GetGenericImageText(CampaignUIHelper.GetSkillMeshId(perkObject.Skill, true), 2);
								this._perkDefinitionText.SetTextVariable("PERK_NAME", perkObject.Name).SetTextVariable("SKILL", genericImageText).SetTextVariable("SKILL_LEVEL", perkObject.RequiredSkillValue, 2);
								list.Add(new TooltipProperty(this._perkDefinitionText.ToString(), textObject.ToString(), 0, true, TooltipProperty.TooltipPropertyFlags.None));
							}
						}
						goto IL_3EC;
					}
				}
				list.Add(new TooltipProperty(this._noPerksText.ToString(), string.Empty, 0, true, TooltipProperty.TooltipPropertyFlags.None));
				IL_3EC:
				if (Input.IsGamepadActive)
				{
					GameTexts.SetVariable("EXTEND_KEY", Game.Current.GameTextManager.GetHotKeyGameText("MapHotKeyCategory", "MapFollowModifier").ToString());
				}
				else
				{
					GameTexts.SetVariable("EXTEND_KEY", Game.Current.GameTextManager.FindText("str_game_key_text", "anyalt").ToString());
				}
				list.Add(new TooltipProperty(string.Empty, GameTexts.FindText("str_map_tooltip_info", null).ToString(), -1, false, TooltipProperty.TooltipPropertyFlags.None)
				{
					OnlyShowWhenNotExtended = true
				});
			}
			return list;
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00010C84 File Offset: 0x0000EE84
		public bool GetCanBeUnassignedOrMoved()
		{
			return !this.IsDisabled && !this.IsMainHero;
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000360 RID: 864 RVA: 0x00010C99 File Offset: 0x0000EE99
		// (set) Token: 0x06000361 RID: 865 RVA: 0x00010CA1 File Offset: 0x0000EEA1
		[DataSourceProperty]
		public bool IsDisabled
		{
			get
			{
				return this._isDisabled;
			}
			set
			{
				if (value != this._isDisabled)
				{
					this._isDisabled = value;
					base.OnPropertyChangedWithValue(value, "IsDisabled");
				}
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000362 RID: 866 RVA: 0x00010CBF File Offset: 0x0000EEBF
		// (set) Token: 0x06000363 RID: 867 RVA: 0x00010CC7 File Offset: 0x0000EEC7
		[DataSourceProperty]
		public bool IsSelected
		{
			get
			{
				return this._isSelected;
			}
			set
			{
				if (value != this._isSelected)
				{
					this._isSelected = value;
					base.OnPropertyChangedWithValue(value, "IsSelected");
				}
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000364 RID: 868 RVA: 0x00010CE5 File Offset: 0x0000EEE5
		// (set) Token: 0x06000365 RID: 869 RVA: 0x00010CED File Offset: 0x0000EEED
		[DataSourceProperty]
		public bool IsMainHero
		{
			get
			{
				return this._isMainHero;
			}
			set
			{
				if (value != this._isMainHero)
				{
					this._isMainHero = value;
					base.OnPropertyChangedWithValue(value, "IsMainHero");
				}
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000366 RID: 870 RVA: 0x00010D0B File Offset: 0x0000EF0B
		// (set) Token: 0x06000367 RID: 871 RVA: 0x00010D13 File Offset: 0x0000EF13
		[DataSourceProperty]
		public CharacterImageIdentifierVM ImageIdentifier
		{
			get
			{
				return this._imageIdentifier;
			}
			set
			{
				if (value != this._imageIdentifier)
				{
					this._imageIdentifier = value;
					base.OnPropertyChangedWithValue<CharacterImageIdentifierVM>(value, "ImageIdentifier");
				}
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000368 RID: 872 RVA: 0x00010D31 File Offset: 0x0000EF31
		// (set) Token: 0x06000369 RID: 873 RVA: 0x00010D39 File Offset: 0x0000EF39
		[DataSourceProperty]
		public BasicTooltipViewModel Tooltip
		{
			get
			{
				return this._tooltip;
			}
			set
			{
				if (value != this._tooltip)
				{
					this._tooltip = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "Tooltip");
				}
			}
		}

		// Token: 0x04000136 RID: 310
		public readonly IAgentOriginBase AgentOrigin;

		// Token: 0x04000137 RID: 311
		private readonly Action<NavalOrderOfBattleHeroItemVM, bool> _onSelected;

		// Token: 0x04000138 RID: 312
		private List<TooltipProperty> _cachedTooltipProperties;

		// Token: 0x04000139 RID: 313
		private readonly TextObject _perkDefinitionText = new TextObject("{=jCdZY3i4}{PERK_NAME} ({SKILL_LEVEL} - {SKILL})", null);

		// Token: 0x0400013A RID: 314
		private readonly TextObject _captainPerksText = new TextObject("{=pgXuyHxH}Captain Perks", null);

		// Token: 0x0400013B RID: 315
		private readonly TextObject _infantryInfluenceText = new TextObject("{=SSLUHH6j}Infantry Influence", null);

		// Token: 0x0400013C RID: 316
		private readonly TextObject _rangedInfluenceText = new TextObject("{=0DMM0agr}Ranged Influence", null);

		// Token: 0x0400013D RID: 317
		private readonly TextObject _noPerksText = new TextObject("{=7yaDnyKb}There is no additional perk influence.", null);

		// Token: 0x0400013E RID: 318
		private readonly PerkObjectComparer _perkComparer = new PerkObjectComparer();

		// Token: 0x0400013F RID: 319
		private bool _isDisabled;

		// Token: 0x04000140 RID: 320
		private bool _isSelected;

		// Token: 0x04000141 RID: 321
		private bool _isMainHero;

		// Token: 0x04000142 RID: 322
		private CharacterImageIdentifierVM _imageIdentifier;

		// Token: 0x04000143 RID: 323
		private BasicTooltipViewModel _tooltip;
	}
}
