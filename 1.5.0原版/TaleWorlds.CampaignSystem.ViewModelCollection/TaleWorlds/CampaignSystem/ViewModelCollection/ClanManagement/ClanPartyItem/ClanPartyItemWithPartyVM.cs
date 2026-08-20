using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement.ClanPartyItem
{
	// Token: 0x02000136 RID: 310
	public class ClanPartyItemWithPartyVM : ClanPartyItemVM
	{
		// Token: 0x17000A05 RID: 2565
		// (get) Token: 0x06001D43 RID: 7491 RVA: 0x00069D02 File Offset: 0x00067F02
		// (set) Token: 0x06001D44 RID: 7492 RVA: 0x00069D0A File Offset: 0x00067F0A
		public override int Expense { get; protected set; }

		// Token: 0x17000A06 RID: 2566
		// (get) Token: 0x06001D45 RID: 7493 RVA: 0x00069D13 File Offset: 0x00067F13
		// (set) Token: 0x06001D46 RID: 7494 RVA: 0x00069D1B File Offset: 0x00067F1B
		public override int Income { get; protected set; }

		// Token: 0x17000A07 RID: 2567
		// (get) Token: 0x06001D47 RID: 7495 RVA: 0x00069D24 File Offset: 0x00067F24
		public override Hero Leader
		{
			get
			{
				CharacterObject leader = this._leader;
				if (leader == null)
				{
					return null;
				}
				return leader.HeroObject;
			}
		}

		// Token: 0x17000A08 RID: 2568
		// (get) Token: 0x06001D48 RID: 7496 RVA: 0x00069D37 File Offset: 0x00067F37
		public override CampaignVec2 Position
		{
			get
			{
				PartyBase party = base.Party;
				if (party == null)
				{
					return CampaignVec2.Invalid;
				}
				return party.Position;
			}
		}

		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x06001D49 RID: 7497 RVA: 0x00069D4E File Offset: 0x00067F4E
		public override bool IsLeaderTeleporting
		{
			get
			{
				return this._isLeaderTeleporting;
			}
		}

		// Token: 0x06001D4A RID: 7498 RVA: 0x00069D58 File Offset: 0x00067F58
		public ClanPartyItemWithPartyVM(PartyBase party, Action<ClanPartyItemVM> onAssignment, Action onExpenseChange, Action onShowChangeLeaderPopup, Action<ClanRoleItemVM> onShowChangeRolePopup, ClanPartyItemVM.ClanPartyType type, IDisbandPartyCampaignBehavior disbandBehavior, ITeleportationCampaignBehavior teleportationBehavior)
		{
			base.Party = party;
			this._type = type;
			this._disbandBehavior = disbandBehavior;
			this._leader = CampaignUIHelper.GetVisualPartyLeader(base.Party);
			this.HasHeroMembers = party.IsMobile;
			this.IsPendingPartyCreation = false;
			if (this._leader == null)
			{
				TroopRosterElement troopRosterElement = base.Party.MemberRoster.GetTroopRoster().FirstOrDefault<TroopRosterElement>();
				if (!troopRosterElement.Equals(default(TroopRosterElement)))
				{
					this._leader = troopRosterElement.Character;
				}
				else
				{
					IFaction mapFaction = base.Party.MapFaction;
					this._leader = ((mapFaction != null) ? mapFaction.BasicTroop : null);
				}
			}
			CharacterObject leader = this._leader;
			if ((leader == null || !leader.IsHero) && party.IsMobile && (this._type == ClanPartyItemVM.ClanPartyType.Member || this._type == ClanPartyItemVM.ClanPartyType.Caravan))
			{
				Hero teleportingLeaderHero = CampaignUIHelper.GetTeleportingLeaderHero(party.MobileParty, teleportationBehavior);
				this._leader = ((teleportingLeaderHero != null) ? teleportingLeaderHero.CharacterObject : null);
				this._isLeaderTeleporting = (this._leader != null);
			}
			if (this._leader != null)
			{
				CharacterCode characterCode = ClanPartyItemVM.GetCharacterCode(this._leader);
				this.LeaderVisual = new CharacterImageIdentifierVM(characterCode);
				this.CharacterModel = new CharacterViewModel(CharacterViewModel.StanceTypes.None);
				CharacterViewModel characterModel = this.CharacterModel;
				BasicCharacterObject leader2 = this._leader;
				int seed = -1;
				Banner banner = base.Party.Banner;
				characterModel.FillFrom(leader2, seed, (banner != null) ? banner.BannerCode : null);
				CharacterViewModel characterModel2 = this.CharacterModel;
				IFaction mapFaction2 = base.Party.MapFaction;
				characterModel2.ArmorColor1 = ((mapFaction2 != null) ? mapFaction2.Color : 0U);
				CharacterViewModel characterModel3 = this.CharacterModel;
				IFaction mapFaction3 = base.Party.MapFaction;
				characterModel3.ArmorColor2 = ((mapFaction3 != null) ? mapFaction3.Color2 : 0U);
			}
			else
			{
				this.LeaderVisual = new CharacterImageIdentifierVM(null);
				this.CharacterModel = new CharacterViewModel();
			}
			this._onAssignment = onAssignment;
			this._onExpenseChange = onExpenseChange;
			this._onShowChangeLeaderPopup = onShowChangeLeaderPopup;
			this._onShowChangeRolePopup = onShowChangeRolePopup;
			bool isDisbanding;
			if (!base.Party.MobileParty.IsDisbanding)
			{
				IDisbandPartyCampaignBehavior disbandBehavior2 = this._disbandBehavior;
				isDisbanding = (disbandBehavior2 != null && disbandBehavior2.IsPartyWaitingForDisband(party.MobileParty));
			}
			else
			{
				isDisbanding = true;
			}
			this.IsDisbanding = isDisbanding;
			bool flag = !party.MobileParty.IsMilitia && !party.MobileParty.IsVillager && party.MobileParty.IsActive && !this.IsDisbanding;
			this.ShouldPartyHaveExpense = (flag && (type == ClanPartyItemVM.ClanPartyType.Garrison || type == ClanPartyItemVM.ClanPartyType.Member));
			this.IsCaravan = (type == ClanPartyItemVM.ClanPartyType.Caravan);
			base.AreCommandControlsVisible = (type == ClanPartyItemVM.ClanPartyType.Member);
			TextObject empty = TextObject.GetEmpty();
			this.IsChangeLeaderVisible = (type == ClanPartyItemVM.ClanPartyType.Caravan || type == ClanPartyItemVM.ClanPartyType.Member);
			this.IsChangeLeaderEnabled = (this.IsChangeLeaderVisible && CampaignUIHelper.GetMapScreenActionIsEnabledWithReason(out empty));
			this.ChangeLeaderHint = new HintViewModel(this.IsChangeLeaderEnabled ? this._changeLeaderHintText : empty, null);
			if (this.ShouldPartyHaveExpense)
			{
				if (party.MobileParty != null)
				{
					this.ExpenseItem = new ClanFinanceExpenseItemVM(party.MobileParty);
					this.OnExpenseChange();
				}
				else
				{
					Debug.FailedAssert("This party should have expense info but it doesn't", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem.ViewModelCollection\\ClanManagement\\ClanPartyItem\\ClanPartyItemWithPartyVM.cs", ".ctor", 115);
				}
			}
			if (this.IsCaravan)
			{
				this.Income = Campaign.Current.Models.ClanFinanceModel.CalculateOwnerIncomeFromCaravan(party.MobileParty);
			}
			this.AutoRecruitmentHint = new HintViewModel(GameTexts.FindText("str_clan_auto_recruitment_hint", null), null);
			this.IsAutoRecruitmentVisible = party.MobileParty.IsGarrison;
			this.AutoRecruitmentValue = (party.MobileParty.IsGarrison && base.Party.MobileParty.CurrentSettlement.Town.GarrisonAutoRecruitmentIsEnabled);
			if (this.Leader != null)
			{
				base.AllowRaiding = this.Leader.CanRaid;
				base.DonateTroopsToGarrisons = this.Leader.CanDonateTroopsToGarrison;
				base.MayJoinOtherArmies = this.Leader.CanJoinArmy;
				base.HasFleet = this.Leader.CanHaveFleet;
			}
			this.HeroMembers = new MBBindingList<ClanPartyMemberItemVM>();
			this.Roles = new MBBindingList<ClanRoleItemVM>();
			base.SmallShipHint = new HintViewModel(new TextObject("{=SeXdiWJL}Small Ships", null), null);
			base.MediumShipHint = new HintViewModel(new TextObject("{=XcIDr42e}Medium Ships", null), null);
			base.LargeShipHint = new HintViewModel(new TextObject("{=ReqtAxsC}Large Ships", null), null);
			this.InfantryHint = new BasicTooltipViewModel(() => this.GetPartyTroopInfo(base.Party, FormationClass.Infantry));
			this.CavalryHint = new BasicTooltipViewModel(() => this.GetPartyTroopInfo(base.Party, FormationClass.Cavalry));
			this.RangedHint = new BasicTooltipViewModel(() => this.GetPartyTroopInfo(base.Party, FormationClass.Ranged));
			this.HorseArcherHint = new BasicTooltipViewModel(() => this.GetPartyTroopInfo(base.Party, FormationClass.HorseArcher));
			this.ActionsDisabledHint = new HintViewModel();
			this.InArmyHint = new HintViewModel();
			this.RefreshValues();
		}

		// Token: 0x06001D4B RID: 7499 RVA: 0x0006A208 File Offset: 0x00068408
		public override void UpdateProperties()
		{
			this.MembersText = GameTexts.FindText("str_members", null).ToString();
			this.AssigneesText = GameTexts.FindText("str_clan_assignee_title", null).ToString();
			this.RolesText = GameTexts.FindText("str_clan_role_title", null).ToString();
			this.PartyLeaderRoleEffectsText = GameTexts.FindText("str_clan_party_leader_roles_and_effects", null).ToString();
			this.AutoRecruitmentText = GameTexts.FindText("str_clan_auto_recruitment", null).ToString();
			if (base.Party == PartyBase.MainParty && Hero.MainHero.IsPrisoner)
			{
				TextObject textObject = new TextObject("{=shL0WElC}{TROOP.NAME}{.o} Party", null);
				textObject.SetCharacterProperties("TROOP", Hero.MainHero.CharacterObject, false);
				this.Name = textObject.ToString();
			}
			else if (this._isLeaderTeleporting)
			{
				TextObject textObject2 = new TextObject("{=P5YtNXHR}{LEADER.NAME}{.o} Party", null);
				StringHelpers.SetCharacterProperties("LEADER", this._leader, textObject2, false);
				this.Name = textObject2.ToString();
			}
			else
			{
				this.Name = base.Party.Name.ToString();
			}
			this.IsMainHeroParty = (this._type == ClanPartyItemVM.ClanPartyType.Main);
			this.PartyLocationText = CampaignUIHelper.GetPartyLocationText(base.Party.MobileParty);
			GameTexts.SetVariable("LEFT", base.Party.MobileParty.MemberRoster.TotalManCount);
			PartyBase party = base.Party;
			if (((party != null) ? party.LeaderHero : null) != null)
			{
				GameTexts.SetVariable("RIGHT", base.Party.PartySizeLimit);
			}
			else if (this.Leader != null)
			{
				this.LeaderIsMovingToPartyHint = new HintViewModel(new TextObject("{=g08mptth}Moving to a party to be the new leader", null), null);
				GameTexts.SetVariable("RIGHT", CampaignUIHelper.GetPartySizeLimitForLeader(this.Leader));
			}
			else
			{
				GameTexts.SetVariable("RIGHT", base.Party.MobileParty.MemberRoster.TotalManCount);
			}
			string text = GameTexts.FindText("str_LEFT_over_RIGHT", null).ToString();
			string content = GameTexts.FindText("str_party_morale_party_size", null).ToString();
			this.PartySizeText = text;
			GameTexts.SetVariable("LEFT", content);
			GameTexts.SetVariable("RIGHT", text);
			this.PartySizeSubTitleText = GameTexts.FindText("str_LEFT_colon_RIGHT", null).ToString();
			GameTexts.SetVariable("LEFT", GameTexts.FindText("str_party_wage", null));
			GameTexts.SetVariable("RIGHT", base.Party.MobileParty.TotalWage);
			this.PartyWageSubTitleText = GameTexts.FindText("str_LEFT_colon_RIGHT", null).ToString();
			this.InArmyText = "";
			if (base.Party.MobileParty.Army != null)
			{
				this.IsInArmy = true;
				TextObject textObject3 = GameTexts.FindText("str_clan_in_army_hint", null);
				TextObject textObject4 = textObject3;
				string tag = "ARMY_LEADER";
				MobileParty leaderParty = base.Party.MobileParty.Army.LeaderParty;
				string text2;
				if (leaderParty == null)
				{
					text2 = null;
				}
				else
				{
					Hero leaderHero = leaderParty.LeaderHero;
					text2 = ((leaderHero != null) ? leaderHero.Name.ToString() : null);
				}
				textObject4.SetTextVariable(tag, text2 ?? string.Empty);
				this.InArmyHint = new HintViewModel(textObject3, null);
				this.InArmyText = GameTexts.FindText("str_in_army", null).ToString();
			}
			this.DisbandingText = "";
			this.IsMembersAndRolesVisible = (!this.IsDisbanding && this._type != ClanPartyItemVM.ClanPartyType.Garrison);
			if (this.IsDisbanding)
			{
				this.DisbandingText = GameTexts.FindText("str_disbanding", null).ToString();
			}
			if (this._leader != null)
			{
				CharacterViewModel characterModel = this.CharacterModel;
				BasicCharacterObject leader = this._leader;
				int seed = -1;
				Banner banner = base.Party.Banner;
				characterModel.FillFrom(leader, seed, (banner != null) ? banner.BannerCode : null);
				CharacterViewModel characterModel2 = this.CharacterModel;
				IFaction mapFaction = base.Party.MapFaction;
				characterModel2.ArmorColor1 = ((mapFaction != null) ? mapFaction.Color : 0U);
				CharacterViewModel characterModel3 = this.CharacterModel;
				IFaction mapFaction2 = base.Party.MapFaction;
				characterModel3.ArmorColor2 = ((mapFaction2 != null) ? mapFaction2.Color2 : 0U);
			}
			this.HeroMembers.Clear();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			foreach (TroopRosterElement troopRosterElement in base.Party.MemberRoster.GetTroopRoster())
			{
				Hero heroObject = troopRosterElement.Character.HeroObject;
				if (heroObject != null && heroObject.Clan == Clan.PlayerClan && heroObject.GovernorOf == null)
				{
					ClanPartyMemberItemVM clanPartyMemberItemVM = new ClanPartyMemberItemVM(troopRosterElement.Character.HeroObject, base.Party.MobileParty);
					this.HeroMembers.Add(clanPartyMemberItemVM);
					if (clanPartyMemberItemVM.IsLeader)
					{
						this.LeaderMember = clanPartyMemberItemVM;
					}
				}
				else if (troopRosterElement.Character.DefaultFormationClass.Equals(FormationClass.Infantry))
				{
					num += troopRosterElement.Number;
				}
				else if (troopRosterElement.Character.DefaultFormationClass.Equals(FormationClass.Ranged))
				{
					num2 += troopRosterElement.Number;
				}
				else if (troopRosterElement.Character.DefaultFormationClass.Equals(FormationClass.Cavalry))
				{
					num3 += troopRosterElement.Number;
				}
				else if (troopRosterElement.Character.DefaultFormationClass.Equals(FormationClass.HorseArcher))
				{
					num4 += troopRosterElement.Number;
				}
			}
			if (this._isLeaderTeleporting)
			{
				ClanPartyMemberItemVM clanPartyMemberItemVM2 = new ClanPartyMemberItemVM(this._leader.HeroObject, base.Party.MobileParty);
				this.LeaderMember = clanPartyMemberItemVM2;
				this.HeroMembers.Insert(0, clanPartyMemberItemVM2);
			}
			this.HasCompanion = (this.HeroMembers.Count > 1);
			if (this.IsMembersAndRolesVisible)
			{
				this.Roles.ApplyActionOnAllItems(delegate(ClanRoleItemVM x)
				{
					x.OnFinalize();
				});
				this.Roles.Clear();
				foreach (PartyRole role in Campaign.Current.Models.ClanMemberPartyRoleModel.GetAssignablePartyRoles())
				{
					this.Roles.Add(new ClanRoleItemVM(base.Party.MobileParty, role, this.HeroMembers, new Action<ClanRoleItemVM>(this.OnRoleSelectionToggled)));
				}
			}
			this.InfantryCount = num;
			this.RangedCount = num2;
			this.CavalryCount = num3;
			this.HorseArcherCount = num4;
			TextObject hintText;
			bool mapScreenActionIsEnabledWithReason = CampaignUIHelper.GetMapScreenActionIsEnabledWithReason(out hintText);
			this.CanUseActions = (mapScreenActionIsEnabledWithReason && !this.IsDisbanding);
			if (!mapScreenActionIsEnabledWithReason)
			{
				this.AutoRecruitmentHint.HintText = this.ActionsDisabledHint.HintText;
				if (this.ExpenseItem != null)
				{
					this.ExpenseItem.IsEnabled = this.CanUseActions;
					this.ExpenseItem.WageLimitHint.HintText = this.ActionsDisabledHint.HintText;
				}
				foreach (ClanRoleItemVM clanRoleItemVM in this.Roles)
				{
					clanRoleItemVM.SetEnabled(false, this.ActionsDisabledHint.HintText);
				}
				this.ActionsDisabledHint.HintText = hintText;
			}
			else if (this.IsDisbanding)
			{
				this.ActionsDisabledHint.HintText = new TextObject("{=BHFxYCpv}You cannot perform this action while the party is disbanding", null);
			}
			else
			{
				this.ActionsDisabledHint.HintText = TextObject.GetEmpty();
			}
			this.ShipCount = base.Party.Ships.Count;
			this.ShipCountText = GameTexts.FindText("str_LEFT_colon_RIGHT", null).SetTextVariable("LEFT", new TextObject("{=7Q8ufo5X}Ships", null).ToString()).SetTextVariable("RIGHT", this.ShipCount).ToString();
			this.RefreshFleetComposition();
		}

		// Token: 0x06001D4C RID: 7500 RVA: 0x0006AA08 File Offset: 0x00068C08
		private void RefreshFleetComposition()
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			foreach (Ship ship in base.Party.Ships)
			{
				ShipHull shipHull = ship.ShipHull;
				ShipHull.ShipType? shipType = (shipHull != null) ? new ShipHull.ShipType?(shipHull.Type) : null;
				if (shipType != null)
				{
					switch (shipType.GetValueOrDefault())
					{
					case ShipHull.ShipType.Light:
						num++;
						break;
					case ShipHull.ShipType.Medium:
						num2++;
						break;
					case ShipHull.ShipType.Heavy:
						num3++;
						break;
					}
				}
			}
			base.SmallShipCount = num;
			base.MediumShipCount = num2;
			base.LargeShipCount = num3;
		}

		// Token: 0x06001D4D RID: 7501 RVA: 0x0006AACC File Offset: 0x00068CCC
		private void OnExpenseChange()
		{
			this._onExpenseChange();
		}

		// Token: 0x06001D4E RID: 7502 RVA: 0x0006AAD9 File Offset: 0x00068CD9
		public override void OnPartySelection()
		{
			this._onAssignment(this);
		}

		// Token: 0x06001D4F RID: 7503 RVA: 0x0006AAE7 File Offset: 0x00068CE7
		public override void ExecuteChangeLeader()
		{
			Action onShowChangeLeaderPopup = this._onShowChangeLeaderPopup;
			if (onShowChangeLeaderPopup == null)
			{
				return;
			}
			onShowChangeLeaderPopup();
		}

		// Token: 0x06001D50 RID: 7504 RVA: 0x0006AAF9 File Offset: 0x00068CF9
		private void ExecuteLocationLink(string link)
		{
			Campaign.Current.EncyclopediaManager.GoToLink(link);
		}

		// Token: 0x06001D51 RID: 7505 RVA: 0x0006AB0C File Offset: 0x00068D0C
		private void OnAutoRecruitChanged(bool value)
		{
			if (base.Party.IsMobile && base.Party.MobileParty.IsGarrison)
			{
				Settlement homeSettlement = base.Party.MobileParty.HomeSettlement;
				if (((homeSettlement != null) ? homeSettlement.Town : null) != null)
				{
					base.Party.MobileParty.HomeSettlement.Town.GarrisonAutoRecruitmentIsEnabled = value;
				}
			}
		}

		// Token: 0x06001D52 RID: 7506 RVA: 0x0006AB71 File Offset: 0x00068D71
		private void OnRoleSelectionToggled(ClanRoleItemVM role)
		{
			Action<ClanRoleItemVM> onShowChangeRolePopup = this._onShowChangeRolePopup;
			if (onShowChangeRolePopup == null)
			{
				return;
			}
			onShowChangeRolePopup(role);
		}

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x06001D53 RID: 7507 RVA: 0x0006AB84 File Offset: 0x00068D84
		// (set) Token: 0x06001D54 RID: 7508 RVA: 0x0006AB8C File Offset: 0x00068D8C
		[DataSourceProperty]
		public override CharacterViewModel CharacterModel
		{
			get
			{
				return this._characterModel;
			}
			set
			{
				if (value != this._characterModel)
				{
					this._characterModel = value;
					base.OnPropertyChangedWithValue<CharacterViewModel>(value, "CharacterModel");
				}
			}
		}

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x06001D55 RID: 7509 RVA: 0x0006ABAA File Offset: 0x00068DAA
		// (set) Token: 0x06001D56 RID: 7510 RVA: 0x0006ABB2 File Offset: 0x00068DB2
		[DataSourceProperty]
		public override CharacterImageIdentifierVM LeaderVisual
		{
			get
			{
				return this._leaderVisual;
			}
			set
			{
				if (value != this._leaderVisual)
				{
					this._leaderVisual = value;
					base.OnPropertyChangedWithValue<CharacterImageIdentifierVM>(value, "LeaderVisual");
				}
			}
		}

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x06001D57 RID: 7511 RVA: 0x0006ABD0 File Offset: 0x00068DD0
		// (set) Token: 0x06001D58 RID: 7512 RVA: 0x0006ABD8 File Offset: 0x00068DD8
		[DataSourceProperty]
		public override bool IsSelected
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

		// Token: 0x17000A0D RID: 2573
		// (get) Token: 0x06001D59 RID: 7513 RVA: 0x0006ABF6 File Offset: 0x00068DF6
		// (set) Token: 0x06001D5A RID: 7514 RVA: 0x0006ABFE File Offset: 0x00068DFE
		[DataSourceProperty]
		public override bool HasHeroMembers
		{
			get
			{
				return this._hasHeroMembers;
			}
			set
			{
				if (value != this._hasHeroMembers)
				{
					this._hasHeroMembers = value;
					base.OnPropertyChangedWithValue(value, "HasHeroMembers");
				}
			}
		}

		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x06001D5B RID: 7515 RVA: 0x0006AC1C File Offset: 0x00068E1C
		// (set) Token: 0x06001D5C RID: 7516 RVA: 0x0006AC24 File Offset: 0x00068E24
		[DataSourceProperty]
		public override bool IsClanRoleSelectionHighlightEnabled
		{
			get
			{
				return this._isClanRoleSelectionHighlightEnabled;
			}
			set
			{
				if (value != this._isClanRoleSelectionHighlightEnabled)
				{
					this._isClanRoleSelectionHighlightEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsClanRoleSelectionHighlightEnabled");
				}
			}
		}

		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x06001D5D RID: 7517 RVA: 0x0006AC42 File Offset: 0x00068E42
		// (set) Token: 0x06001D5E RID: 7518 RVA: 0x0006AC4A File Offset: 0x00068E4A
		[DataSourceProperty]
		public override bool IsRoleSelectionPopupVisible
		{
			get
			{
				return this._isRoleSelectionPopupVisible;
			}
			set
			{
				if (value != this._isRoleSelectionPopupVisible)
				{
					this._isRoleSelectionPopupVisible = value;
					base.OnPropertyChangedWithValue(value, "IsRoleSelectionPopupVisible");
				}
			}
		}

		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x06001D5F RID: 7519 RVA: 0x0006AC68 File Offset: 0x00068E68
		// (set) Token: 0x06001D60 RID: 7520 RVA: 0x0006AC70 File Offset: 0x00068E70
		[DataSourceProperty]
		public override bool IsDisbanding
		{
			get
			{
				return this._isDisbanding;
			}
			set
			{
				if (value != this._isDisbanding)
				{
					this._isDisbanding = value;
					base.OnPropertyChangedWithValue(value, "IsDisbanding");
				}
			}
		}

		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x06001D61 RID: 7521 RVA: 0x0006AC8E File Offset: 0x00068E8E
		// (set) Token: 0x06001D62 RID: 7522 RVA: 0x0006AC96 File Offset: 0x00068E96
		[DataSourceProperty]
		public override bool IsInArmy
		{
			get
			{
				return this._isInArmy;
			}
			set
			{
				if (value != this._isInArmy)
				{
					this._isInArmy = value;
					base.OnPropertyChangedWithValue(value, "IsInArmy");
				}
			}
		}

		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x06001D63 RID: 7523 RVA: 0x0006ACB4 File Offset: 0x00068EB4
		// (set) Token: 0x06001D64 RID: 7524 RVA: 0x0006ACBC File Offset: 0x00068EBC
		[DataSourceProperty]
		public override bool CanUseActions
		{
			get
			{
				return this._canUseActions;
			}
			set
			{
				if (value != this._canUseActions)
				{
					this._canUseActions = value;
					base.OnPropertyChangedWithValue(value, "CanUseActions");
				}
			}
		}

		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x06001D65 RID: 7525 RVA: 0x0006ACDA File Offset: 0x00068EDA
		// (set) Token: 0x06001D66 RID: 7526 RVA: 0x0006ACE2 File Offset: 0x00068EE2
		[DataSourceProperty]
		public override bool IsChangeLeaderVisible
		{
			get
			{
				return this._isChangeLeaderVisible;
			}
			set
			{
				if (value != this._isChangeLeaderVisible)
				{
					this._isChangeLeaderVisible = value;
					base.OnPropertyChangedWithValue(value, "IsChangeLeaderVisible");
				}
			}
		}

		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x06001D67 RID: 7527 RVA: 0x0006AD00 File Offset: 0x00068F00
		// (set) Token: 0x06001D68 RID: 7528 RVA: 0x0006AD08 File Offset: 0x00068F08
		[DataSourceProperty]
		public override bool IsChangeLeaderEnabled
		{
			get
			{
				return this._isChangeLeaderEnabled;
			}
			set
			{
				if (value != this._isChangeLeaderEnabled)
				{
					this._isChangeLeaderEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsChangeLeaderEnabled");
				}
			}
		}

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x06001D69 RID: 7529 RVA: 0x0006AD26 File Offset: 0x00068F26
		// (set) Token: 0x06001D6A RID: 7530 RVA: 0x0006AD2E File Offset: 0x00068F2E
		[DataSourceProperty]
		public override HintViewModel ActionsDisabledHint
		{
			get
			{
				return this._actionsDisabledHint;
			}
			set
			{
				if (value != this._actionsDisabledHint)
				{
					this._actionsDisabledHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "ActionsDisabledHint");
				}
			}
		}

		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x06001D6B RID: 7531 RVA: 0x0006AD4C File Offset: 0x00068F4C
		// (set) Token: 0x06001D6C RID: 7532 RVA: 0x0006AD54 File Offset: 0x00068F54
		[DataSourceProperty]
		public override bool IsPendingPartyCreation
		{
			get
			{
				return this._isPendingPartyCreation;
			}
			set
			{
				if (value != this._isPendingPartyCreation)
				{
					this._isPendingPartyCreation = value;
					base.OnPropertyChangedWithValue(value, "IsPendingPartyCreation");
				}
			}
		}

		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x06001D6D RID: 7533 RVA: 0x0006AD72 File Offset: 0x00068F72
		// (set) Token: 0x06001D6E RID: 7534 RVA: 0x0006AD7A File Offset: 0x00068F7A
		[DataSourceProperty]
		public override bool IsCaravan
		{
			get
			{
				return this._isCaravan;
			}
			set
			{
				if (value != this._isCaravan)
				{
					this._isCaravan = value;
					base.OnPropertyChangedWithValue(value, "IsCaravan");
				}
			}
		}

		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x06001D6F RID: 7535 RVA: 0x0006AD98 File Offset: 0x00068F98
		// (set) Token: 0x06001D70 RID: 7536 RVA: 0x0006ADA0 File Offset: 0x00068FA0
		[DataSourceProperty]
		public override bool ShouldPartyHaveExpense
		{
			get
			{
				return this._shouldPartyHaveExpense;
			}
			set
			{
				if (value != this._shouldPartyHaveExpense)
				{
					this._shouldPartyHaveExpense = value;
					base.OnPropertyChangedWithValue(value, "ShouldPartyHaveExpense");
				}
			}
		}

		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x06001D71 RID: 7537 RVA: 0x0006ADBE File Offset: 0x00068FBE
		// (set) Token: 0x06001D72 RID: 7538 RVA: 0x0006ADC6 File Offset: 0x00068FC6
		[DataSourceProperty]
		public override bool HasCompanion
		{
			get
			{
				return this._hasCompanion;
			}
			set
			{
				if (value != this._hasCompanion)
				{
					this._hasCompanion = value;
					base.OnPropertyChangedWithValue(value, "HasCompanion");
				}
			}
		}

		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x06001D73 RID: 7539 RVA: 0x0006ADE4 File Offset: 0x00068FE4
		// (set) Token: 0x06001D74 RID: 7540 RVA: 0x0006ADEC File Offset: 0x00068FEC
		[DataSourceProperty]
		public override bool IsAutoRecruitmentVisible
		{
			get
			{
				return this._isAutoRecruitmentVisible;
			}
			set
			{
				if (value != this._isAutoRecruitmentVisible)
				{
					this._isAutoRecruitmentVisible = value;
					base.OnPropertyChangedWithValue(value, "IsAutoRecruitmentVisible");
				}
			}
		}

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x06001D75 RID: 7541 RVA: 0x0006AE0A File Offset: 0x0006900A
		// (set) Token: 0x06001D76 RID: 7542 RVA: 0x0006AE12 File Offset: 0x00069012
		[DataSourceProperty]
		public override bool AutoRecruitmentValue
		{
			get
			{
				return this._autoRecruitmentValue;
			}
			set
			{
				if (value != this._autoRecruitmentValue)
				{
					this._autoRecruitmentValue = value;
					base.OnPropertyChangedWithValue(value, "AutoRecruitmentValue");
					this.OnAutoRecruitChanged(value);
				}
			}
		}

		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x06001D77 RID: 7543 RVA: 0x0006AE37 File Offset: 0x00069037
		// (set) Token: 0x06001D78 RID: 7544 RVA: 0x0006AE3F File Offset: 0x0006903F
		[DataSourceProperty]
		public override bool IsMembersAndRolesVisible
		{
			get
			{
				return this._isMembersAndRolesVisible;
			}
			set
			{
				if (value != this._isMembersAndRolesVisible)
				{
					this._isMembersAndRolesVisible = value;
					base.OnPropertyChangedWithValue(value, "IsMembersAndRolesVisible");
				}
			}
		}

		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x06001D79 RID: 7545 RVA: 0x0006AE5D File Offset: 0x0006905D
		// (set) Token: 0x06001D7A RID: 7546 RVA: 0x0006AE65 File Offset: 0x00069065
		[DataSourceProperty]
		public override bool IsMainHeroParty
		{
			get
			{
				return this._isMainHeroParty;
			}
			set
			{
				if (value != this._isMainHeroParty)
				{
					this._isMainHeroParty = value;
					base.OnPropertyChangedWithValue(value, "IsMainHeroParty");
				}
			}
		}

		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x06001D7B RID: 7547 RVA: 0x0006AE83 File Offset: 0x00069083
		// (set) Token: 0x06001D7C RID: 7548 RVA: 0x0006AE8B File Offset: 0x0006908B
		[DataSourceProperty]
		public override ClanFinanceExpenseItemVM ExpenseItem
		{
			get
			{
				return this._expenseItem;
			}
			set
			{
				if (value != this._expenseItem)
				{
					this._expenseItem = value;
					base.OnPropertyChangedWithValue<ClanFinanceExpenseItemVM>(value, "ExpenseItem");
				}
			}
		}

		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x06001D7D RID: 7549 RVA: 0x0006AEA9 File Offset: 0x000690A9
		// (set) Token: 0x06001D7E RID: 7550 RVA: 0x0006AEB1 File Offset: 0x000690B1
		[DataSourceProperty]
		public override ClanPartyMemberItemVM LeaderMember
		{
			get
			{
				return this._leaderMember;
			}
			set
			{
				if (value != this._leaderMember)
				{
					this._leaderMember = value;
					base.OnPropertyChangedWithValue<ClanPartyMemberItemVM>(value, "LeaderMember");
				}
			}
		}

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x06001D7F RID: 7551 RVA: 0x0006AECF File Offset: 0x000690CF
		// (set) Token: 0x06001D80 RID: 7552 RVA: 0x0006AED7 File Offset: 0x000690D7
		[DataSourceProperty]
		public override string PartySizeText
		{
			get
			{
				return this._partySizeText;
			}
			set
			{
				if (value != this._partySizeText)
				{
					this._partySizeText = value;
					base.OnPropertyChanged("PartyStrengthText");
				}
			}
		}

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x06001D81 RID: 7553 RVA: 0x0006AEF9 File Offset: 0x000690F9
		// (set) Token: 0x06001D82 RID: 7554 RVA: 0x0006AF01 File Offset: 0x00069101
		[DataSourceProperty]
		public override string ShipCountText
		{
			get
			{
				return this._shipCountText;
			}
			set
			{
				if (value != this._shipCountText)
				{
					this._shipCountText = value;
					base.OnPropertyChangedWithValue<string>(value, "ShipCountText");
				}
			}
		}

		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x06001D83 RID: 7555 RVA: 0x0006AF24 File Offset: 0x00069124
		// (set) Token: 0x06001D84 RID: 7556 RVA: 0x0006AF2C File Offset: 0x0006912C
		[DataSourceProperty]
		public override string MembersText
		{
			get
			{
				return this._membersText;
			}
			set
			{
				if (value != null)
				{
					this._membersText = value;
					base.OnPropertyChangedWithValue<string>(value, "MembersText");
				}
			}
		}

		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x06001D85 RID: 7557 RVA: 0x0006AF44 File Offset: 0x00069144
		// (set) Token: 0x06001D86 RID: 7558 RVA: 0x0006AF4C File Offset: 0x0006914C
		[DataSourceProperty]
		public override string AssigneesText
		{
			get
			{
				return this._assigneesText;
			}
			set
			{
				if (value != this._assigneesText)
				{
					this._assigneesText = value;
					base.OnPropertyChangedWithValue<string>(value, "AssigneesText");
				}
			}
		}

		// Token: 0x17000A24 RID: 2596
		// (get) Token: 0x06001D87 RID: 7559 RVA: 0x0006AF6F File Offset: 0x0006916F
		// (set) Token: 0x06001D88 RID: 7560 RVA: 0x0006AF77 File Offset: 0x00069177
		[DataSourceProperty]
		public override string RolesText
		{
			get
			{
				return this._rolesText;
			}
			set
			{
				if (value != this._rolesText)
				{
					this._rolesText = value;
					base.OnPropertyChangedWithValue<string>(value, "RolesText");
				}
			}
		}

		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x06001D89 RID: 7561 RVA: 0x0006AF9A File Offset: 0x0006919A
		// (set) Token: 0x06001D8A RID: 7562 RVA: 0x0006AFA2 File Offset: 0x000691A2
		[DataSourceProperty]
		public override string PartyLeaderRoleEffectsText
		{
			get
			{
				return this._partyLeaderRoleEffectsText;
			}
			set
			{
				if (value != this._partyLeaderRoleEffectsText)
				{
					this._partyLeaderRoleEffectsText = value;
					base.OnPropertyChangedWithValue<string>(value, "PartyLeaderRoleEffectsText");
				}
			}
		}

		// Token: 0x17000A26 RID: 2598
		// (get) Token: 0x06001D8B RID: 7563 RVA: 0x0006AFC5 File Offset: 0x000691C5
		// (set) Token: 0x06001D8C RID: 7564 RVA: 0x0006AFCD File Offset: 0x000691CD
		[DataSourceProperty]
		public override string PartyLocationText
		{
			get
			{
				return this._partyLocationText;
			}
			set
			{
				if (value != this._partyLocationText)
				{
					this._partyLocationText = value;
					base.OnPropertyChangedWithValue<string>(value, "PartyLocationText");
				}
			}
		}

		// Token: 0x17000A27 RID: 2599
		// (get) Token: 0x06001D8D RID: 7565 RVA: 0x0006AFF0 File Offset: 0x000691F0
		// (set) Token: 0x06001D8E RID: 7566 RVA: 0x0006AFF8 File Offset: 0x000691F8
		[DataSourceProperty]
		public override string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				if (value != this._name)
				{
					this._name = value;
					base.OnPropertyChangedWithValue<string>(value, "Name");
				}
			}
		}

		// Token: 0x17000A28 RID: 2600
		// (get) Token: 0x06001D8F RID: 7567 RVA: 0x0006B01B File Offset: 0x0006921B
		// (set) Token: 0x06001D90 RID: 7568 RVA: 0x0006B023 File Offset: 0x00069223
		[DataSourceProperty]
		public override string PartySizeSubTitleText
		{
			get
			{
				return this._partySizeSubTitleText;
			}
			set
			{
				if (value != this._partySizeSubTitleText)
				{
					this._partySizeSubTitleText = value;
					base.OnPropertyChangedWithValue<string>(value, "PartySizeSubTitleText");
				}
			}
		}

		// Token: 0x17000A29 RID: 2601
		// (get) Token: 0x06001D91 RID: 7569 RVA: 0x0006B046 File Offset: 0x00069246
		// (set) Token: 0x06001D92 RID: 7570 RVA: 0x0006B04E File Offset: 0x0006924E
		[DataSourceProperty]
		public override string PartyWageSubTitleText
		{
			get
			{
				return this._partyWageSubTitleText;
			}
			set
			{
				if (value != this._partyWageSubTitleText)
				{
					this._partyWageSubTitleText = value;
					base.OnPropertyChangedWithValue<string>(value, "PartyWageSubTitleText");
				}
			}
		}

		// Token: 0x17000A2A RID: 2602
		// (get) Token: 0x06001D93 RID: 7571 RVA: 0x0006B071 File Offset: 0x00069271
		// (set) Token: 0x06001D94 RID: 7572 RVA: 0x0006B079 File Offset: 0x00069279
		[DataSourceProperty]
		public override int InfantryCount
		{
			get
			{
				return this._infantryCount;
			}
			set
			{
				if (value != this._infantryCount)
				{
					this._infantryCount = value;
					base.OnPropertyChangedWithValue(value, "InfantryCount");
				}
			}
		}

		// Token: 0x17000A2B RID: 2603
		// (get) Token: 0x06001D95 RID: 7573 RVA: 0x0006B097 File Offset: 0x00069297
		// (set) Token: 0x06001D96 RID: 7574 RVA: 0x0006B09F File Offset: 0x0006929F
		[DataSourceProperty]
		public override int RangedCount
		{
			get
			{
				return this._rangedCount;
			}
			set
			{
				if (value != this._rangedCount)
				{
					this._rangedCount = value;
					base.OnPropertyChangedWithValue(value, "RangedCount");
				}
			}
		}

		// Token: 0x17000A2C RID: 2604
		// (get) Token: 0x06001D97 RID: 7575 RVA: 0x0006B0BD File Offset: 0x000692BD
		// (set) Token: 0x06001D98 RID: 7576 RVA: 0x0006B0C5 File Offset: 0x000692C5
		[DataSourceProperty]
		public override int CavalryCount
		{
			get
			{
				return this._cavalryCount;
			}
			set
			{
				if (value != this._cavalryCount)
				{
					this._cavalryCount = value;
					base.OnPropertyChangedWithValue(value, "CavalryCount");
				}
			}
		}

		// Token: 0x17000A2D RID: 2605
		// (get) Token: 0x06001D99 RID: 7577 RVA: 0x0006B0E3 File Offset: 0x000692E3
		// (set) Token: 0x06001D9A RID: 7578 RVA: 0x0006B0EB File Offset: 0x000692EB
		[DataSourceProperty]
		public override int HorseArcherCount
		{
			get
			{
				return this._horseArcherCount;
			}
			set
			{
				if (value != this._horseArcherCount)
				{
					this._horseArcherCount = value;
					base.OnPropertyChangedWithValue(value, "HorseArcherCount");
				}
			}
		}

		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x06001D9B RID: 7579 RVA: 0x0006B109 File Offset: 0x00069309
		// (set) Token: 0x06001D9C RID: 7580 RVA: 0x0006B111 File Offset: 0x00069311
		[DataSourceProperty]
		public override int ShipCount
		{
			get
			{
				return this._shipCount;
			}
			set
			{
				if (value != this._shipCount)
				{
					this._shipCount = value;
					base.OnPropertyChangedWithValue(value, "ShipCount");
				}
			}
		}

		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x06001D9D RID: 7581 RVA: 0x0006B12F File Offset: 0x0006932F
		// (set) Token: 0x06001D9E RID: 7582 RVA: 0x0006B137 File Offset: 0x00069337
		[DataSourceProperty]
		public override string InArmyText
		{
			get
			{
				return this._inArmyText;
			}
			set
			{
				if (value != this._inArmyText)
				{
					this._inArmyText = value;
					base.OnPropertyChangedWithValue<string>(value, "InArmyText");
				}
			}
		}

		// Token: 0x17000A30 RID: 2608
		// (get) Token: 0x06001D9F RID: 7583 RVA: 0x0006B15A File Offset: 0x0006935A
		// (set) Token: 0x06001DA0 RID: 7584 RVA: 0x0006B162 File Offset: 0x00069362
		[DataSourceProperty]
		public override string DisbandingText
		{
			get
			{
				return this._disbandingText;
			}
			set
			{
				if (value != this._disbandingText)
				{
					this._disbandingText = value;
					base.OnPropertyChangedWithValue<string>(value, "DisbandingText");
				}
			}
		}

		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x06001DA1 RID: 7585 RVA: 0x0006B185 File Offset: 0x00069385
		// (set) Token: 0x06001DA2 RID: 7586 RVA: 0x0006B18D File Offset: 0x0006938D
		[DataSourceProperty]
		public override string AutoRecruitmentText
		{
			get
			{
				return this._autoRecruitmentText;
			}
			set
			{
				if (value != this._autoRecruitmentText)
				{
					this._autoRecruitmentText = value;
					base.OnPropertyChangedWithValue<string>(value, "AutoRecruitmentText");
				}
			}
		}

		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x06001DA3 RID: 7587 RVA: 0x0006B1B0 File Offset: 0x000693B0
		// (set) Token: 0x06001DA4 RID: 7588 RVA: 0x0006B1B8 File Offset: 0x000693B8
		[DataSourceProperty]
		public override HintViewModel AutoRecruitmentHint
		{
			get
			{
				return this._autoRecruitmentHint;
			}
			set
			{
				if (value != this._autoRecruitmentHint)
				{
					this._autoRecruitmentHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "AutoRecruitmentHint");
				}
			}
		}

		// Token: 0x17000A33 RID: 2611
		// (get) Token: 0x06001DA5 RID: 7589 RVA: 0x0006B1D6 File Offset: 0x000693D6
		// (set) Token: 0x06001DA6 RID: 7590 RVA: 0x0006B1DE File Offset: 0x000693DE
		[DataSourceProperty]
		public override HintViewModel LeaderIsMovingToPartyHint
		{
			get
			{
				return this._leaderIsMovingToPartyHint;
			}
			set
			{
				if (value != this._leaderIsMovingToPartyHint)
				{
					this._leaderIsMovingToPartyHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "LeaderIsMovingToPartyHint");
				}
			}
		}

		// Token: 0x17000A34 RID: 2612
		// (get) Token: 0x06001DA7 RID: 7591 RVA: 0x0006B1FC File Offset: 0x000693FC
		// (set) Token: 0x06001DA8 RID: 7592 RVA: 0x0006B204 File Offset: 0x00069404
		[DataSourceProperty]
		public override HintViewModel InArmyHint
		{
			get
			{
				return this._inArmyHint;
			}
			set
			{
				if (value != this._inArmyHint)
				{
					this._inArmyHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "InArmyHint");
				}
			}
		}

		// Token: 0x17000A35 RID: 2613
		// (get) Token: 0x06001DA9 RID: 7593 RVA: 0x0006B222 File Offset: 0x00069422
		// (set) Token: 0x06001DAA RID: 7594 RVA: 0x0006B22A File Offset: 0x0006942A
		[DataSourceProperty]
		public override HintViewModel ChangeLeaderHint
		{
			get
			{
				return this._changeLeaderHint;
			}
			set
			{
				if (value != this._changeLeaderHint)
				{
					this._changeLeaderHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "ChangeLeaderHint");
				}
			}
		}

		// Token: 0x17000A36 RID: 2614
		// (get) Token: 0x06001DAB RID: 7595 RVA: 0x0006B248 File Offset: 0x00069448
		// (set) Token: 0x06001DAC RID: 7596 RVA: 0x0006B250 File Offset: 0x00069450
		[DataSourceProperty]
		public override BasicTooltipViewModel InfantryHint
		{
			get
			{
				return this._infantryHint;
			}
			set
			{
				if (value != this._infantryHint)
				{
					this._infantryHint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "InfantryHint");
				}
			}
		}

		// Token: 0x17000A37 RID: 2615
		// (get) Token: 0x06001DAD RID: 7597 RVA: 0x0006B26E File Offset: 0x0006946E
		// (set) Token: 0x06001DAE RID: 7598 RVA: 0x0006B276 File Offset: 0x00069476
		[DataSourceProperty]
		public override BasicTooltipViewModel RangedHint
		{
			get
			{
				return this._rangedHint;
			}
			set
			{
				if (value != this._rangedHint)
				{
					this._rangedHint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "RangedHint");
				}
			}
		}

		// Token: 0x17000A38 RID: 2616
		// (get) Token: 0x06001DAF RID: 7599 RVA: 0x0006B294 File Offset: 0x00069494
		// (set) Token: 0x06001DB0 RID: 7600 RVA: 0x0006B29C File Offset: 0x0006949C
		[DataSourceProperty]
		public override BasicTooltipViewModel CavalryHint
		{
			get
			{
				return this._cavalryHint;
			}
			set
			{
				if (value != this._cavalryHint)
				{
					this._cavalryHint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "CavalryHint");
				}
			}
		}

		// Token: 0x17000A39 RID: 2617
		// (get) Token: 0x06001DB1 RID: 7601 RVA: 0x0006B2BA File Offset: 0x000694BA
		// (set) Token: 0x06001DB2 RID: 7602 RVA: 0x0006B2C2 File Offset: 0x000694C2
		[DataSourceProperty]
		public override BasicTooltipViewModel HorseArcherHint
		{
			get
			{
				return this._horseArcherHint;
			}
			set
			{
				if (value != this._horseArcherHint)
				{
					this._horseArcherHint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "HorseArcherHint");
				}
			}
		}

		// Token: 0x17000A3A RID: 2618
		// (get) Token: 0x06001DB3 RID: 7603 RVA: 0x0006B2E0 File Offset: 0x000694E0
		// (set) Token: 0x06001DB4 RID: 7604 RVA: 0x0006B2E8 File Offset: 0x000694E8
		[DataSourceProperty]
		public override MBBindingList<ClanPartyMemberItemVM> HeroMembers
		{
			get
			{
				return this._heroMembers;
			}
			set
			{
				if (value != this._heroMembers)
				{
					this._heroMembers = value;
					base.OnPropertyChangedWithValue<MBBindingList<ClanPartyMemberItemVM>>(value, "HeroMembers");
				}
			}
		}

		// Token: 0x17000A3B RID: 2619
		// (get) Token: 0x06001DB5 RID: 7605 RVA: 0x0006B306 File Offset: 0x00069506
		// (set) Token: 0x06001DB6 RID: 7606 RVA: 0x0006B30E File Offset: 0x0006950E
		[DataSourceProperty]
		public override MBBindingList<ClanRoleItemVM> Roles
		{
			get
			{
				return this._roles;
			}
			set
			{
				if (value != this._roles)
				{
					this._roles = value;
					base.OnPropertyChangedWithValue<MBBindingList<ClanRoleItemVM>>(value, "Roles");
				}
			}
		}

		// Token: 0x06001DB7 RID: 7607 RVA: 0x0006B32C File Offset: 0x0006952C
		private List<TooltipProperty> GetPartyTroopInfo(PartyBase party, FormationClass formationClass)
		{
			List<TooltipProperty> list = new List<TooltipProperty>();
			list.Add(new TooltipProperty("", GameTexts.FindText("str_formation_class_string", formationClass.GetName()).ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.Title));
			foreach (TroopRosterElement troopRosterElement in base.Party.MemberRoster.GetTroopRoster())
			{
				if (!troopRosterElement.Character.IsHero && troopRosterElement.Character.DefaultFormationClass.Equals(formationClass))
				{
					list.Add(new TooltipProperty(troopRosterElement.Character.Name.ToString(), troopRosterElement.Number.ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None));
				}
			}
			return list;
		}

		// Token: 0x04000D5D RID: 3421
		private readonly Action<ClanPartyItemVM> _onAssignment;

		// Token: 0x04000D5E RID: 3422
		private readonly Action _onExpenseChange;

		// Token: 0x04000D5F RID: 3423
		private readonly Action _onShowChangeLeaderPopup;

		// Token: 0x04000D60 RID: 3424
		private readonly Action<ClanRoleItemVM> _onShowChangeRolePopup;

		// Token: 0x04000D61 RID: 3425
		private readonly ClanPartyItemVM.ClanPartyType _type;

		// Token: 0x04000D62 RID: 3426
		private readonly TextObject _changeLeaderHintText = GameTexts.FindText("str_change_party_leader", null);

		// Token: 0x04000D63 RID: 3427
		private readonly IDisbandPartyCampaignBehavior _disbandBehavior;

		// Token: 0x04000D64 RID: 3428
		private readonly bool _isLeaderTeleporting;

		// Token: 0x04000D65 RID: 3429
		private readonly CharacterObject _leader;

		// Token: 0x04000D66 RID: 3430
		private ClanFinanceExpenseItemVM _expenseItem;

		// Token: 0x04000D67 RID: 3431
		private ClanPartyMemberItemVM _leaderMember;

		// Token: 0x04000D68 RID: 3432
		private CharacterImageIdentifierVM _leaderVisual;

		// Token: 0x04000D69 RID: 3433
		private bool _isMainHeroParty;

		// Token: 0x04000D6A RID: 3434
		private bool _isSelected;

		// Token: 0x04000D6B RID: 3435
		private bool _hasHeroMembers;

		// Token: 0x04000D6C RID: 3436
		private string _partyLocationText;

		// Token: 0x04000D6D RID: 3437
		private string _partySizeText;

		// Token: 0x04000D6E RID: 3438
		private string _shipCountText;

		// Token: 0x04000D6F RID: 3439
		private string _membersText;

		// Token: 0x04000D70 RID: 3440
		private string _assigneesText;

		// Token: 0x04000D71 RID: 3441
		private string _rolesText;

		// Token: 0x04000D72 RID: 3442
		private string _partyLeaderRoleEffectsText;

		// Token: 0x04000D73 RID: 3443
		private string _name;

		// Token: 0x04000D74 RID: 3444
		private string _partySizeSubTitleText;

		// Token: 0x04000D75 RID: 3445
		private string _partyWageSubTitleText;

		// Token: 0x04000D76 RID: 3446
		private int _infantryCount;

		// Token: 0x04000D77 RID: 3447
		private int _rangedCount;

		// Token: 0x04000D78 RID: 3448
		private int _cavalryCount;

		// Token: 0x04000D79 RID: 3449
		private int _horseArcherCount;

		// Token: 0x04000D7A RID: 3450
		private int _shipCount;

		// Token: 0x04000D7B RID: 3451
		private string _inArmyText;

		// Token: 0x04000D7C RID: 3452
		private string _disbandingText;

		// Token: 0x04000D7D RID: 3453
		private string _autoRecruitmentText;

		// Token: 0x04000D7E RID: 3454
		private bool _autoRecruitmentValue;

		// Token: 0x04000D7F RID: 3455
		private bool _isAutoRecruitmentVisible;

		// Token: 0x04000D80 RID: 3456
		private bool _shouldPartyHaveExpense;

		// Token: 0x04000D81 RID: 3457
		private bool _hasCompanion;

		// Token: 0x04000D82 RID: 3458
		private bool _isMembersAndRolesVisible;

		// Token: 0x04000D83 RID: 3459
		private bool _isPendingPartyCreation;

		// Token: 0x04000D84 RID: 3460
		private bool _isCaravan;

		// Token: 0x04000D85 RID: 3461
		private bool _isDisbanding;

		// Token: 0x04000D86 RID: 3462
		private bool _isInArmy;

		// Token: 0x04000D87 RID: 3463
		private bool _canUseActions;

		// Token: 0x04000D88 RID: 3464
		private bool _isChangeLeaderVisible;

		// Token: 0x04000D89 RID: 3465
		private bool _isChangeLeaderEnabled;

		// Token: 0x04000D8A RID: 3466
		private bool _isClanRoleSelectionHighlightEnabled;

		// Token: 0x04000D8B RID: 3467
		private bool _isRoleSelectionPopupVisible;

		// Token: 0x04000D8C RID: 3468
		private HintViewModel _leaderIsMovingToPartyHint;

		// Token: 0x04000D8D RID: 3469
		private HintViewModel _actionsDisabledHint;

		// Token: 0x04000D8E RID: 3470
		private CharacterViewModel _characterModel;

		// Token: 0x04000D8F RID: 3471
		private HintViewModel _autoRecruitmentHint;

		// Token: 0x04000D90 RID: 3472
		private HintViewModel _inArmyHint;

		// Token: 0x04000D91 RID: 3473
		private HintViewModel _changeLeaderHint;

		// Token: 0x04000D92 RID: 3474
		private BasicTooltipViewModel _infantryHint;

		// Token: 0x04000D93 RID: 3475
		private BasicTooltipViewModel _rangedHint;

		// Token: 0x04000D94 RID: 3476
		private BasicTooltipViewModel _cavalryHint;

		// Token: 0x04000D95 RID: 3477
		private BasicTooltipViewModel _horseArcherHint;

		// Token: 0x04000D96 RID: 3478
		private MBBindingList<ClanPartyMemberItemVM> _heroMembers;

		// Token: 0x04000D97 RID: 3479
		private MBBindingList<ClanRoleItemVM> _roles;
	}
}
