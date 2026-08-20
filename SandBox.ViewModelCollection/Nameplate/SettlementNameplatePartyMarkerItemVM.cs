using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Library;

namespace SandBox.ViewModelCollection.Nameplate
{
	// Token: 0x0200001E RID: 30
	public class SettlementNameplatePartyMarkerItemVM : ViewModel
	{
		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x0000C845 File Offset: 0x0000AA45
		// (set) Token: 0x060002D6 RID: 726 RVA: 0x0000C84D File Offset: 0x0000AA4D
		public MobileParty Party { get; private set; }

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x0000C856 File Offset: 0x0000AA56
		// (set) Token: 0x060002D8 RID: 728 RVA: 0x0000C85E File Offset: 0x0000AA5E
		public int SortIndex { get; private set; }

		// Token: 0x060002D9 RID: 729 RVA: 0x0000C868 File Offset: 0x0000AA68
		public SettlementNameplatePartyMarkerItemVM(MobileParty mobileParty)
		{
			this.Party = mobileParty;
			this.IsBandit = mobileParty.IsBandit;
			Clan actualClan = mobileParty.ActualClan;
			this.HasBloodFeud = (actualClan != null && actualClan.HasBloodFeudWithPlayer);
			if (mobileParty.IsCaravan)
			{
				this.IsCaravan = true;
				this.SortIndex = 1;
				return;
			}
			if (mobileParty.IsLordParty && mobileParty.LeaderHero != null)
			{
				this.IsLord = true;
				Clan actualClan2 = mobileParty.ActualClan;
				this.Visual = new BannerImageIdentifierVM((actualClan2 != null) ? actualClan2.Banner : null, true);
				this.SortIndex = 0;
				return;
			}
			this.IsDefault = true;
			this.SortIndex = 2;
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060002DA RID: 730 RVA: 0x0000C908 File Offset: 0x0000AB08
		// (set) Token: 0x060002DB RID: 731 RVA: 0x0000C910 File Offset: 0x0000AB10
		public BannerImageIdentifierVM Visual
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
					base.OnPropertyChangedWithValue<BannerImageIdentifierVM>(value, "Visual");
				}
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060002DC RID: 732 RVA: 0x0000C92E File Offset: 0x0000AB2E
		// (set) Token: 0x060002DD RID: 733 RVA: 0x0000C936 File Offset: 0x0000AB36
		public bool IsCaravan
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

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060002DE RID: 734 RVA: 0x0000C954 File Offset: 0x0000AB54
		// (set) Token: 0x060002DF RID: 735 RVA: 0x0000C95C File Offset: 0x0000AB5C
		public bool IsLord
		{
			get
			{
				return this._isLord;
			}
			set
			{
				if (value != this._isLord)
				{
					this._isLord = value;
					base.OnPropertyChangedWithValue(value, "IsLord");
				}
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060002E0 RID: 736 RVA: 0x0000C97A File Offset: 0x0000AB7A
		// (set) Token: 0x060002E1 RID: 737 RVA: 0x0000C982 File Offset: 0x0000AB82
		public bool IsDefault
		{
			get
			{
				return this._isDefault;
			}
			set
			{
				if (value != this._isDefault)
				{
					this._isDefault = value;
					base.OnPropertyChangedWithValue(value, "IsDefault");
				}
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x0000C9A0 File Offset: 0x0000ABA0
		// (set) Token: 0x060002E3 RID: 739 RVA: 0x0000C9A8 File Offset: 0x0000ABA8
		public bool IsBandit
		{
			get
			{
				return this._isBandit;
			}
			set
			{
				if (value != this._isBandit)
				{
					this._isBandit = value;
					base.OnPropertyChangedWithValue(value, "IsBandit");
				}
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x0000C9C6 File Offset: 0x0000ABC6
		// (set) Token: 0x060002E5 RID: 741 RVA: 0x0000C9CE File Offset: 0x0000ABCE
		public bool HasBloodFeud
		{
			get
			{
				return this._hasBloodFeud;
			}
			set
			{
				if (value != this._hasBloodFeud)
				{
					this._hasBloodFeud = value;
					base.OnPropertyChangedWithValue(value, "HasBloodFeud");
				}
			}
		}

		// Token: 0x04000167 RID: 359
		private BannerImageIdentifierVM _visual;

		// Token: 0x04000168 RID: 360
		private bool _isCaravan;

		// Token: 0x04000169 RID: 361
		private bool _isLord;

		// Token: 0x0400016A RID: 362
		private bool _isDefault;

		// Token: 0x0400016B RID: 363
		private bool _isBandit;

		// Token: 0x0400016C RID: 364
		private bool _hasBloodFeud;
	}
}
