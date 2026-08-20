using System;
using Helpers;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.CampaignSystem.ViewModelCollection.Input;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.ArmyManagement
{
	// Token: 0x02000162 RID: 354
	public class ArmyManagementItemVM : ViewModel
	{
		// Token: 0x17000BC7 RID: 3015
		// (get) Token: 0x06002242 RID: 8770 RVA: 0x0007A387 File Offset: 0x00078587
		public float DistInTime { get; }

		// Token: 0x17000BC8 RID: 3016
		// (get) Token: 0x06002243 RID: 8771 RVA: 0x0007A38F File Offset: 0x0007858F
		public float _distance { get; }

		// Token: 0x17000BC9 RID: 3017
		// (get) Token: 0x06002244 RID: 8772 RVA: 0x0007A397 File Offset: 0x00078597
		public Clan Clan { get; }

		// Token: 0x06002245 RID: 8773 RVA: 0x0007A3A0 File Offset: 0x000785A0
		public ArmyManagementItemVM(Action<ArmyManagementItemVM> onAddToCart, Action<ArmyManagementItemVM> onRemove, Action<ArmyManagementItemVM> onFocus, MobileParty mobileParty)
		{
			ArmyManagementCalculationModel armyManagementCalculationModel = Campaign.Current.Models.ArmyManagementCalculationModel;
			this._onAddToCart = onAddToCart;
			this._onRemove = onRemove;
			this._onFocus = onFocus;
			this.Party = mobileParty;
			this._eligibilityReason = TextObject.GetEmpty();
			this.ClanBanner = new BannerImageIdentifierVM(mobileParty.LeaderHero.ClanBanner, true);
			CharacterCode characterCode = CampaignUIHelper.GetCharacterCode(mobileParty.LeaderHero.CharacterObject, false);
			this.LordFace = new CharacterImageIdentifierVM(characterCode);
			this.Relation = armyManagementCalculationModel.GetPartyRelation(mobileParty.LeaderHero);
			this.Strength = this.Party.Party.NumberOfHealthyMembers;
			this.ShipCount = this.Party.Ships.Count;
			this._distance = DistanceHelper.FindClosestDistanceFromMobilePartyToMobileParty(this.Party, MobileParty.MainParty, this.Party.NavigationCapability);
			if (MobileParty.MainParty.IsCurrentlyAtSea && !this.Party.HasNavalNavigationCapability)
			{
				this.DistInTime = 2.1474836E+09f;
			}
			else
			{
				this.DistInTime = (float)MathF.Ceiling(this._distance / this.Party.Speed);
				this.Cost = armyManagementCalculationModel.CalculatePartyInfluenceCost(MobileParty.MainParty, mobileParty);
			}
			this.Clan = mobileParty.LeaderHero.Clan;
			this.IsMainHero = mobileParty.IsMainParty;
			this.UpdateEligibility();
			this.IsTransferDisabled = (this.IsMainHero || PlayerSiege.PlayerSiegeEvent != null);
			this.RefreshValues();
		}

		// Token: 0x06002246 RID: 8774 RVA: 0x0007A53C File Offset: 0x0007873C
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.InArmyText = GameTexts.FindText("str_in_army", null).ToString();
			this.LeaderNameText = this.Party.LeaderHero.Name.ToString();
			this.NameText = this.Party.Name.ToString();
			if (!this.Party.IsMainParty)
			{
				this.DistanceText = (((int)this._distance < 5) ? GameTexts.FindText("str_nearby", null).ToString() : CampaignUIHelper.GetPartyDistanceByTimeTextAbbreviated((float)((int)this._distance), this.Party.Speed));
			}
		}

		// Token: 0x06002247 RID: 8775 RVA: 0x0007A5DD File Offset: 0x000787DD
		public void ExecuteAction()
		{
			if (this.IsInCart)
			{
				this.OnRemove();
				return;
			}
			this.OnAddToCart();
		}

		// Token: 0x06002248 RID: 8776 RVA: 0x0007A5F4 File Offset: 0x000787F4
		private void OnRemove()
		{
			if (!this.IsMainHero)
			{
				this._onRemove(this);
				this.UpdateEligibility();
			}
		}

		// Token: 0x06002249 RID: 8777 RVA: 0x0007A610 File Offset: 0x00078810
		private void OnAddToCart()
		{
			this.UpdateEligibility();
			if (this.IsEligible)
			{
				this._onAddToCart(this);
			}
			this.UpdateEligibility();
		}

		// Token: 0x0600224A RID: 8778 RVA: 0x0007A632 File Offset: 0x00078832
		public void ExecuteSetFocused()
		{
			this.IsFocused = true;
			Action<ArmyManagementItemVM> onFocus = this._onFocus;
			if (onFocus == null)
			{
				return;
			}
			onFocus(this);
		}

		// Token: 0x0600224B RID: 8779 RVA: 0x0007A64C File Offset: 0x0007884C
		public void ExecuteSetUnfocused()
		{
			this.IsFocused = false;
			Action<ArmyManagementItemVM> onFocus = this._onFocus;
			if (onFocus == null)
			{
				return;
			}
			onFocus(null);
		}

		// Token: 0x0600224C RID: 8780 RVA: 0x0007A668 File Offset: 0x00078868
		public void UpdateEligibility()
		{
			GameModels models = Campaign.Current.Models;
			ArmyManagementCalculationModel armyManagementCalculationModel = (models != null) ? models.ArmyManagementCalculationModel : null;
			bool flag = true;
			this._eligibilityReason = TextObject.GetEmpty();
			if (!this.CanJoinBackWithoutCost)
			{
				if (this.IsInCart && !this.IsAlreadyWithPlayer)
				{
					flag = false;
					this._eligibilityReason = new TextObject("{=idRXFzQ6}Already added to the army.", null);
				}
				else
				{
					flag = armyManagementCalculationModel.CheckPartyEligibility(this.Party, out this._eligibilityReason);
					if (flag)
					{
						flag = CampaignUIHelper.GetMapScreenActionIsEnabledWithReason(out this._eligibilityReason);
					}
				}
			}
			this.IsEligible = flag;
		}

		// Token: 0x0600224D RID: 8781 RVA: 0x0007A6EF File Offset: 0x000788EF
		private void UpdateIsCostRelevant()
		{
			if (this.Cost == 0 && this.IsAlreadyWithPlayer && this.IsInCart)
			{
				this.IsCostRelevant = false;
				return;
			}
			this.IsCostRelevant = true;
		}

		// Token: 0x0600224E RID: 8782 RVA: 0x0007A718 File Offset: 0x00078918
		public void ExecuteBeginHint()
		{
			if (!this.IsEligible)
			{
				MBInformationManager.ShowHint(this._eligibilityReason.ToString());
				return;
			}
			InformationManager.ShowTooltip(typeof(MobileParty), new object[]
			{
				this.Party,
				true,
				true
			});
		}

		// Token: 0x0600224F RID: 8783 RVA: 0x0007A76E File Offset: 0x0007896E
		public void ExecuteBeginClanHint()
		{
			Type typeFromHandle = typeof(Clan);
			object[] array = new object[3];
			int num = 0;
			MobileParty party = this.Party;
			array[num] = ((party != null) ? party.ActualClan : null);
			array[1] = true;
			array[2] = true;
			InformationManager.ShowTooltip(typeFromHandle, array);
		}

		// Token: 0x06002250 RID: 8784 RVA: 0x0007A7AC File Offset: 0x000789AC
		public void ExecuteEndHint()
		{
			MBInformationManager.HideInformations();
		}

		// Token: 0x06002251 RID: 8785 RVA: 0x0007A7B3 File Offset: 0x000789B3
		public void ExecuteOpenEncyclopedia()
		{
			MobileParty party = this.Party;
			if (((party != null) ? party.LeaderHero : null) != null)
			{
				Campaign.Current.EncyclopediaManager.GoToLink(this.Party.LeaderHero.EncyclopediaLink);
			}
		}

		// Token: 0x06002252 RID: 8786 RVA: 0x0007A7E8 File Offset: 0x000789E8
		public void ExecuteOpenClanEncyclopedia()
		{
			MobileParty party = this.Party;
			if (((party != null) ? party.ActualClan : null) != null)
			{
				Campaign.Current.EncyclopediaManager.GoToLink(this.Party.ActualClan.EncyclopediaLink);
			}
		}

		// Token: 0x17000BCA RID: 3018
		// (get) Token: 0x06002253 RID: 8787 RVA: 0x0007A81D File Offset: 0x00078A1D
		// (set) Token: 0x06002254 RID: 8788 RVA: 0x0007A825 File Offset: 0x00078A25
		[DataSourceProperty]
		public InputKeyItemVM RemoveInputKey
		{
			get
			{
				return this._removeInputKey;
			}
			set
			{
				if (value != this._removeInputKey)
				{
					this._removeInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "RemoveInputKey");
				}
			}
		}

		// Token: 0x17000BCB RID: 3019
		// (get) Token: 0x06002255 RID: 8789 RVA: 0x0007A843 File Offset: 0x00078A43
		// (set) Token: 0x06002256 RID: 8790 RVA: 0x0007A84B File Offset: 0x00078A4B
		[DataSourceProperty]
		public bool IsEligible
		{
			get
			{
				return this._isEligible;
			}
			set
			{
				if (value != this._isEligible)
				{
					this._isEligible = value;
					base.OnPropertyChangedWithValue(value, "IsEligible");
				}
			}
		}

		// Token: 0x17000BCC RID: 3020
		// (get) Token: 0x06002257 RID: 8791 RVA: 0x0007A869 File Offset: 0x00078A69
		// (set) Token: 0x06002258 RID: 8792 RVA: 0x0007A871 File Offset: 0x00078A71
		[DataSourceProperty]
		public bool IsInCart
		{
			get
			{
				return this._isInCart;
			}
			set
			{
				if (value != this._isInCart)
				{
					this._isInCart = value;
					base.OnPropertyChangedWithValue(value, "IsInCart");
					this.UpdateIsCostRelevant();
				}
			}
		}

		// Token: 0x17000BCD RID: 3021
		// (get) Token: 0x06002259 RID: 8793 RVA: 0x0007A895 File Offset: 0x00078A95
		// (set) Token: 0x0600225A RID: 8794 RVA: 0x0007A89D File Offset: 0x00078A9D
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

		// Token: 0x17000BCE RID: 3022
		// (get) Token: 0x0600225B RID: 8795 RVA: 0x0007A8BB File Offset: 0x00078ABB
		// (set) Token: 0x0600225C RID: 8796 RVA: 0x0007A8C3 File Offset: 0x00078AC3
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

		// Token: 0x17000BCF RID: 3023
		// (get) Token: 0x0600225D RID: 8797 RVA: 0x0007A8E1 File Offset: 0x00078AE1
		// (set) Token: 0x0600225E RID: 8798 RVA: 0x0007A8E9 File Offset: 0x00078AE9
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
					this.HasShip = (this._shipCount > 0);
				}
			}
		}

		// Token: 0x17000BD0 RID: 3024
		// (get) Token: 0x0600225F RID: 8799 RVA: 0x0007A916 File Offset: 0x00078B16
		// (set) Token: 0x06002260 RID: 8800 RVA: 0x0007A91E File Offset: 0x00078B1E
		[DataSourceProperty]
		public bool HasShip
		{
			get
			{
				return this._hasShip;
			}
			set
			{
				if (value != this._hasShip)
				{
					this._hasShip = value;
					base.OnPropertyChangedWithValue(value, "HasShip");
				}
			}
		}

		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x06002261 RID: 8801 RVA: 0x0007A93C File Offset: 0x00078B3C
		// (set) Token: 0x06002262 RID: 8802 RVA: 0x0007A944 File Offset: 0x00078B44
		[DataSourceProperty]
		public string DistanceText
		{
			get
			{
				return this._distanceText;
			}
			set
			{
				if (value != this._distanceText)
				{
					this._distanceText = value;
					base.OnPropertyChangedWithValue<string>(value, "DistanceText");
				}
			}
		}

		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x06002263 RID: 8803 RVA: 0x0007A967 File Offset: 0x00078B67
		// (set) Token: 0x06002264 RID: 8804 RVA: 0x0007A96F File Offset: 0x00078B6F
		[DataSourceProperty]
		public string InArmyText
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

		// Token: 0x17000BD3 RID: 3027
		// (get) Token: 0x06002265 RID: 8805 RVA: 0x0007A992 File Offset: 0x00078B92
		// (set) Token: 0x06002266 RID: 8806 RVA: 0x0007A99A File Offset: 0x00078B9A
		[DataSourceProperty]
		public int Cost
		{
			get
			{
				return this._cost;
			}
			set
			{
				if (value != this._cost)
				{
					this._cost = value;
					base.OnPropertyChangedWithValue(value, "Cost");
					this.UpdateIsCostRelevant();
				}
			}
		}

		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x06002267 RID: 8807 RVA: 0x0007A9BE File Offset: 0x00078BBE
		// (set) Token: 0x06002268 RID: 8808 RVA: 0x0007A9C6 File Offset: 0x00078BC6
		[DataSourceProperty]
		public bool IsCostRelevant
		{
			get
			{
				return this._isCostRelevant;
			}
			set
			{
				if (value != this._isCostRelevant)
				{
					this._isCostRelevant = value;
					base.OnPropertyChangedWithValue(value, "IsCostRelevant");
				}
			}
		}

		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x06002269 RID: 8809 RVA: 0x0007A9E4 File Offset: 0x00078BE4
		// (set) Token: 0x0600226A RID: 8810 RVA: 0x0007A9EC File Offset: 0x00078BEC
		[DataSourceProperty]
		public int Relation
		{
			get
			{
				return this._relation;
			}
			set
			{
				if (value != this._relation)
				{
					this._relation = value;
					base.OnPropertyChangedWithValue(value, "Relation");
				}
			}
		}

		// Token: 0x17000BD6 RID: 3030
		// (get) Token: 0x0600226B RID: 8811 RVA: 0x0007AA0A File Offset: 0x00078C0A
		// (set) Token: 0x0600226C RID: 8812 RVA: 0x0007AA12 File Offset: 0x00078C12
		[DataSourceProperty]
		public BannerImageIdentifierVM ClanBanner
		{
			get
			{
				return this._clanBanner;
			}
			set
			{
				if (value != this._clanBanner)
				{
					this._clanBanner = value;
					base.OnPropertyChangedWithValue<BannerImageIdentifierVM>(value, "ClanBanner");
				}
			}
		}

		// Token: 0x17000BD7 RID: 3031
		// (get) Token: 0x0600226D RID: 8813 RVA: 0x0007AA30 File Offset: 0x00078C30
		// (set) Token: 0x0600226E RID: 8814 RVA: 0x0007AA38 File Offset: 0x00078C38
		[DataSourceProperty]
		public CharacterImageIdentifierVM LordFace
		{
			get
			{
				return this._lordFace;
			}
			set
			{
				if (value != this._lordFace)
				{
					this._lordFace = value;
					base.OnPropertyChangedWithValue<CharacterImageIdentifierVM>(value, "LordFace");
				}
			}
		}

		// Token: 0x17000BD8 RID: 3032
		// (get) Token: 0x0600226F RID: 8815 RVA: 0x0007AA56 File Offset: 0x00078C56
		// (set) Token: 0x06002270 RID: 8816 RVA: 0x0007AA5E File Offset: 0x00078C5E
		[DataSourceProperty]
		public string NameText
		{
			get
			{
				return this._nameText;
			}
			set
			{
				if (value != this._nameText)
				{
					this._nameText = value;
					base.OnPropertyChangedWithValue<string>(value, "NameText");
				}
			}
		}

		// Token: 0x17000BD9 RID: 3033
		// (get) Token: 0x06002271 RID: 8817 RVA: 0x0007AA81 File Offset: 0x00078C81
		// (set) Token: 0x06002272 RID: 8818 RVA: 0x0007AA89 File Offset: 0x00078C89
		[DataSourceProperty]
		public bool IsAlreadyWithPlayer
		{
			get
			{
				return this._isAlreadyWithPlayer;
			}
			set
			{
				if (value != this._isAlreadyWithPlayer)
				{
					this._isAlreadyWithPlayer = value;
					base.OnPropertyChangedWithValue(value, "IsAlreadyWithPlayer");
					this.UpdateIsCostRelevant();
				}
			}
		}

		// Token: 0x17000BDA RID: 3034
		// (get) Token: 0x06002273 RID: 8819 RVA: 0x0007AAAD File Offset: 0x00078CAD
		// (set) Token: 0x06002274 RID: 8820 RVA: 0x0007AAB5 File Offset: 0x00078CB5
		[DataSourceProperty]
		public bool IsTransferDisabled
		{
			get
			{
				return this._isTransferDisabled;
			}
			set
			{
				if (value != this._isTransferDisabled)
				{
					this._isTransferDisabled = value;
					base.OnPropertyChangedWithValue(value, "IsTransferDisabled");
				}
			}
		}

		// Token: 0x17000BDB RID: 3035
		// (get) Token: 0x06002275 RID: 8821 RVA: 0x0007AAD3 File Offset: 0x00078CD3
		// (set) Token: 0x06002276 RID: 8822 RVA: 0x0007AADB File Offset: 0x00078CDB
		[DataSourceProperty]
		public string LeaderNameText
		{
			get
			{
				return this._leaderNameText;
			}
			set
			{
				if (value != this._leaderNameText)
				{
					this._leaderNameText = value;
					base.OnPropertyChangedWithValue<string>(value, "LeaderNameText");
				}
			}
		}

		// Token: 0x17000BDC RID: 3036
		// (get) Token: 0x06002277 RID: 8823 RVA: 0x0007AAFE File Offset: 0x00078CFE
		// (set) Token: 0x06002278 RID: 8824 RVA: 0x0007AB06 File Offset: 0x00078D06
		[DataSourceProperty]
		public bool IsFocused
		{
			get
			{
				return this._isFocused;
			}
			set
			{
				if (value != this._isFocused)
				{
					this._isFocused = value;
					base.OnPropertyChangedWithValue(value, "IsFocused");
				}
			}
		}

		// Token: 0x04000FA7 RID: 4007
		private readonly Action<ArmyManagementItemVM> _onAddToCart;

		// Token: 0x04000FA8 RID: 4008
		private readonly Action<ArmyManagementItemVM> _onRemove;

		// Token: 0x04000FA9 RID: 4009
		private readonly Action<ArmyManagementItemVM> _onFocus;

		// Token: 0x04000FAA RID: 4010
		public readonly MobileParty Party;

		// Token: 0x04000FAB RID: 4011
		private const float _minimumPartySizeScoreNeeded = 0.4f;

		// Token: 0x04000FAC RID: 4012
		public bool CanJoinBackWithoutCost;

		// Token: 0x04000FAD RID: 4013
		private TextObject _eligibilityReason;

		// Token: 0x04000FAE RID: 4014
		private InputKeyItemVM _removeInputKey;

		// Token: 0x04000FAF RID: 4015
		private BannerImageIdentifierVM _clanBanner;

		// Token: 0x04000FB0 RID: 4016
		private CharacterImageIdentifierVM _lordFace;

		// Token: 0x04000FB1 RID: 4017
		private string _nameText;

		// Token: 0x04000FB2 RID: 4018
		private string _inArmyText;

		// Token: 0x04000FB3 RID: 4019
		private string _leaderNameText;

		// Token: 0x04000FB4 RID: 4020
		private int _relation = -102;

		// Token: 0x04000FB5 RID: 4021
		private int _strength = -1;

		// Token: 0x04000FB6 RID: 4022
		private int _shipCount = -1;

		// Token: 0x04000FB7 RID: 4023
		private bool _hasShip;

		// Token: 0x04000FB8 RID: 4024
		private string _distanceText;

		// Token: 0x04000FB9 RID: 4025
		private int _cost = -1;

		// Token: 0x04000FBA RID: 4026
		private bool _isCostRelevant;

		// Token: 0x04000FBB RID: 4027
		private bool _isEligible;

		// Token: 0x04000FBC RID: 4028
		private bool _isMainHero;

		// Token: 0x04000FBD RID: 4029
		private bool _isInCart;

		// Token: 0x04000FBE RID: 4030
		private bool _isAlreadyWithPlayer;

		// Token: 0x04000FBF RID: 4031
		private bool _isTransferDisabled;

		// Token: 0x04000FC0 RID: 4032
		private bool _isFocused;
	}
}
