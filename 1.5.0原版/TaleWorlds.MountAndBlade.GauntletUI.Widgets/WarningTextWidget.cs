using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets
{
	// Token: 0x02000047 RID: 71
	public class WarningTextWidget : TextWidget
	{
		// Token: 0x060003FE RID: 1022 RVA: 0x0000C929 File Offset: 0x0000AB29
		public WarningTextWidget(UIContext context) : base(context)
		{
			base.UseGlobalTimeForAnimation = true;
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x0000C939 File Offset: 0x0000AB39
		// (set) Token: 0x06000400 RID: 1024 RVA: 0x0000C941 File Offset: 0x0000AB41
		[Editor(false)]
		public bool IsWarned
		{
			get
			{
				return this._isWarned;
			}
			set
			{
				if (this._isWarned != value)
				{
					this._isWarned = value;
					base.OnPropertyChanged(value, "IsWarned");
					this.SetState(this._isWarned ? "Warned" : "Default");
				}
			}
		}

		// Token: 0x040001A6 RID: 422
		private bool _isWarned;
	}
}
