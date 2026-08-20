using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.GatherArmy
{
	// Token: 0x0200014E RID: 334
	public class GatherArmyTupleButtonWidget : ButtonWidget
	{
		// Token: 0x060011C7 RID: 4551 RVA: 0x0003193A File Offset: 0x0002FB3A
		public GatherArmyTupleButtonWidget(UIContext context) : base(context)
		{
			base.OverrideDefaultStateSwitchingEnabled = true;
		}

		// Token: 0x060011C8 RID: 4552 RVA: 0x0003194A File Offset: 0x0002FB4A
		protected override void HandleClick()
		{
			if (!this.IsTransferDisabled && (this.IsInCart || this.IsEligible))
			{
				base.HandleClick();
			}
		}

		// Token: 0x060011C9 RID: 4553 RVA: 0x0003196C File Offset: 0x0002FB6C
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this.IsTransferDisabled || (!this.IsInCart && !this.IsEligible))
			{
				this.SetState("Disabled");
				return;
			}
			if (this.IsInCart)
			{
				this.SetState("Selected");
				return;
			}
			if (base.IsPressed)
			{
				this.SetState("Pressed");
				return;
			}
			if (base.IsHovered)
			{
				this.SetState("Hovered");
				return;
			}
			this.SetState("Default");
		}

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x060011CA RID: 4554 RVA: 0x000319EB File Offset: 0x0002FBEB
		// (set) Token: 0x060011CB RID: 4555 RVA: 0x000319F3 File Offset: 0x0002FBF3
		[Editor(false)]
		public bool IsInCart
		{
			get
			{
				return this._isInCart;
			}
			set
			{
				if (this._isInCart != value)
				{
					this._isInCart = value;
					base.OnPropertyChanged(value, "IsInCart");
				}
			}
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x060011CC RID: 4556 RVA: 0x00031A11 File Offset: 0x0002FC11
		// (set) Token: 0x060011CD RID: 4557 RVA: 0x00031A19 File Offset: 0x0002FC19
		[Editor(false)]
		public bool IsEligible
		{
			get
			{
				return this._isEligible;
			}
			set
			{
				if (this._isEligible != value)
				{
					this._isEligible = value;
					base.OnPropertyChanged(value, "IsEligible");
				}
			}
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x060011CE RID: 4558 RVA: 0x00031A37 File Offset: 0x0002FC37
		// (set) Token: 0x060011CF RID: 4559 RVA: 0x00031A3F File Offset: 0x0002FC3F
		[Editor(false)]
		public bool IsTransferDisabled
		{
			get
			{
				return this._isTransferDisabled;
			}
			set
			{
				if (this._isTransferDisabled != value)
				{
					this._isTransferDisabled = value;
					base.OnPropertyChanged(value, "IsTransferDisabled");
				}
			}
		}

		// Token: 0x0400081C RID: 2076
		private bool _isInCart;

		// Token: 0x0400081D RID: 2077
		private bool _isEligible;

		// Token: 0x0400081E RID: 2078
		private bool _isTransferDisabled;
	}
}
