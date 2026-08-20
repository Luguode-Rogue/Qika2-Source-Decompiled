using System;
using TaleWorlds.Engine.Options;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.GameOptions
{
	// Token: 0x02000069 RID: 105
	public class ActionOptionDataVM : GenericOptionDataVM
	{
		// Token: 0x06000820 RID: 2080 RVA: 0x0001BF88 File Offset: 0x0001A188
		public ActionOptionDataVM(Action onAction, OptionsVM optionsVM, IOptionData option, TextObject name, TextObject optionActionName, TextObject description) : base(optionsVM, option, name, description, OptionsVM.OptionsDataType.ActionOption)
		{
			this._onAction = onAction;
			this._optionActionName = optionActionName;
			this.RefreshValues();
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x0001BFAC File Offset: 0x0001A1AC
		public override void RefreshValues()
		{
			base.RefreshValues();
			if (this._optionActionName != null)
			{
				this.ActionName = this._optionActionName.ToString();
			}
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x0001BFD3 File Offset: 0x0001A1D3
		private void ExecuteAction()
		{
			Action onAction = this._onAction;
			if (onAction == null)
			{
				return;
			}
			onAction.DynamicInvokeWithLog(Array.Empty<object>());
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x0001BFEB File Offset: 0x0001A1EB
		public override void Cancel()
		{
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x0001BFED File Offset: 0x0001A1ED
		public override bool IsChanged()
		{
			return false;
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x0001BFF0 File Offset: 0x0001A1F0
		public override void ResetData()
		{
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x0001BFF2 File Offset: 0x0001A1F2
		public override void SetValue(float value)
		{
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x0001BFF4 File Offset: 0x0001A1F4
		public override void UpdateValue()
		{
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x0001BFF6 File Offset: 0x0001A1F6
		public override void ApplyValue()
		{
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000829 RID: 2089 RVA: 0x0001BFF8 File Offset: 0x0001A1F8
		// (set) Token: 0x0600082A RID: 2090 RVA: 0x0001C000 File Offset: 0x0001A200
		[DataSourceProperty]
		public string ActionName
		{
			get
			{
				return this._actionName;
			}
			set
			{
				if (value != this._actionName)
				{
					this._actionName = value;
					base.OnPropertyChangedWithValue<string>(value, "ActionName");
				}
			}
		}

		// Token: 0x040003AD RID: 941
		private readonly Action _onAction;

		// Token: 0x040003AE RID: 942
		private readonly TextObject _optionActionName;

		// Token: 0x040003AF RID: 943
		private string _actionName;
	}
}
