using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission.OrderOfBattle
{
	// Token: 0x020000ED RID: 237
	public class OrderOfBattleFormationItemListPanel : ListPanel
	{
		// Token: 0x06000C35 RID: 3125 RVA: 0x000218B9 File Offset: 0x0001FAB9
		public OrderOfBattleFormationItemListPanel(UIContext context) : base(context)
		{
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x000218C2 File Offset: 0x0001FAC2
		private void OnStateChanged()
		{
			if (this.IsSelected)
			{
				Widget cardWidget = this.CardWidget;
				if (cardWidget == null)
				{
					return;
				}
				cardWidget.SetState("Selected");
				return;
			}
			else
			{
				Widget cardWidget2 = this.CardWidget;
				if (cardWidget2 == null)
				{
					return;
				}
				cardWidget2.SetState("Default");
				return;
			}
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x000218F7 File Offset: 0x0001FAF7
		private void OnClassDropdownEnabledStateChanged(DropdownWidget widget)
		{
			this.IsClassDropdownEnabled = widget.IsOpen;
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06000C38 RID: 3128 RVA: 0x00021905 File Offset: 0x0001FB05
		// (set) Token: 0x06000C39 RID: 3129 RVA: 0x0002190D File Offset: 0x0001FB0D
		[Editor(false)]
		public Widget CardWidget
		{
			get
			{
				return this._cardWidget;
			}
			set
			{
				if (value != this._cardWidget)
				{
					this._cardWidget = value;
					base.OnPropertyChanged<Widget>(value, "CardWidget");
				}
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06000C3A RID: 3130 RVA: 0x0002192B File Offset: 0x0001FB2B
		// (set) Token: 0x06000C3B RID: 3131 RVA: 0x00021934 File Offset: 0x0001FB34
		[Editor(false)]
		public DropdownWidget FormationClassDropdown
		{
			get
			{
				return this._formationClassDropdown;
			}
			set
			{
				if (value != this._formationClassDropdown)
				{
					if (this._formationClassDropdown != null)
					{
						DropdownWidget formationClassDropdown = this._formationClassDropdown;
						formationClassDropdown.OnOpenStateChanged = (Action<DropdownWidget>)Delegate.Remove(formationClassDropdown.OnOpenStateChanged, new Action<DropdownWidget>(this.OnClassDropdownEnabledStateChanged));
					}
					this._formationClassDropdown = value;
					base.OnPropertyChanged<DropdownWidget>(value, "FormationClassDropdown");
					if (this._formationClassDropdown != null)
					{
						DropdownWidget formationClassDropdown2 = this._formationClassDropdown;
						formationClassDropdown2.OnOpenStateChanged = (Action<DropdownWidget>)Delegate.Combine(formationClassDropdown2.OnOpenStateChanged, new Action<DropdownWidget>(this.OnClassDropdownEnabledStateChanged));
						this.OnClassDropdownEnabledStateChanged(this._formationClassDropdown);
					}
				}
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06000C3C RID: 3132 RVA: 0x000219C7 File Offset: 0x0001FBC7
		// (set) Token: 0x06000C3D RID: 3133 RVA: 0x000219D0 File Offset: 0x0001FBD0
		[Editor(false)]
		public bool IsControlledByPlayer
		{
			get
			{
				return this._isControlledByPlayer;
			}
			set
			{
				if (value != this._isControlledByPlayer)
				{
					this._isControlledByPlayer = value;
					base.OnPropertyChanged(value, "IsControlledByPlayer");
					DropdownWidget formationClassDropdown = this.FormationClassDropdown;
					if (((formationClassDropdown != null) ? formationClassDropdown.Button : null) != null)
					{
						this.FormationClassDropdown.Button.IsEnabled = value;
					}
				}
			}
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06000C3E RID: 3134 RVA: 0x00021A1E File Offset: 0x0001FC1E
		// (set) Token: 0x06000C3F RID: 3135 RVA: 0x00021A26 File Offset: 0x0001FC26
		[Editor(false)]
		public bool IsClassDropdownEnabled
		{
			get
			{
				return this._isClassDropdownEnabled;
			}
			set
			{
				if (value != this._isClassDropdownEnabled)
				{
					this._isClassDropdownEnabled = value;
					base.OnPropertyChanged(value, "IsClassDropdownEnabled");
					if (this.FormationClassDropdown != null)
					{
						this.FormationClassDropdown.IsOpen = value;
					}
				}
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x06000C40 RID: 3136 RVA: 0x00021A58 File Offset: 0x0001FC58
		// (set) Token: 0x06000C41 RID: 3137 RVA: 0x00021A60 File Offset: 0x0001FC60
		[Editor(false)]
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
					base.OnPropertyChanged(value, "IsSelected");
					this.OnStateChanged();
				}
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06000C42 RID: 3138 RVA: 0x00021A84 File Offset: 0x0001FC84
		// (set) Token: 0x06000C43 RID: 3139 RVA: 0x00021A8C File Offset: 0x0001FC8C
		[Editor(false)]
		public bool HasFormation
		{
			get
			{
				return this._hasFormation;
			}
			set
			{
				if (value != this._hasFormation)
				{
					this._hasFormation = value;
					base.OnPropertyChanged(value, "HasFormation");
				}
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06000C44 RID: 3140 RVA: 0x00021AAA File Offset: 0x0001FCAA
		// (set) Token: 0x06000C45 RID: 3141 RVA: 0x00021AB2 File Offset: 0x0001FCB2
		[Editor(false)]
		public float DefaultFocusYOffsetFromCenter
		{
			get
			{
				return this._defaultFocusYOffsetFromCenter;
			}
			set
			{
				if (value != this._defaultFocusYOffsetFromCenter)
				{
					this._defaultFocusYOffsetFromCenter = value;
					base.OnPropertyChanged(value, "DefaultFocusYOffsetFromCenter");
				}
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06000C46 RID: 3142 RVA: 0x00021AD0 File Offset: 0x0001FCD0
		// (set) Token: 0x06000C47 RID: 3143 RVA: 0x00021AD8 File Offset: 0x0001FCD8
		[Editor(false)]
		public float NoFormationFocusYOffsetFromCenter
		{
			get
			{
				return this._noFormationFocusYOffsetFromCenter;
			}
			set
			{
				if (value != this._noFormationFocusYOffsetFromCenter)
				{
					this._noFormationFocusYOffsetFromCenter = value;
					base.OnPropertyChanged(value, "NoFormationFocusYOffsetFromCenter");
				}
			}
		}

		// Token: 0x04000582 RID: 1410
		private Widget _cardWidget;

		// Token: 0x04000583 RID: 1411
		private DropdownWidget _formationClassDropdown;

		// Token: 0x04000584 RID: 1412
		private bool _isControlledByPlayer;

		// Token: 0x04000585 RID: 1413
		private bool _isClassDropdownEnabled;

		// Token: 0x04000586 RID: 1414
		private bool _isSelected;

		// Token: 0x04000587 RID: 1415
		private bool _hasFormation;

		// Token: 0x04000588 RID: 1416
		private float _defaultFocusYOffsetFromCenter;

		// Token: 0x04000589 RID: 1417
		private float _noFormationFocusYOffsetFromCenter;
	}
}
