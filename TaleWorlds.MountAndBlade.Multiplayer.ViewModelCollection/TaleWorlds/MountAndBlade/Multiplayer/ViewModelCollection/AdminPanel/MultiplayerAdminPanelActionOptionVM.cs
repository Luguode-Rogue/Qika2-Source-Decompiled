using System;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Multiplayer.Admin;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.AdminPanel
{
	// Token: 0x020000AB RID: 171
	public class MultiplayerAdminPanelActionOptionVM : MultiplayerAdminPanelOptionBaseVM
	{
		// Token: 0x06001058 RID: 4184 RVA: 0x00032E71 File Offset: 0x00031071
		public MultiplayerAdminPanelActionOptionVM(IAdminPanelAction option) : base(null)
		{
			this._action = option;
			this.IsActionOption = true;
		}

		// Token: 0x06001059 RID: 4185 RVA: 0x00032E88 File Offset: 0x00031088
		public override void RefreshValues()
		{
			base.RefreshValues();
			IAdminPanelAction action = this._action;
			base.OptionTitle = (((action != null) ? action.Name : null) ?? string.Empty);
			IAdminPanelAction action2 = this._action;
			base.OptionDescription = (((action2 != null) ? action2.Description : null) ?? string.Empty);
			IAdminPanelAction action3 = this._action;
			if (!string.IsNullOrEmpty((action3 != null) ? action3.Description : null))
			{
				base.DescriptionHint = new HintViewModel(new TextObject("{=!}" + this._action.Description, null), null);
				return;
			}
			base.DescriptionHint = null;
		}

		// Token: 0x0600105A RID: 4186 RVA: 0x00032F28 File Offset: 0x00031128
		public override void UpdateValues()
		{
			base.UpdateValues();
			IAdminPanelAction action = this._action;
			base.IsFilteredOut = (action != null && !action.GetIsAvailable());
			string empty = string.Empty;
			IAdminPanelAction action2 = this._action;
			base.IsDisabled = (action2 != null && action2.GetIsDisabled(out empty));
			if (!string.IsNullOrEmpty(empty))
			{
				base.DisabledHint = new HintViewModel(new TextObject("{=!}" + empty, null), null);
				return;
			}
			base.DisabledHint = null;
		}

		// Token: 0x0600105B RID: 4187 RVA: 0x00032FA3 File Offset: 0x000311A3
		public void ExecuteAction()
		{
			this._action.OnActionExecuted();
		}

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x0600105C RID: 4188 RVA: 0x00032FB0 File Offset: 0x000311B0
		// (set) Token: 0x0600105D RID: 4189 RVA: 0x00032FB8 File Offset: 0x000311B8
		[DataSourceProperty]
		public bool IsActionOption
		{
			get
			{
				return this._isActionOption;
			}
			set
			{
				if (value != this._isActionOption)
				{
					this._isActionOption = value;
					base.OnPropertyChangedWithValue(value, "IsActionOption");
				}
			}
		}

		// Token: 0x0400079E RID: 1950
		private readonly IAdminPanelAction _action;

		// Token: 0x0400079F RID: 1951
		private bool _isActionOption;
	}
}
