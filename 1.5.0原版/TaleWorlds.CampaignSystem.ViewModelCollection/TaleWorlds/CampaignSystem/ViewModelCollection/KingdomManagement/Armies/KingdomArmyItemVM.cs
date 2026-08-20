using System;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement.Armies
{
	// Token: 0x0200008F RID: 143
	public class KingdomArmyItemVM : KingdomItemVM
	{
		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000BCD RID: 3021 RVA: 0x000318B5 File Offset: 0x0002FAB5
		// (set) Token: 0x06000BCE RID: 3022 RVA: 0x000318BD File Offset: 0x0002FABD
		public float DistanceToMainParty { get; set; }

		// Token: 0x06000BCF RID: 3023 RVA: 0x000318C8 File Offset: 0x0002FAC8
		public KingdomArmyItemVM(Army army, Action<KingdomArmyItemVM> onSelect)
		{
			this.Army = army;
			this._onSelect = onSelect;
			this._viewDataTracker = Campaign.Current.GetCampaignBehavior<IViewDataTracker>();
			CampaignUIHelper.GetCharacterCode(army.ArmyOwner.CharacterObject, false);
			this.Leader = new HeroVM(this.Army.LeaderParty.LeaderHero, false);
			this.LordCount = army.Parties.Count;
			this.Strength = army.Parties.Sum((MobileParty p) => p.Party.NumberOfAllMembers);
			this.Location = CampaignUIHelper.GetPartyLocationText(army.LeaderParty);
			this.Behavior = army.GetLongTermBehaviorText(true).ToString();
			this.UpdateIsNew();
			this.Cohesion = (int)this.Army.Cohesion;
			this.Parties = new MBBindingList<KingdomArmyPartyItemVM>();
			foreach (MobileParty party in this.Army.Parties)
			{
				this.Parties.Add(new KingdomArmyPartyItemVM(party));
			}
			this.DistanceToMainParty = DistanceHelper.FindClosestDistanceFromMobilePartyToMobileParty(army.LeaderParty, MobileParty.MainParty, army.LeaderParty.NavigationCapability);
			this.IsMainArmy = (army.LeaderParty == MobileParty.MainParty);
			this.RefreshValues();
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x00031A40 File Offset: 0x0002FC40
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.ArmyName = this.Army.Name.ToString();
			GameTexts.SetVariable("STR1", GameTexts.FindText("str_cohesion", null));
			GameTexts.SetVariable("STR2", this.Cohesion.ToString());
			this.CohesionLabel = GameTexts.FindText("str_STR1_space_STR2", null).ToString();
			GameTexts.SetVariable("LEFT", GameTexts.FindText("str_men_count", null));
			GameTexts.SetVariable("RIGHT", this.Strength.ToString());
			this.StrengthLabel = GameTexts.FindText("str_LEFT_colon_RIGHT_wSpaceAfterColon", null).ToString();
			this.ShipCount = this.Army.Parties.Sum(delegate(MobileParty p)
			{
				MBReadOnlyList<Ship> ships = p.Ships;
				if (ships == null)
				{
					return 0;
				}
				return ships.Count;
			});
			this.ShipCountLabel = GameTexts.FindText("str_LEFT_colon_RIGHT_wSpaceAfterColon", null).SetTextVariable("LEFT", new TextObject("{=7Q8ufo5X}Ships", null)).SetTextVariable("RIGHT", this.ShipCount).ToString();
			this.Parties.ApplyActionOnAllItems(delegate(KingdomArmyPartyItemVM x)
			{
				x.RefreshValues();
			});
		}

		// Token: 0x06000BD1 RID: 3025 RVA: 0x00031B89 File Offset: 0x0002FD89
		protected override void OnSelect()
		{
			base.OnSelect();
			this._onSelect(this);
			this.ExecuteResetNew();
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x00031BA3 File Offset: 0x0002FDA3
		private void ExecuteResetNew()
		{
			if (base.IsNew)
			{
				this._viewDataTracker.OnArmyExamined(this.Army);
				this.UpdateIsNew();
			}
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x00031BC4 File Offset: 0x0002FDC4
		private void UpdateIsNew()
		{
			base.IsNew = this._viewDataTracker.UnExaminedArmies.Any((Army a) => a == this.Army);
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x00031BE8 File Offset: 0x0002FDE8
		protected void ExecuteLink(string link)
		{
			Campaign.Current.EncyclopediaManager.GoToLink(link);
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000BD5 RID: 3029 RVA: 0x00031BFA File Offset: 0x0002FDFA
		// (set) Token: 0x06000BD6 RID: 3030 RVA: 0x00031C02 File Offset: 0x0002FE02
		[DataSourceProperty]
		public MBBindingList<KingdomArmyPartyItemVM> Parties
		{
			get
			{
				return this._parties;
			}
			set
			{
				if (value != this._parties)
				{
					this._parties = value;
					base.OnPropertyChangedWithValue<MBBindingList<KingdomArmyPartyItemVM>>(value, "Parties");
				}
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000BD7 RID: 3031 RVA: 0x00031C20 File Offset: 0x0002FE20
		// (set) Token: 0x06000BD8 RID: 3032 RVA: 0x00031C28 File Offset: 0x0002FE28
		[DataSourceProperty]
		public HeroVM Leader
		{
			get
			{
				return this._leader;
			}
			set
			{
				if (value != this._leader)
				{
					this._leader = value;
					base.OnPropertyChanged("Visual");
				}
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000BD9 RID: 3033 RVA: 0x00031C45 File Offset: 0x0002FE45
		// (set) Token: 0x06000BDA RID: 3034 RVA: 0x00031C4D File Offset: 0x0002FE4D
		[DataSourceProperty]
		public string ArmyName
		{
			get
			{
				return this._armyName;
			}
			set
			{
				if (value != this._armyName)
				{
					this._armyName = value;
					base.OnPropertyChangedWithValue<string>(value, "ArmyName");
				}
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000BDB RID: 3035 RVA: 0x00031C70 File Offset: 0x0002FE70
		// (set) Token: 0x06000BDC RID: 3036 RVA: 0x00031C78 File Offset: 0x0002FE78
		[DataSourceProperty]
		public int Cohesion
		{
			get
			{
				return this._cohesion;
			}
			set
			{
				if (value != this._cohesion)
				{
					this._cohesion = value;
					base.OnPropertyChangedWithValue(value, "Cohesion");
				}
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000BDD RID: 3037 RVA: 0x00031C96 File Offset: 0x0002FE96
		// (set) Token: 0x06000BDE RID: 3038 RVA: 0x00031C9E File Offset: 0x0002FE9E
		[DataSourceProperty]
		public string CohesionLabel
		{
			get
			{
				return this._cohesionLabel;
			}
			set
			{
				if (value != this._cohesionLabel)
				{
					this._cohesionLabel = value;
					base.OnPropertyChangedWithValue<string>(value, "CohesionLabel");
				}
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000BDF RID: 3039 RVA: 0x00031CC1 File Offset: 0x0002FEC1
		// (set) Token: 0x06000BE0 RID: 3040 RVA: 0x00031CC9 File Offset: 0x0002FEC9
		[DataSourceProperty]
		public int LordCount
		{
			get
			{
				return this._lordCount;
			}
			set
			{
				if (value != this._lordCount)
				{
					this._lordCount = value;
					base.OnPropertyChangedWithValue(value, "LordCount");
				}
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06000BE1 RID: 3041 RVA: 0x00031CE7 File Offset: 0x0002FEE7
		// (set) Token: 0x06000BE2 RID: 3042 RVA: 0x00031CEF File Offset: 0x0002FEEF
		[DataSourceProperty]
		public int Strength
		{
			get
			{
				return this._strength;
			}
			set
			{
				if (value != this._strength)
				{
					this._strength = value;
					base.OnPropertyChangedWithValue(value, "Strength");
				}
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06000BE3 RID: 3043 RVA: 0x00031D0D File Offset: 0x0002FF0D
		// (set) Token: 0x06000BE4 RID: 3044 RVA: 0x00031D15 File Offset: 0x0002FF15
		[DataSourceProperty]
		public string StrengthLabel
		{
			get
			{
				return this._strengthLabel;
			}
			set
			{
				if (value != this._strengthLabel)
				{
					this._strengthLabel = value;
					base.OnPropertyChangedWithValue<string>(value, "StrengthLabel");
				}
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06000BE5 RID: 3045 RVA: 0x00031D38 File Offset: 0x0002FF38
		// (set) Token: 0x06000BE6 RID: 3046 RVA: 0x00031D40 File Offset: 0x0002FF40
		[DataSourceProperty]
		public int ShipCount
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

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06000BE7 RID: 3047 RVA: 0x00031D5E File Offset: 0x0002FF5E
		// (set) Token: 0x06000BE8 RID: 3048 RVA: 0x00031D66 File Offset: 0x0002FF66
		[DataSourceProperty]
		public string ShipCountLabel
		{
			get
			{
				return this._shipCountLabel;
			}
			set
			{
				if (value != this._shipCountLabel)
				{
					this._shipCountLabel = value;
					base.OnPropertyChangedWithValue<string>(value, "ShipCountLabel");
				}
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06000BE9 RID: 3049 RVA: 0x00031D89 File Offset: 0x0002FF89
		// (set) Token: 0x06000BEA RID: 3050 RVA: 0x00031D91 File Offset: 0x0002FF91
		[DataSourceProperty]
		public string Location
		{
			get
			{
				return this._location;
			}
			set
			{
				if (value != this._location)
				{
					this._location = value;
					base.OnPropertyChangedWithValue<string>(value, "Location");
				}
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000BEB RID: 3051 RVA: 0x00031DB4 File Offset: 0x0002FFB4
		// (set) Token: 0x06000BEC RID: 3052 RVA: 0x00031DBC File Offset: 0x0002FFBC
		[DataSourceProperty]
		public string Behavior
		{
			get
			{
				return this._behavior;
			}
			set
			{
				if (value != this._behavior)
				{
					this._behavior = value;
					base.OnPropertyChanged("Objective");
				}
			}
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000BED RID: 3053 RVA: 0x00031DDE File Offset: 0x0002FFDE
		// (set) Token: 0x06000BEE RID: 3054 RVA: 0x00031DE6 File Offset: 0x0002FFE6
		[DataSourceProperty]
		public bool IsMainArmy
		{
			get
			{
				return this._isMainArmy;
			}
			set
			{
				if (value != this._isMainArmy)
				{
					this._isMainArmy = value;
					base.OnPropertyChangedWithValue(value, "IsMainArmy");
				}
			}
		}

		// Token: 0x04000537 RID: 1335
		public readonly Army Army;

		// Token: 0x04000539 RID: 1337
		private readonly Action<KingdomArmyItemVM> _onSelect;

		// Token: 0x0400053A RID: 1338
		private readonly IViewDataTracker _viewDataTracker;

		// Token: 0x0400053B RID: 1339
		private HeroVM _leader;

		// Token: 0x0400053C RID: 1340
		private MBBindingList<KingdomArmyPartyItemVM> _parties;

		// Token: 0x0400053D RID: 1341
		private string _armyName;

		// Token: 0x0400053E RID: 1342
		private int _strength;

		// Token: 0x0400053F RID: 1343
		private int _cohesion;

		// Token: 0x04000540 RID: 1344
		private string _strengthLabel;

		// Token: 0x04000541 RID: 1345
		private string _shipCountLabel;

		// Token: 0x04000542 RID: 1346
		private int _shipCount;

		// Token: 0x04000543 RID: 1347
		private int _lordCount;

		// Token: 0x04000544 RID: 1348
		private string _location;

		// Token: 0x04000545 RID: 1349
		private string _behavior;

		// Token: 0x04000546 RID: 1350
		private string _cohesionLabel;

		// Token: 0x04000547 RID: 1351
		private bool _isMainArmy;
	}
}
