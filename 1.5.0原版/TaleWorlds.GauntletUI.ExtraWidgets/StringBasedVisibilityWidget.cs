using System;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.GauntletUI.ExtraWidgets
{
	// Token: 0x02000014 RID: 20
	public class StringBasedVisibilityWidget : Widget
	{
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000124 RID: 292 RVA: 0x00006AE1 File Offset: 0x00004CE1
		// (set) Token: 0x06000125 RID: 293 RVA: 0x00006AE9 File Offset: 0x00004CE9
		public StringBasedVisibilityWidget.WatchTypes WatchType { get; set; }

		// Token: 0x06000126 RID: 294 RVA: 0x00006AF2 File Offset: 0x00004CF2
		public StringBasedVisibilityWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00006AFB File Offset: 0x00004CFB
		// (set) Token: 0x06000128 RID: 296 RVA: 0x00006B04 File Offset: 0x00004D04
		[Editor(false)]
		public string FirstString
		{
			get
			{
				return this._firstString;
			}
			set
			{
				if (this._firstString != value)
				{
					this._firstString = value;
					base.OnPropertyChanged<string>(value, "FirstString");
					StringBasedVisibilityWidget.WatchTypes watchType = this.WatchType;
					if (watchType == StringBasedVisibilityWidget.WatchTypes.Equal)
					{
						base.IsVisible = string.Equals(value, this.SecondString, StringComparison.OrdinalIgnoreCase);
						return;
					}
					if (watchType != StringBasedVisibilityWidget.WatchTypes.NotEqual)
					{
						return;
					}
					base.IsVisible = !string.Equals(value, this.SecondString, StringComparison.OrdinalIgnoreCase);
				}
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000129 RID: 297 RVA: 0x00006B6B File Offset: 0x00004D6B
		// (set) Token: 0x0600012A RID: 298 RVA: 0x00006B74 File Offset: 0x00004D74
		[Editor(false)]
		public string SecondString
		{
			get
			{
				return this._secondString;
			}
			set
			{
				if (this._secondString != value)
				{
					this._secondString = value;
					base.OnPropertyChanged<string>(value, "SecondString");
					StringBasedVisibilityWidget.WatchTypes watchType = this.WatchType;
					if (watchType == StringBasedVisibilityWidget.WatchTypes.Equal)
					{
						base.IsVisible = string.Equals(value, this.FirstString, StringComparison.OrdinalIgnoreCase);
						return;
					}
					if (watchType != StringBasedVisibilityWidget.WatchTypes.NotEqual)
					{
						return;
					}
					base.IsVisible = !string.Equals(value, this.FirstString, StringComparison.OrdinalIgnoreCase);
				}
			}
		}

		// Token: 0x0400008A RID: 138
		private string _firstString;

		// Token: 0x0400008B RID: 139
		private string _secondString;

		// Token: 0x0200001E RID: 30
		public enum WatchTypes
		{
			// Token: 0x040000C8 RID: 200
			Equal,
			// Token: 0x040000C9 RID: 201
			NotEqual
		}
	}
}
