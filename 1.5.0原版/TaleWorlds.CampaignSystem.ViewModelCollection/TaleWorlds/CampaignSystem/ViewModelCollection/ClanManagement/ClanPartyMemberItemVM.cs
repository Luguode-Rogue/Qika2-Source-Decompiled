using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement
{
	// Token: 0x02000130 RID: 304
	public class ClanPartyMemberItemVM : ViewModel
	{
		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x06001C54 RID: 7252 RVA: 0x0006777C File Offset: 0x0006597C
		// (set) Token: 0x06001C55 RID: 7253 RVA: 0x00067784 File Offset: 0x00065984
		public Hero HeroObject { get; private set; }

		// Token: 0x06001C56 RID: 7254 RVA: 0x00067790 File Offset: 0x00065990
		public ClanPartyMemberItemVM(Hero hero, MobileParty party)
		{
			this.HeroObject = hero;
			this.IsLeader = (party == null || hero == party.LeaderHero);
			CharacterCode characterCode = CampaignUIHelper.GetCharacterCode(hero.CharacterObject, false);
			this.Visual = new CharacterImageIdentifierVM(characterCode);
			this.HeroModel = new HeroViewModel(CharacterViewModel.StanceTypes.None);
			this.HeroModel.FillFrom(this.HeroObject, -1, false, false);
			this.RefreshValues();
		}

		// Token: 0x06001C57 RID: 7255 RVA: 0x000677FE File Offset: 0x000659FE
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Name = this.HeroObject.Name.ToString();
			this.UpdateProperties();
		}

		// Token: 0x06001C58 RID: 7256 RVA: 0x00067822 File Offset: 0x00065A22
		private void ExecuteLocationLink(string link)
		{
			Campaign.Current.EncyclopediaManager.GoToLink(link);
		}

		// Token: 0x06001C59 RID: 7257 RVA: 0x00067834 File Offset: 0x00065A34
		public void UpdateProperties()
		{
			this.HeroModel = new HeroViewModel(CharacterViewModel.StanceTypes.None);
			this.HeroModel.FillFrom(this.HeroObject, -1, false, false);
			this.Banner_9 = new BannerImageIdentifierVM(this.HeroObject.ClanBanner, true);
		}

		// Token: 0x06001C5A RID: 7258 RVA: 0x0006786D File Offset: 0x00065A6D
		public void ExecuteLink()
		{
			Campaign.Current.EncyclopediaManager.GoToLink(this.HeroObject.EncyclopediaLink);
		}

		// Token: 0x06001C5B RID: 7259 RVA: 0x00067889 File Offset: 0x00065A89
		public virtual void ExecuteBeginHint()
		{
			InformationManager.ShowTooltip(typeof(Hero), new object[]
			{
				this.HeroObject,
				true
			});
		}

		// Token: 0x06001C5C RID: 7260 RVA: 0x000678B2 File Offset: 0x00065AB2
		public virtual void ExecuteEndHint()
		{
			MBInformationManager.HideInformations();
		}

		// Token: 0x06001C5D RID: 7261 RVA: 0x000678B9 File Offset: 0x00065AB9
		public override void OnFinalize()
		{
			base.OnFinalize();
			this.HeroModel.OnFinalize();
		}

		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x06001C5E RID: 7262 RVA: 0x000678CC File Offset: 0x00065ACC
		// (set) Token: 0x06001C5F RID: 7263 RVA: 0x000678D4 File Offset: 0x00065AD4
		[DataSourceProperty]
		public HeroViewModel HeroModel
		{
			get
			{
				return this._heroModel;
			}
			set
			{
				if (value != this._heroModel)
				{
					this._heroModel = value;
					base.OnPropertyChangedWithValue<HeroViewModel>(value, "HeroModel");
				}
			}
		}

		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x06001C60 RID: 7264 RVA: 0x000678F2 File Offset: 0x00065AF2
		// (set) Token: 0x06001C61 RID: 7265 RVA: 0x000678FA File Offset: 0x00065AFA
		[DataSourceProperty]
		public CharacterImageIdentifierVM Visual
		{
			get
			{
				return this._visual;
			}
			set
			{
				if (value != this._visual)
				{
					this._visual = value;
					base.OnPropertyChangedWithValue<CharacterImageIdentifierVM>(value, "Visual");
				}
			}
		}

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x06001C62 RID: 7266 RVA: 0x00067918 File Offset: 0x00065B18
		// (set) Token: 0x06001C63 RID: 7267 RVA: 0x00067920 File Offset: 0x00065B20
		[DataSourceProperty]
		public BannerImageIdentifierVM Banner_9
		{
			get
			{
				return this._banner_9;
			}
			set
			{
				if (value != this._banner_9)
				{
					this._banner_9 = value;
					base.OnPropertyChangedWithValue<BannerImageIdentifierVM>(value, "Banner_9");
				}
			}
		}

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x06001C64 RID: 7268 RVA: 0x0006793E File Offset: 0x00065B3E
		// (set) Token: 0x06001C65 RID: 7269 RVA: 0x00067946 File Offset: 0x00065B46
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

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x06001C66 RID: 7270 RVA: 0x00067969 File Offset: 0x00065B69
		// (set) Token: 0x06001C67 RID: 7271 RVA: 0x00067971 File Offset: 0x00065B71
		[DataSourceProperty]
		public bool IsLeader
		{
			get
			{
				return this._isLeader;
			}
			set
			{
				if (value != this._isLeader)
				{
					this._isLeader = value;
					base.OnPropertyChangedWithValue(value, "IsLeader");
				}
			}
		}

		// Token: 0x04000CF5 RID: 3317
		private CharacterImageIdentifierVM _visual;

		// Token: 0x04000CF6 RID: 3318
		private BannerImageIdentifierVM _banner_9;

		// Token: 0x04000CF7 RID: 3319
		private string _name;

		// Token: 0x04000CF8 RID: 3320
		private bool _isLeader;

		// Token: 0x04000CF9 RID: 3321
		private HeroViewModel _heroModel;
	}
}
