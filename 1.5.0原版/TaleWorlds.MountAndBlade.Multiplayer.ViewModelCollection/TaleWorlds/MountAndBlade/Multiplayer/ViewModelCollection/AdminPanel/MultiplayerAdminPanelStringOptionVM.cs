using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Multiplayer.Admin;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.AdminPanel
{
	// Token: 0x020000B0 RID: 176
	public class MultiplayerAdminPanelStringOptionVM : MultiplayerAdminPanelOptionBaseVM
	{
		// Token: 0x060010A2 RID: 4258 RVA: 0x00033B67 File Offset: 0x00031D67
		public MultiplayerAdminPanelStringOptionVM(IAdminPanelOption<string> option) : base(option)
		{
			this._option = option;
			this.Text = this._option.GetValue();
			this.IsStringOption = true;
		}

		// Token: 0x060010A3 RID: 4259 RVA: 0x00033B8F File Offset: 0x00031D8F
		public override void UpdateValues()
		{
			base.UpdateValues();
			this.Text = this._option.GetValue();
		}

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x060010A4 RID: 4260 RVA: 0x00033BA8 File Offset: 0x00031DA8
		// (set) Token: 0x060010A5 RID: 4261 RVA: 0x00033BB0 File Offset: 0x00031DB0
		[DataSourceProperty]
		public bool IsStringOption
		{
			get
			{
				return this._isStringOption;
			}
			set
			{
				if (value != this._isStringOption)
				{
					this._isStringOption = value;
					base.OnPropertyChangedWithValue(value, "IsStringOption");
				}
			}
		}

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x060010A6 RID: 4262 RVA: 0x00033BCE File Offset: 0x00031DCE
		// (set) Token: 0x060010A7 RID: 4263 RVA: 0x00033BD6 File Offset: 0x00031DD6
		[DataSourceProperty]
		public string Text
		{
			get
			{
				return this._text;
			}
			set
			{
				if (value != this._text)
				{
					this._text = value;
					base.OnPropertyChangedWithValue<string>(value, "Text");
					IAdminPanelOption<string> option = this._option;
					if (option == null)
					{
						return;
					}
					option.SetValue(value);
				}
			}
		}

		// Token: 0x040007BF RID: 1983
		private new readonly IAdminPanelOption<string> _option;

		// Token: 0x040007C0 RID: 1984
		private bool _isStringOption;

		// Token: 0x040007C1 RID: 1985
		private string _text;
	}
}
