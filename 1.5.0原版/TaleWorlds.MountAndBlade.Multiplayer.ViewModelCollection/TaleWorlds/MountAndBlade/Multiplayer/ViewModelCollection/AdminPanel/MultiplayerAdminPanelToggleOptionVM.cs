using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Multiplayer.Admin;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.AdminPanel
{
	// Token: 0x020000B1 RID: 177
	public class MultiplayerAdminPanelToggleOptionVM : MultiplayerAdminPanelOptionBaseVM
	{
		// Token: 0x060010A8 RID: 4264 RVA: 0x00033C0A File Offset: 0x00031E0A
		public MultiplayerAdminPanelToggleOptionVM(IAdminPanelOption<bool> option) : base(option)
		{
			this._option = option;
			this.ToggleValue = this._option.GetValue();
			this.IsToggleOption = true;
		}

		// Token: 0x060010A9 RID: 4265 RVA: 0x00033C32 File Offset: 0x00031E32
		public override void UpdateValues()
		{
			base.UpdateValues();
			this.ToggleValue = this._option.GetValue();
		}

		// Token: 0x060010AA RID: 4266 RVA: 0x00033C4B File Offset: 0x00031E4B
		public void ExecuteToggle()
		{
			this.ToggleValue = !this.ToggleValue;
		}

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x060010AB RID: 4267 RVA: 0x00033C5C File Offset: 0x00031E5C
		// (set) Token: 0x060010AC RID: 4268 RVA: 0x00033C64 File Offset: 0x00031E64
		[DataSourceProperty]
		public bool IsToggleOption
		{
			get
			{
				return this._isToggleOption;
			}
			set
			{
				if (value != this._isToggleOption)
				{
					this._isToggleOption = value;
					base.OnPropertyChangedWithValue(value, "IsToggleOption");
				}
			}
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x060010AD RID: 4269 RVA: 0x00033C82 File Offset: 0x00031E82
		// (set) Token: 0x060010AE RID: 4270 RVA: 0x00033C8A File Offset: 0x00031E8A
		[DataSourceProperty]
		public bool ToggleValue
		{
			get
			{
				return this._toggleValue;
			}
			set
			{
				if (value != this._toggleValue)
				{
					this._toggleValue = value;
					base.OnPropertyChangedWithValue(value, "ToggleValue");
					this._option.SetValue(value);
				}
			}
		}

		// Token: 0x040007C2 RID: 1986
		private new readonly IAdminPanelOption<bool> _option;

		// Token: 0x040007C3 RID: 1987
		private bool _isToggleOption;

		// Token: 0x040007C4 RID: 1988
		private bool _toggleValue;
	}
}
