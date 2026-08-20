using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Inventory
{
	// Token: 0x02000138 RID: 312
	public class InventoryArmorAnimationTextWidget : TextWidget
	{
		// Token: 0x0600104E RID: 4174 RVA: 0x0002CBE2 File Offset: 0x0002ADE2
		public InventoryArmorAnimationTextWidget(UIContext context) : base(context)
		{
			base.FloatText = 0f;
			this._isSettingInitialValue = true;
		}

		// Token: 0x0600104F RID: 4175 RVA: 0x0002CBFD File Offset: 0x0002ADFD
		private void HandleAnimation(float oldValue, float newValue)
		{
			if (!this._isSettingInitialValue)
			{
				if (oldValue > newValue)
				{
					this.SetState("Decrease");
					return;
				}
				if (oldValue < newValue)
				{
					this.SetState("Increase");
					return;
				}
				this.SetState("Default");
			}
		}

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06001050 RID: 4176 RVA: 0x0002CC32 File Offset: 0x0002AE32
		// (set) Token: 0x06001051 RID: 4177 RVA: 0x0002CC3A File Offset: 0x0002AE3A
		[Editor(false)]
		public float FloatAmount
		{
			get
			{
				return this._floatAmount;
			}
			set
			{
				if (this._floatAmount != value)
				{
					this.HandleAnimation(this._floatAmount, value);
					this._floatAmount = value;
					base.FloatText = this._floatAmount;
					base.OnPropertyChanged(value, "FloatAmount");
				}
				this._isSettingInitialValue = false;
			}
		}

		// Token: 0x04000762 RID: 1890
		private bool _isSettingInitialValue;

		// Token: 0x04000763 RID: 1891
		private float _floatAmount;
	}
}
