using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.Election;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Library.EventSystem;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement.Decisions
{
	// Token: 0x0200007B RID: 123
	public class DecisionOptionVM : ViewModel
	{
		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x060009A1 RID: 2465 RVA: 0x0002AB0E File Offset: 0x00028D0E
		// (set) Token: 0x060009A2 RID: 2466 RVA: 0x0002AB16 File Offset: 0x00028D16
		public DecisionOutcome Option { get; private set; }

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x060009A3 RID: 2467 RVA: 0x0002AB1F File Offset: 0x00028D1F
		// (set) Token: 0x060009A4 RID: 2468 RVA: 0x0002AB27 File Offset: 0x00028D27
		public KingdomDecision Decision { get; private set; }

		// Token: 0x060009A5 RID: 2469 RVA: 0x0002AB30 File Offset: 0x00028D30
		public DecisionOptionVM(DecisionOutcome option, KingdomDecision decision, KingdomElection kingdomDecisionMaker, Action<DecisionOptionVM> onSelect, Action<DecisionOptionVM> onSupportStrengthChange)
		{
			this._onSelect = onSelect;
			this._onSupportStrengthChange = onSupportStrengthChange;
			this._kingdomDecisionMaker = kingdomDecisionMaker;
			this.Decision = decision;
			this.CurrentSupportWeight = Supporter.SupportWeights.Choose;
			this.OptionHint = new HintViewModel();
			this.IsPlayerSupporter = !this._kingdomDecisionMaker.IsPlayerChooser;
			this.SupportersOfThisOption = new MBBindingList<DecisionSupporterVM>();
			this.Option = option;
			if (option != null)
			{
				Clan sponsorClan = option.SponsorClan;
				if (((sponsorClan != null) ? sponsorClan.Leader : null) != null)
				{
					this.Sponsor = new HeroVM(option.SponsorClan.Leader, false);
				}
				List<Supporter> supporterList = option.SupporterList;
				if (supporterList != null && supporterList.Count > 0)
				{
					foreach (Supporter supporter in option.SupporterList)
					{
						if (supporter.SupportWeight > Supporter.SupportWeights.StayNeutral)
						{
							if (supporter.Clan != option.SponsorClan)
							{
								this.SupportersOfThisOption.Add(new DecisionSupporterVM(supporter.Name, supporter.ImagePath, supporter.Clan, supporter.SupportWeight));
							}
							else
							{
								this.SponsorWeightImagePath = DecisionSupporterVM.GetSupporterWeightImagePath(supporter.SupportWeight);
							}
						}
					}
				}
				this.IsOptionForAbstain = false;
			}
			else
			{
				this.IsOptionForAbstain = true;
			}
			this.RefreshValues();
			this.RefreshSupportOptionEnabled();
			this.RefreshCanChooseOption();
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x0002ACA8 File Offset: 0x00028EA8
		public override void RefreshValues()
		{
			base.RefreshValues();
			if (this.Option != null)
			{
				this.Name = this.Option.GetDecisionTitle().ToString();
				this.Description = this.Option.GetDecisionDescription().ToString();
			}
			else
			{
				this.Name = GameTexts.FindText("str_abstain", null).ToString();
				this.Description = GameTexts.FindText(this.IsPlayerSupporter ? "str_kingdom_decision_abstain_desc" : "str_kingdom_decision_ruler_abstain_desc", null).ToString();
			}
			MBBindingList<DecisionSupporterVM> supportersOfThisOption = this.SupportersOfThisOption;
			if (supportersOfThisOption == null)
			{
				return;
			}
			supportersOfThisOption.ApplyActionOnAllItems(delegate(DecisionSupporterVM x)
			{
				x.RefreshValues();
			});
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x0002AD5C File Offset: 0x00028F5C
		private void ExecuteShowSupporterTooltip()
		{
			DecisionOutcome option = this.Option;
			if (option != null && option.SupporterList.Count > 0)
			{
				List<TooltipProperty> list = new List<TooltipProperty>();
				this._kingdomDecisionMaker.DetermineOfficialSupport();
				foreach (Supporter supporter in this.Option.SupporterList)
				{
					if (supporter.SupportWeight > Supporter.SupportWeights.StayNeutral && !supporter.IsPlayer)
					{
						int influenceCost = this.Decision.GetInfluenceCost(this.Option, supporter.Clan, supporter.SupportWeight);
						GameTexts.SetVariable("AMOUNT", influenceCost);
						GameTexts.SetVariable("INFLUENCE_ICON", "{=!}<img src=\"General\\Icons\\Influence@2x\" extend=\"5\">");
						list.Add(new TooltipProperty(supporter.Name.ToString(), GameTexts.FindText("str_amount_with_influence_icon", null).ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None));
					}
				}
				InformationManager.ShowTooltip(typeof(List<TooltipProperty>), new object[]
				{
					list
				});
			}
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x0002AE6C File Offset: 0x0002906C
		private void ExecuteHideSupporterTooltip()
		{
			MBInformationManager.HideInformations();
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x0002AE74 File Offset: 0x00029074
		private void RefreshSupportOptionEnabled()
		{
			int influenceCostOfOutcome = this._kingdomDecisionMaker.GetInfluenceCostOfOutcome(this.Option, Clan.PlayerClan, Supporter.SupportWeights.SlightlyFavor);
			int influenceCostOfOutcome2 = this._kingdomDecisionMaker.GetInfluenceCostOfOutcome(this.Option, Clan.PlayerClan, Supporter.SupportWeights.StronglyFavor);
			int influenceCostOfOutcome3 = this._kingdomDecisionMaker.GetInfluenceCostOfOutcome(this.Option, Clan.PlayerClan, Supporter.SupportWeights.FullyPush);
			this.SupportOption1Text = influenceCostOfOutcome.ToString();
			this.SupportOption2Text = influenceCostOfOutcome2.ToString();
			this.SupportOption3Text = influenceCostOfOutcome3.ToString();
			this.IsSupportOption1Enabled = ((float)influenceCostOfOutcome <= Clan.PlayerClan.Influence && !this.IsOptionForAbstain);
			this.IsSupportOption2Enabled = ((float)influenceCostOfOutcome2 <= Clan.PlayerClan.Influence && !this.IsOptionForAbstain);
			this.IsSupportOption3Enabled = ((float)influenceCostOfOutcome3 <= Clan.PlayerClan.Influence && !this.IsOptionForAbstain);
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x0002AF50 File Offset: 0x00029150
		private void OnSupportStrengthChange(int index)
		{
			if (!this.IsOptionForAbstain)
			{
				switch (index)
				{
				case 0:
					this.CurrentSupportWeight = Supporter.SupportWeights.SlightlyFavor;
					break;
				case 1:
					this.CurrentSupportWeight = Supporter.SupportWeights.StronglyFavor;
					break;
				case 2:
					this.CurrentSupportWeight = Supporter.SupportWeights.FullyPush;
					break;
				}
				this._kingdomDecisionMaker.OnPlayerSupport((!this.IsOptionForAbstain) ? this.Option : null, this.CurrentSupportWeight);
				this._onSupportStrengthChange(this);
			}
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x0002AFC0 File Offset: 0x000291C0
		public void AfterKingChooseOutcome()
		{
			this._hasKingChoosen = true;
			this.RefreshCanChooseOption();
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x0002AFD0 File Offset: 0x000291D0
		private void RefreshCanChooseOption()
		{
			if (this._hasKingChoosen)
			{
				this.CanBeChosen = false;
				return;
			}
			if (this.IsOptionForAbstain)
			{
				this.CanBeChosen = true;
				return;
			}
			if (this.IsPlayerSupporter)
			{
				this.CanBeChosen = ((float)this._kingdomDecisionMaker.GetInfluenceCostOfOutcome(this.Option, Clan.PlayerClan, Supporter.SupportWeights.SlightlyFavor) <= Clan.PlayerClan.Influence);
			}
			else
			{
				int influenceCostOfOutcome = this._kingdomDecisionMaker.GetInfluenceCostOfOutcome(this.Option, Clan.PlayerClan, Supporter.SupportWeights.Choose);
				this.CanBeChosen = ((float)influenceCostOfOutcome <= Clan.PlayerClan.Influence || influenceCostOfOutcome == 0);
			}
			this.OptionHint.HintText = (this.CanBeChosen ? TextObject.GetEmpty() : new TextObject("{=Xmw93W6a}Not Enough Influence", null));
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x0002B08C File Offset: 0x0002928C
		private void ExecuteSelection()
		{
			this._onSelect(this);
			Game game = Game.Current;
			if (game == null)
			{
				return;
			}
			EventManager eventManager = game.EventManager;
			if (eventManager == null)
			{
				return;
			}
			eventManager.TriggerEvent<PlayerSelectedAKingdomDecisionOptionEvent>(new PlayerSelectedAKingdomDecisionOptionEvent(this.Option));
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x060009AE RID: 2478 RVA: 0x0002B0BE File Offset: 0x000292BE
		// (set) Token: 0x060009AF RID: 2479 RVA: 0x0002B0C6 File Offset: 0x000292C6
		[DataSourceProperty]
		public HintViewModel OptionHint
		{
			get
			{
				return this._optionHint;
			}
			set
			{
				if (value != this._optionHint)
				{
					this._optionHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "OptionHint");
				}
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x060009B0 RID: 2480 RVA: 0x0002B0E4 File Offset: 0x000292E4
		// (set) Token: 0x060009B1 RID: 2481 RVA: 0x0002B0EC File Offset: 0x000292EC
		[DataSourceProperty]
		public MBBindingList<DecisionSupporterVM> SupportersOfThisOption
		{
			get
			{
				return this._supportersOfThisOption;
			}
			set
			{
				if (value != this._supportersOfThisOption)
				{
					this._supportersOfThisOption = value;
					base.OnPropertyChangedWithValue<MBBindingList<DecisionSupporterVM>>(value, "SupportersOfThisOption");
				}
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x060009B2 RID: 2482 RVA: 0x0002B10A File Offset: 0x0002930A
		// (set) Token: 0x060009B3 RID: 2483 RVA: 0x0002B112 File Offset: 0x00029312
		[DataSourceProperty]
		public HeroVM Sponsor
		{
			get
			{
				return this._sponsor;
			}
			set
			{
				if (value != this._sponsor)
				{
					this._sponsor = value;
					base.OnPropertyChangedWithValue<HeroVM>(value, "Sponsor");
				}
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x060009B4 RID: 2484 RVA: 0x0002B130 File Offset: 0x00029330
		// (set) Token: 0x060009B5 RID: 2485 RVA: 0x0002B138 File Offset: 0x00029338
		[DataSourceProperty]
		public string Name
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

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x060009B6 RID: 2486 RVA: 0x0002B15B File Offset: 0x0002935B
		// (set) Token: 0x060009B7 RID: 2487 RVA: 0x0002B163 File Offset: 0x00029363
		[DataSourceProperty]
		public string SponsorWeightImagePath
		{
			get
			{
				return this._sponsorWeightImagePath;
			}
			set
			{
				if (value != this._sponsorWeightImagePath)
				{
					this._sponsorWeightImagePath = value;
					base.OnPropertyChangedWithValue<string>(value, "SponsorWeightImagePath");
				}
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x060009B8 RID: 2488 RVA: 0x0002B186 File Offset: 0x00029386
		// (set) Token: 0x060009B9 RID: 2489 RVA: 0x0002B18E File Offset: 0x0002938E
		[DataSourceProperty]
		public bool CanBeChosen
		{
			get
			{
				return this._canBeChosen;
			}
			set
			{
				if (value != this._canBeChosen)
				{
					this._canBeChosen = value;
					base.OnPropertyChangedWithValue(value, "CanBeChosen");
				}
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x060009BA RID: 2490 RVA: 0x0002B1AC File Offset: 0x000293AC
		// (set) Token: 0x060009BB RID: 2491 RVA: 0x0002B1B4 File Offset: 0x000293B4
		[DataSourceProperty]
		public bool IsKingsOutcome
		{
			get
			{
				return this._isKingsOutcome;
			}
			set
			{
				if (value != this._isKingsOutcome)
				{
					this._isKingsOutcome = value;
					base.OnPropertyChangedWithValue(value, "IsKingsOutcome");
				}
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x060009BC RID: 2492 RVA: 0x0002B1D2 File Offset: 0x000293D2
		// (set) Token: 0x060009BD RID: 2493 RVA: 0x0002B1DA File Offset: 0x000293DA
		[DataSourceProperty]
		public bool IsPlayerSupporter
		{
			get
			{
				return this._isPlayerSupporter;
			}
			set
			{
				if (value != this._isPlayerSupporter)
				{
					this._isPlayerSupporter = value;
					base.OnPropertyChangedWithValue(value, "IsPlayerSupporter");
				}
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x0002B1F8 File Offset: 0x000293F8
		// (set) Token: 0x060009BF RID: 2495 RVA: 0x0002B200 File Offset: 0x00029400
		[DataSourceProperty]
		public bool IsHighlightEnabled
		{
			get
			{
				return this._isHighlightEnabled;
			}
			set
			{
				if (value != this._isHighlightEnabled)
				{
					this._isHighlightEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsHighlightEnabled");
				}
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x060009C0 RID: 2496 RVA: 0x0002B21E File Offset: 0x0002941E
		// (set) Token: 0x060009C1 RID: 2497 RVA: 0x0002B226 File Offset: 0x00029426
		[DataSourceProperty]
		public int WinPercentage
		{
			get
			{
				return this._winPercentage;
			}
			set
			{
				if (value != this._winPercentage)
				{
					this._winPercentage = value;
					base.OnPropertyChangedWithValue(value, "WinPercentage");
					GameTexts.SetVariable("NUMBER", value);
					this.WinPercentageStr = GameTexts.FindText("str_NUMBER_percent", null).ToString();
				}
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x060009C2 RID: 2498 RVA: 0x0002B265 File Offset: 0x00029465
		// (set) Token: 0x060009C3 RID: 2499 RVA: 0x0002B26D File Offset: 0x0002946D
		[DataSourceProperty]
		public string WinPercentageStr
		{
			get
			{
				return this._winPercentageStr;
			}
			set
			{
				if (value != this._winPercentageStr)
				{
					this._winPercentageStr = value;
					base.OnPropertyChangedWithValue<string>(value, "WinPercentageStr");
				}
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x060009C4 RID: 2500 RVA: 0x0002B290 File Offset: 0x00029490
		// (set) Token: 0x060009C5 RID: 2501 RVA: 0x0002B298 File Offset: 0x00029498
		[DataSourceProperty]
		public string Description
		{
			get
			{
				return this._description;
			}
			set
			{
				if (value != this._description)
				{
					this._description = value;
					base.OnPropertyChangedWithValue<string>(value, "Description");
				}
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x060009C6 RID: 2502 RVA: 0x0002B2BB File Offset: 0x000294BB
		// (set) Token: 0x060009C7 RID: 2503 RVA: 0x0002B2C3 File Offset: 0x000294C3
		[DataSourceProperty]
		public int InitialPercentage
		{
			get
			{
				return this._initialPercentage;
			}
			set
			{
				if (value != this._initialPercentage)
				{
					this._initialPercentage = value;
					base.OnPropertyChangedWithValue(value, "InitialPercentage");
				}
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x060009C8 RID: 2504 RVA: 0x0002B2E1 File Offset: 0x000294E1
		// (set) Token: 0x060009C9 RID: 2505 RVA: 0x0002B2E9 File Offset: 0x000294E9
		[DataSourceProperty]
		public int InfluenceCost
		{
			get
			{
				return this._influenceCost;
			}
			set
			{
				if (value != this._influenceCost)
				{
					this._influenceCost = value;
					base.OnPropertyChangedWithValue(value, "InfluenceCost");
				}
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x060009CA RID: 2506 RVA: 0x0002B307 File Offset: 0x00029507
		// (set) Token: 0x060009CB RID: 2507 RVA: 0x0002B30F File Offset: 0x0002950F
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

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x060009CC RID: 2508 RVA: 0x0002B32D File Offset: 0x0002952D
		// (set) Token: 0x060009CD RID: 2509 RVA: 0x0002B335 File Offset: 0x00029535
		[DataSourceProperty]
		public bool IsOptionForAbstain
		{
			get
			{
				return this._isOptionForAbstain;
			}
			set
			{
				if (value != this._isOptionForAbstain)
				{
					this._isOptionForAbstain = value;
					base.OnPropertyChangedWithValue(value, "IsOptionForAbstain");
				}
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x060009CE RID: 2510 RVA: 0x0002B353 File Offset: 0x00029553
		// (set) Token: 0x060009CF RID: 2511 RVA: 0x0002B35B File Offset: 0x0002955B
		[DataSourceProperty]
		public Supporter.SupportWeights CurrentSupportWeight
		{
			get
			{
				return this._currentSupportWeight;
			}
			set
			{
				if (value != this._currentSupportWeight)
				{
					this._currentSupportWeight = value;
					base.OnPropertyChanged("CurrentSupportWeight");
					this.CurrentSupportWeightIndex = (int)value;
				}
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x060009D0 RID: 2512 RVA: 0x0002B37F File Offset: 0x0002957F
		// (set) Token: 0x060009D1 RID: 2513 RVA: 0x0002B387 File Offset: 0x00029587
		[DataSourceProperty]
		public int CurrentSupportWeightIndex
		{
			get
			{
				return this._currentSupportWeightIndex;
			}
			set
			{
				if (value != this._currentSupportWeightIndex)
				{
					this._currentSupportWeightIndex = value;
					base.OnPropertyChangedWithValue(value, "CurrentSupportWeightIndex");
				}
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x060009D2 RID: 2514 RVA: 0x0002B3A5 File Offset: 0x000295A5
		// (set) Token: 0x060009D3 RID: 2515 RVA: 0x0002B3AD File Offset: 0x000295AD
		[DataSourceProperty]
		public string SupportOption1Text
		{
			get
			{
				return this._supportOption1Text;
			}
			set
			{
				if (value != this._supportOption1Text)
				{
					this._supportOption1Text = value;
					base.OnPropertyChangedWithValue<string>(value, "SupportOption1Text");
				}
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x060009D4 RID: 2516 RVA: 0x0002B3D0 File Offset: 0x000295D0
		// (set) Token: 0x060009D5 RID: 2517 RVA: 0x0002B3D8 File Offset: 0x000295D8
		[DataSourceProperty]
		public string SupportOption2Text
		{
			get
			{
				return this._supportOption2Text;
			}
			set
			{
				if (value != this._supportOption2Text)
				{
					this._supportOption2Text = value;
					base.OnPropertyChangedWithValue<string>(value, "SupportOption2Text");
				}
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x060009D6 RID: 2518 RVA: 0x0002B3FB File Offset: 0x000295FB
		// (set) Token: 0x060009D7 RID: 2519 RVA: 0x0002B403 File Offset: 0x00029603
		[DataSourceProperty]
		public string SupportOption3Text
		{
			get
			{
				return this._supportOption3Text;
			}
			set
			{
				if (value != this._supportOption3Text)
				{
					this._supportOption3Text = value;
					base.OnPropertyChangedWithValue<string>(value, "SupportOption3Text");
				}
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x060009D8 RID: 2520 RVA: 0x0002B426 File Offset: 0x00029626
		// (set) Token: 0x060009D9 RID: 2521 RVA: 0x0002B42E File Offset: 0x0002962E
		[DataSourceProperty]
		public bool IsSupportOption1Enabled
		{
			get
			{
				return this._isSupportOption1Enabled;
			}
			set
			{
				if (value != this._isSupportOption1Enabled)
				{
					this._isSupportOption1Enabled = value;
					base.OnPropertyChangedWithValue(value, "IsSupportOption1Enabled");
				}
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x060009DA RID: 2522 RVA: 0x0002B44C File Offset: 0x0002964C
		// (set) Token: 0x060009DB RID: 2523 RVA: 0x0002B454 File Offset: 0x00029654
		[DataSourceProperty]
		public bool IsSupportOption2Enabled
		{
			get
			{
				return this._isSupportOption2Enabled;
			}
			set
			{
				if (value != this._isSupportOption2Enabled)
				{
					this._isSupportOption2Enabled = value;
					base.OnPropertyChangedWithValue(value, "IsSupportOption2Enabled");
				}
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x060009DC RID: 2524 RVA: 0x0002B472 File Offset: 0x00029672
		// (set) Token: 0x060009DD RID: 2525 RVA: 0x0002B47A File Offset: 0x0002967A
		[DataSourceProperty]
		public bool IsSupportOption3Enabled
		{
			get
			{
				return this._isSupportOption3Enabled;
			}
			set
			{
				if (value != this._isSupportOption3Enabled)
				{
					this._isSupportOption3Enabled = value;
					base.OnPropertyChangedWithValue(value, "IsSupportOption3Enabled");
				}
			}
		}

		// Token: 0x0400043B RID: 1083
		private readonly Action<DecisionOptionVM> _onSelect;

		// Token: 0x0400043C RID: 1084
		private readonly Action<DecisionOptionVM> _onSupportStrengthChange;

		// Token: 0x0400043D RID: 1085
		private readonly KingdomElection _kingdomDecisionMaker;

		// Token: 0x0400043E RID: 1086
		private bool _hasKingChoosen;

		// Token: 0x0400043F RID: 1087
		private MBBindingList<DecisionSupporterVM> _supportersOfThisOption;

		// Token: 0x04000440 RID: 1088
		private HeroVM _sponsor;

		// Token: 0x04000441 RID: 1089
		private bool _isOptionForAbstain;

		// Token: 0x04000442 RID: 1090
		private bool _isPlayerSupporter;

		// Token: 0x04000443 RID: 1091
		private bool _isSelected;

		// Token: 0x04000444 RID: 1092
		private bool _canBeChosen;

		// Token: 0x04000445 RID: 1093
		private bool _isKingsOutcome;

		// Token: 0x04000446 RID: 1094
		private bool _isHighlightEnabled;

		// Token: 0x04000447 RID: 1095
		private int _winPercentage = -1;

		// Token: 0x04000448 RID: 1096
		private int _influenceCost;

		// Token: 0x04000449 RID: 1097
		private int _initialPercentage = -99;

		// Token: 0x0400044A RID: 1098
		private int _currentSupportWeightIndex;

		// Token: 0x0400044B RID: 1099
		private string _name;

		// Token: 0x0400044C RID: 1100
		private string _description;

		// Token: 0x0400044D RID: 1101
		private string _winPercentageStr;

		// Token: 0x0400044E RID: 1102
		private string _sponsorWeightImagePath;

		// Token: 0x0400044F RID: 1103
		private Supporter.SupportWeights _currentSupportWeight;

		// Token: 0x04000450 RID: 1104
		private string _supportOption1Text;

		// Token: 0x04000451 RID: 1105
		private bool _isSupportOption1Enabled;

		// Token: 0x04000452 RID: 1106
		private string _supportOption2Text;

		// Token: 0x04000453 RID: 1107
		private bool _isSupportOption2Enabled;

		// Token: 0x04000454 RID: 1108
		private string _supportOption3Text;

		// Token: 0x04000455 RID: 1109
		private bool _isSupportOption3Enabled;

		// Token: 0x04000456 RID: 1110
		private HintViewModel _optionHint;
	}
}
