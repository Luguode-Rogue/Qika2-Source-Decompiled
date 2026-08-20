using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement
{
	// Token: 0x02000122 RID: 290
	public class ClanCardSelectionPopupItemPropertyVM : ViewModel
	{
		// Token: 0x06001A66 RID: 6758 RVA: 0x00063F1F File Offset: 0x0006211F
		public ClanCardSelectionPopupItemPropertyVM(in ClanCardSelectionItemPropertyInfo info)
		{
			this._titleText = info.Title;
			this._valueText = info.Value;
		}

		// Token: 0x06001A67 RID: 6759 RVA: 0x00063F40 File Offset: 0x00062140
		public override void RefreshValues()
		{
			base.RefreshValues();
			TextObject titleText = this._titleText;
			this.Title = (((titleText != null) ? titleText.ToString() : null) ?? string.Empty);
			TextObject valueText = this._valueText;
			this.Value = (((valueText != null) ? valueText.ToString() : null) ?? string.Empty);
		}

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x06001A68 RID: 6760 RVA: 0x00063F95 File Offset: 0x00062195
		// (set) Token: 0x06001A69 RID: 6761 RVA: 0x00063F9D File Offset: 0x0006219D
		[DataSourceProperty]
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				if (value != this._title)
				{
					this._title = value;
					base.OnPropertyChangedWithValue<string>(value, "Title");
				}
			}
		}

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06001A6A RID: 6762 RVA: 0x00063FC0 File Offset: 0x000621C0
		// (set) Token: 0x06001A6B RID: 6763 RVA: 0x00063FC8 File Offset: 0x000621C8
		[DataSourceProperty]
		public string Value
		{
			get
			{
				return this._value;
			}
			set
			{
				if (value != this._value)
				{
					this._value = value;
					base.OnPropertyChangedWithValue<string>(value, "Value");
				}
			}
		}

		// Token: 0x04000C17 RID: 3095
		private readonly TextObject _titleText;

		// Token: 0x04000C18 RID: 3096
		private readonly TextObject _valueText;

		// Token: 0x04000C19 RID: 3097
		private string _title;

		// Token: 0x04000C1A RID: 3098
		private string _value;
	}
}
