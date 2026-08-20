using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Kingdom
{
	// Token: 0x02000136 RID: 310
	public class KingdomTabControlListPanel : ListPanel
	{
		// Token: 0x06001028 RID: 4136 RVA: 0x0002C734 File Offset: 0x0002A934
		public KingdomTabControlListPanel(UIContext context) : base(context)
		{
		}

		// Token: 0x06001029 RID: 4137 RVA: 0x0002C740 File Offset: 0x0002A940
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			this.FiefsButton.IsSelected = this.FiefsPanel.IsVisible;
			this.PoliciesButton.IsSelected = this.PoliciesPanel.IsVisible;
			this.ClansButton.IsSelected = this.ClansPanel.IsVisible;
			this.ArmiesButton.IsSelected = this.ArmiesPanel.IsVisible;
			this.DiplomacyButton.IsSelected = this.DiplomacyPanel.IsVisible;
		}

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x0600102A RID: 4138 RVA: 0x0002C7C2 File Offset: 0x0002A9C2
		// (set) Token: 0x0600102B RID: 4139 RVA: 0x0002C7CA File Offset: 0x0002A9CA
		[Editor(false)]
		public Widget DiplomacyPanel
		{
			get
			{
				return this._diplomacyPanel;
			}
			set
			{
				if (this._diplomacyPanel != value)
				{
					this._diplomacyPanel = value;
					base.OnPropertyChanged<Widget>(value, "DiplomacyPanel");
				}
			}
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x0600102C RID: 4140 RVA: 0x0002C7E8 File Offset: 0x0002A9E8
		// (set) Token: 0x0600102D RID: 4141 RVA: 0x0002C7F0 File Offset: 0x0002A9F0
		[Editor(false)]
		public Widget ArmiesPanel
		{
			get
			{
				return this._armiesPanel;
			}
			set
			{
				if (this._armiesPanel != value)
				{
					this._armiesPanel = value;
					base.OnPropertyChanged<Widget>(value, "ArmiesPanel");
				}
			}
		}

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x0600102E RID: 4142 RVA: 0x0002C80E File Offset: 0x0002AA0E
		// (set) Token: 0x0600102F RID: 4143 RVA: 0x0002C816 File Offset: 0x0002AA16
		[Editor(false)]
		public Widget ClansPanel
		{
			get
			{
				return this._clansPanel;
			}
			set
			{
				if (this._clansPanel != value)
				{
					this._clansPanel = value;
					base.OnPropertyChanged<Widget>(value, "ClansPanel");
				}
			}
		}

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06001030 RID: 4144 RVA: 0x0002C834 File Offset: 0x0002AA34
		// (set) Token: 0x06001031 RID: 4145 RVA: 0x0002C83C File Offset: 0x0002AA3C
		[Editor(false)]
		public Widget PoliciesPanel
		{
			get
			{
				return this._policiesPanel;
			}
			set
			{
				if (this._policiesPanel != value)
				{
					this._policiesPanel = value;
					base.OnPropertyChanged<Widget>(value, "PoliciesPanel");
				}
			}
		}

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06001032 RID: 4146 RVA: 0x0002C85A File Offset: 0x0002AA5A
		// (set) Token: 0x06001033 RID: 4147 RVA: 0x0002C862 File Offset: 0x0002AA62
		[Editor(false)]
		public Widget FiefsPanel
		{
			get
			{
				return this._fiefsPanel;
			}
			set
			{
				if (this._fiefsPanel != value)
				{
					this._fiefsPanel = value;
					base.OnPropertyChanged<Widget>(value, "FiefsPanel");
				}
			}
		}

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06001034 RID: 4148 RVA: 0x0002C880 File Offset: 0x0002AA80
		// (set) Token: 0x06001035 RID: 4149 RVA: 0x0002C888 File Offset: 0x0002AA88
		[Editor(false)]
		public ButtonWidget FiefsButton
		{
			get
			{
				return this._fiefsButton;
			}
			set
			{
				if (this._fiefsButton != value)
				{
					this._fiefsButton = value;
					base.OnPropertyChanged<ButtonWidget>(value, "FiefsButton");
				}
			}
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06001036 RID: 4150 RVA: 0x0002C8A6 File Offset: 0x0002AAA6
		// (set) Token: 0x06001037 RID: 4151 RVA: 0x0002C8AE File Offset: 0x0002AAAE
		[Editor(false)]
		public ButtonWidget PoliciesButton
		{
			get
			{
				return this._policiesButton;
			}
			set
			{
				if (this._policiesButton != value)
				{
					this._policiesButton = value;
					base.OnPropertyChanged<ButtonWidget>(value, "PoliciesButton");
				}
			}
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06001038 RID: 4152 RVA: 0x0002C8CC File Offset: 0x0002AACC
		// (set) Token: 0x06001039 RID: 4153 RVA: 0x0002C8D4 File Offset: 0x0002AAD4
		[Editor(false)]
		public ButtonWidget ClansButton
		{
			get
			{
				return this._clansButton;
			}
			set
			{
				if (this._clansButton != value)
				{
					this._clansButton = value;
					base.OnPropertyChanged<ButtonWidget>(value, "ClansButton");
				}
			}
		}

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x0600103A RID: 4154 RVA: 0x0002C8F2 File Offset: 0x0002AAF2
		// (set) Token: 0x0600103B RID: 4155 RVA: 0x0002C8FA File Offset: 0x0002AAFA
		[Editor(false)]
		public ButtonWidget ArmiesButton
		{
			get
			{
				return this._armiesButton;
			}
			set
			{
				if (this._armiesButton != value)
				{
					this._armiesButton = value;
					base.OnPropertyChanged<ButtonWidget>(value, "ArmiesButton");
				}
			}
		}

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x0600103C RID: 4156 RVA: 0x0002C918 File Offset: 0x0002AB18
		// (set) Token: 0x0600103D RID: 4157 RVA: 0x0002C920 File Offset: 0x0002AB20
		[Editor(false)]
		public ButtonWidget DiplomacyButton
		{
			get
			{
				return this._diplomacyButton;
			}
			set
			{
				if (this._diplomacyButton != value)
				{
					this._diplomacyButton = value;
					base.OnPropertyChanged<ButtonWidget>(value, "DiplomacyButton");
				}
			}
		}

		// Token: 0x04000753 RID: 1875
		private Widget _armiesPanel;

		// Token: 0x04000754 RID: 1876
		private Widget _clansPanel;

		// Token: 0x04000755 RID: 1877
		private Widget _policiesPanel;

		// Token: 0x04000756 RID: 1878
		private Widget _fiefsPanel;

		// Token: 0x04000757 RID: 1879
		private Widget _diplomacyPanel;

		// Token: 0x04000758 RID: 1880
		private ButtonWidget _fiefsButton;

		// Token: 0x04000759 RID: 1881
		private ButtonWidget _clansButton;

		// Token: 0x0400075A RID: 1882
		private ButtonWidget _policiesButton;

		// Token: 0x0400075B RID: 1883
		private ButtonWidget _armiesButton;

		// Token: 0x0400075C RID: 1884
		private ButtonWidget _diplomacyButton;
	}
}
