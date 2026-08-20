using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Helpers;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement.Armies;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement.Settlements
{
	// Token: 0x0200006D RID: 109
	public class KingdomSettlementItemVM : KingdomItemVM
	{
		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000813 RID: 2067 RVA: 0x000254FD File Offset: 0x000236FD
		// (set) Token: 0x06000814 RID: 2068 RVA: 0x00025505 File Offset: 0x00023705
		public int Garrison { get; private set; }

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000815 RID: 2069 RVA: 0x0002550E File Offset: 0x0002370E
		// (set) Token: 0x06000816 RID: 2070 RVA: 0x00025516 File Offset: 0x00023716
		public int Militia { get; private set; }

		// Token: 0x06000817 RID: 2071 RVA: 0x00025520 File Offset: 0x00023720
		public KingdomSettlementItemVM(Settlement settlement, Action<KingdomSettlementItemVM> onSelect)
		{
			this.Settlement = settlement;
			this._onSelect = onSelect;
			this.Name = settlement.Name.ToString();
			this.Villages = new MBBindingList<KingdomSettlementVillageItemVM>();
			SettlementComponent settlementComponent = settlement.SettlementComponent;
			this.SettlementImagePath = ((settlementComponent == null) ? "placeholder" : (settlementComponent.BackgroundMeshName + "_t"));
			this.ItemProperties = new MBBindingList<SelectableFiefItemPropertyVM>();
			this.ImageName = ((settlementComponent != null) ? settlementComponent.WaitMeshName : "");
			this.Owner = new HeroVM(settlement.OwnerClan.Leader, false);
			this.OwnerClanBanner = new BannerImageIdentifierVM(this.Settlement.OwnerClan.Banner, false);
			this.OwnerClanBanner_9 = new BannerImageIdentifierVM(this.Settlement.OwnerClan.Banner, true);
			Town town = settlement.Town;
			this.WallLevel = ((town == null) ? -1 : town.GetWallLevel());
			if (town != null)
			{
				this.Prosperity = MathF.Round(town.Prosperity);
				this.IconPath = town.BackgroundMeshName;
			}
			else if (settlement.IsCastle)
			{
				this.Prosperity = MathF.Round(settlement.Town.Prosperity);
				this.IconPath = "";
			}
			foreach (Village village in this.Settlement.BoundVillages)
			{
				this.Villages.Add(new KingdomSettlementVillageItemVM(village));
			}
			int defenders;
			if (!this.Settlement.IsFortification)
			{
				defenders = (int)this.Settlement.Militia;
			}
			else
			{
				MobileParty garrisonParty = this.Settlement.Town.GarrisonParty;
				defenders = ((garrisonParty != null) ? garrisonParty.Party.NumberOfAllMembers : 0);
			}
			this.Defenders = defenders;
			this.RefreshValues();
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x000256F8 File Offset: 0x000238F8
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Villages.ApplyActionOnAllItems(delegate(KingdomSettlementVillageItemVM x)
			{
				x.RefreshValues();
			});
			this.UpdateProperties();
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x00025730 File Offset: 0x00023930
		protected virtual void UpdateProperties()
		{
			this.ItemProperties.Clear();
			if (this.Settlement.Town != null)
			{
				BasicTooltipViewModel hint = new BasicTooltipViewModel(() => CampaignUIHelper.GetTownWallsTooltip(this.Settlement.Town));
				this.ItemProperties.Add(new SelectableFiefItemPropertyVM(GameTexts.FindText("str_walls", null).ToString(), this.Settlement.Town.GetWallLevel().ToString(), 0, SelectableItemPropertyVM.PropertyType.Wall, hint, false));
				BasicTooltipViewModel hint2 = new BasicTooltipViewModel(() => CampaignUIHelper.GetTownGarrisonTooltip(this.Settlement.Town));
				int changeAmount = (int)SettlementHelper.GetGarrisonChangeExplainedNumber(this.Settlement.Town).ResultNumber;
				Collection<SelectableFiefItemPropertyVM> itemProperties = this.ItemProperties;
				string name = GameTexts.FindText("str_garrison", null).ToString();
				MobileParty garrisonParty = this.Settlement.Town.GarrisonParty;
				itemProperties.Add(new SelectableFiefItemPropertyVM(name, ((garrisonParty != null) ? garrisonParty.Party.NumberOfAllMembers.ToString() : null) ?? "0", changeAmount, SelectableItemPropertyVM.PropertyType.Garrison, hint2, false));
			}
			int num = (int)this.Settlement.Militia;
			List<TooltipProperty> militiaHint = this.Settlement.IsVillage ? CampaignUIHelper.GetVillageMilitiaTooltip(this.Settlement.Village) : CampaignUIHelper.GetTownMilitiaTooltip(this.Settlement.Town);
			int changeAmount2 = (this.Settlement.Town != null) ? ((int)this.Settlement.Town.MilitiaChange) : ((int)this.Settlement.Village.MilitiaChange);
			this.ItemProperties.Add(new SelectableFiefItemPropertyVM(GameTexts.FindText("str_militia", null).ToString(), num.ToString(), changeAmount2, SelectableItemPropertyVM.PropertyType.Militia, new BasicTooltipViewModel(() => militiaHint), false));
			if (this.Settlement.Town != null)
			{
				BasicTooltipViewModel hint3 = new BasicTooltipViewModel(() => CampaignUIHelper.GetTownFoodTooltip(this.Settlement.Town));
				int changeAmount3 = (int)this.Settlement.Town.FoodChange;
				this.ItemProperties.Add(new SelectableFiefItemPropertyVM(GameTexts.FindText("str_food_stocks", null).ToString(), ((int)this.Settlement.Town.FoodStocks).ToString(), changeAmount3, SelectableItemPropertyVM.PropertyType.Food, hint3, false));
			}
			int changeAmount4 = (this.Settlement.Town != null) ? ((int)this.Settlement.Town.ProsperityChange) : ((int)this.Settlement.Village.HearthChange);
			if (this.Settlement.IsFortification)
			{
				BasicTooltipViewModel hint4;
				if (this.Settlement.Town != null)
				{
					hint4 = new BasicTooltipViewModel(() => CampaignUIHelper.GetTownProsperityTooltip(this.Settlement.Town));
				}
				else
				{
					hint4 = new BasicTooltipViewModel(() => CampaignUIHelper.GetVillageProsperityTooltip(this.Settlement.Village));
				}
				this.ItemProperties.Add(new SelectableFiefItemPropertyVM(GameTexts.FindText("str_prosperity", null).ToString(), string.Format("{0:0.#}", this.Settlement.Town.Prosperity), changeAmount4, SelectableItemPropertyVM.PropertyType.Prosperity, hint4, false));
			}
			if (this.Settlement.Town != null)
			{
				BasicTooltipViewModel hint5 = new BasicTooltipViewModel(() => CampaignUIHelper.GetTownLoyaltyTooltip(this.Settlement.Town));
				int changeAmount5 = (int)this.Settlement.Town.LoyaltyChange;
				bool isWarning = this.Settlement.IsTown && this.Settlement.Town.Loyalty < (float)Campaign.Current.Models.SettlementLoyaltyModel.RebelliousStateStartLoyaltyThreshold;
				this.ItemProperties.Add(new SelectableFiefItemPropertyVM(GameTexts.FindText("str_loyalty", null).ToString(), string.Format("{0:0.#}", this.Settlement.Town.Loyalty), changeAmount5, SelectableItemPropertyVM.PropertyType.Loyalty, hint5, isWarning));
				BasicTooltipViewModel hint6 = new BasicTooltipViewModel(() => CampaignUIHelper.GetTownSecurityTooltip(this.Settlement.Town));
				int changeAmount6 = (int)this.Settlement.Town.SecurityChange;
				this.ItemProperties.Add(new SelectableFiefItemPropertyVM(GameTexts.FindText("str_security", null).ToString(), string.Format("{0:0.#}", this.Settlement.Town.Security), changeAmount6, SelectableItemPropertyVM.PropertyType.Security, hint6, false));
			}
			if (this.Settlement.IsTown)
			{
				BasicTooltipViewModel hint7 = new BasicTooltipViewModel(() => CampaignUIHelper.GetTownPatrolTooltip(this.Settlement.Town));
				this.ItemProperties.Add(new SelectableFiefItemPropertyVM(GameTexts.FindText("str_patrol", null).ToString(), Campaign.Current.GetCampaignBehavior<IPatrolPartiesCampaignBehavior>().GetSettlementPatrolStatus(this.Settlement).ToString(), 0, SelectableItemPropertyVM.PropertyType.Patrol, hint7, false));
			}
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x00025B98 File Offset: 0x00023D98
		protected override void OnSelect()
		{
			base.OnSelect();
			this._onSelect(this);
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x00025BAC File Offset: 0x00023DAC
		private void ExecuteBeginHint()
		{
			InformationManager.ShowTooltip(typeof(Settlement), new object[]
			{
				this.Settlement,
				true
			});
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x00025BD5 File Offset: 0x00023DD5
		private void ExecuteEndHint()
		{
			MBInformationManager.HideInformations();
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x00025BDC File Offset: 0x00023DDC
		public void ExecuteLink()
		{
			if (this.Settlement != null)
			{
				Campaign.Current.EncyclopediaManager.GoToLink(this.Settlement.EncyclopediaLink);
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x0600081E RID: 2078 RVA: 0x00025C00 File Offset: 0x00023E00
		// (set) Token: 0x0600081F RID: 2079 RVA: 0x00025C08 File Offset: 0x00023E08
		[DataSourceProperty]
		public MBBindingList<SelectableFiefItemPropertyVM> ItemProperties
		{
			get
			{
				return this._itemProperties;
			}
			set
			{
				if (value != this._itemProperties)
				{
					this._itemProperties = value;
					base.OnPropertyChangedWithValue<MBBindingList<SelectableFiefItemPropertyVM>>(value, "ItemProperties");
				}
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000820 RID: 2080 RVA: 0x00025C26 File Offset: 0x00023E26
		// (set) Token: 0x06000821 RID: 2081 RVA: 0x00025C2E File Offset: 0x00023E2E
		[DataSourceProperty]
		public MBBindingList<KingdomSettlementVillageItemVM> Villages
		{
			get
			{
				return this._villages;
			}
			set
			{
				if (value != this._villages)
				{
					this._villages = value;
					base.OnPropertyChangedWithValue<MBBindingList<KingdomSettlementVillageItemVM>>(value, "Villages");
				}
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000822 RID: 2082 RVA: 0x00025C4C File Offset: 0x00023E4C
		// (set) Token: 0x06000823 RID: 2083 RVA: 0x00025C54 File Offset: 0x00023E54
		[DataSourceProperty]
		public string IconPath
		{
			get
			{
				return this._iconPath;
			}
			set
			{
				if (value != this._iconPath)
				{
					this._iconPath = value;
					base.OnPropertyChangedWithValue<string>(value, "IconPath");
				}
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000824 RID: 2084 RVA: 0x00025C77 File Offset: 0x00023E77
		// (set) Token: 0x06000825 RID: 2085 RVA: 0x00025C7F File Offset: 0x00023E7F
		[DataSourceProperty]
		public int Defenders
		{
			get
			{
				return this._defenders;
			}
			set
			{
				if (value != this._defenders)
				{
					this._defenders = value;
					base.OnPropertyChangedWithValue(value, "Defenders");
				}
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000826 RID: 2086 RVA: 0x00025C9D File Offset: 0x00023E9D
		// (set) Token: 0x06000827 RID: 2087 RVA: 0x00025CA5 File Offset: 0x00023EA5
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

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000828 RID: 2088 RVA: 0x00025CC8 File Offset: 0x00023EC8
		// (set) Token: 0x06000829 RID: 2089 RVA: 0x00025CD0 File Offset: 0x00023ED0
		[DataSourceProperty]
		public string ImageName
		{
			get
			{
				return this._imageName;
			}
			set
			{
				if (value != this._imageName)
				{
					this._imageName = value;
					base.OnPropertyChangedWithValue<string>(value, "ImageName");
				}
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x0600082A RID: 2090 RVA: 0x00025CF3 File Offset: 0x00023EF3
		// (set) Token: 0x0600082B RID: 2091 RVA: 0x00025CFB File Offset: 0x00023EFB
		[DataSourceProperty]
		public string SettlementImagePath
		{
			get
			{
				return this._settlementImagePath;
			}
			set
			{
				if (value != this._settlementImagePath)
				{
					this._settlementImagePath = value;
					base.OnPropertyChangedWithValue<string>(value, "SettlementImagePath");
				}
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x0600082C RID: 2092 RVA: 0x00025D1E File Offset: 0x00023F1E
		// (set) Token: 0x0600082D RID: 2093 RVA: 0x00025D26 File Offset: 0x00023F26
		[DataSourceProperty]
		public string GovernorName
		{
			get
			{
				return this._governorName;
			}
			set
			{
				if (value != this._governorName)
				{
					this._governorName = value;
					base.OnPropertyChangedWithValue<string>(value, "GovernorName");
				}
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x0600082E RID: 2094 RVA: 0x00025D49 File Offset: 0x00023F49
		// (set) Token: 0x0600082F RID: 2095 RVA: 0x00025D51 File Offset: 0x00023F51
		[DataSourceProperty]
		public BannerImageIdentifierVM OwnerClanBanner
		{
			get
			{
				return this._ownerClanBanner;
			}
			set
			{
				if (value != this._ownerClanBanner)
				{
					this._ownerClanBanner = value;
					base.OnPropertyChangedWithValue<BannerImageIdentifierVM>(value, "OwnerClanBanner");
				}
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000830 RID: 2096 RVA: 0x00025D6F File Offset: 0x00023F6F
		// (set) Token: 0x06000831 RID: 2097 RVA: 0x00025D77 File Offset: 0x00023F77
		[DataSourceProperty]
		public BannerImageIdentifierVM OwnerClanBanner_9
		{
			get
			{
				return this._ownerClanBanner_9;
			}
			set
			{
				if (value != this._ownerClanBanner_9)
				{
					this._ownerClanBanner_9 = value;
					base.OnPropertyChangedWithValue<BannerImageIdentifierVM>(value, "OwnerClanBanner_9");
				}
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000832 RID: 2098 RVA: 0x00025D95 File Offset: 0x00023F95
		// (set) Token: 0x06000833 RID: 2099 RVA: 0x00025D9D File Offset: 0x00023F9D
		[DataSourceProperty]
		public HeroVM Owner
		{
			get
			{
				return this._owner;
			}
			set
			{
				if (value != this._owner)
				{
					this._owner = value;
					base.OnPropertyChangedWithValue<HeroVM>(value, "Owner");
				}
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000834 RID: 2100 RVA: 0x00025DBB File Offset: 0x00023FBB
		// (set) Token: 0x06000835 RID: 2101 RVA: 0x00025DC3 File Offset: 0x00023FC3
		[DataSourceProperty]
		public int WallLevel
		{
			get
			{
				return this._wallLevel;
			}
			set
			{
				if (value != this._wallLevel)
				{
					this._wallLevel = value;
					base.OnPropertyChangedWithValue(value, "WallLevel");
				}
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000836 RID: 2102 RVA: 0x00025DE1 File Offset: 0x00023FE1
		// (set) Token: 0x06000837 RID: 2103 RVA: 0x00025DE9 File Offset: 0x00023FE9
		[DataSourceProperty]
		public int Prosperity
		{
			get
			{
				return this._prosperity;
			}
			set
			{
				if (value != this._prosperity)
				{
					this._prosperity = value;
					base.OnPropertyChangedWithValue(value, "Prosperity");
				}
			}
		}

		// Token: 0x04000372 RID: 882
		private readonly Action<KingdomSettlementItemVM> _onSelect;

		// Token: 0x04000373 RID: 883
		public readonly Settlement Settlement;

		// Token: 0x04000376 RID: 886
		private string _iconPath;

		// Token: 0x04000377 RID: 887
		private string _name;

		// Token: 0x04000378 RID: 888
		private string _imageName;

		// Token: 0x04000379 RID: 889
		private string _settlementImagePath;

		// Token: 0x0400037A RID: 890
		private string _governorName;

		// Token: 0x0400037B RID: 891
		private BannerImageIdentifierVM _ownerClanBanner;

		// Token: 0x0400037C RID: 892
		private BannerImageIdentifierVM _ownerClanBanner_9;

		// Token: 0x0400037D RID: 893
		private HeroVM _owner;

		// Token: 0x0400037E RID: 894
		private MBBindingList<SelectableFiefItemPropertyVM> _itemProperties;

		// Token: 0x0400037F RID: 895
		private MBBindingList<KingdomSettlementVillageItemVM> _villages;

		// Token: 0x04000380 RID: 896
		private int _wallLevel;

		// Token: 0x04000381 RID: 897
		private int _prosperity;

		// Token: 0x04000382 RID: 898
		private int _defenders;
	}
}
