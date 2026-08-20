using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Clan
{
	// Token: 0x02000177 RID: 375
	public class ClanWorkshopTypeVisualBrushWidget : BrushWidget
	{
		// Token: 0x0600138C RID: 5004 RVA: 0x00035385 File Offset: 0x00033585
		public ClanWorkshopTypeVisualBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600138D RID: 5005 RVA: 0x00035399 File Offset: 0x00033599
		private void SetVisualState(string type)
		{
			this.RegisterBrushStatesOfWidget();
			this.SetState(type);
		}

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x0600138E RID: 5006 RVA: 0x000353A8 File Offset: 0x000335A8
		// (set) Token: 0x0600138F RID: 5007 RVA: 0x000353B0 File Offset: 0x000335B0
		[Editor(false)]
		public string WorkshopType
		{
			get
			{
				return this._workshopType;
			}
			set
			{
				if (this._workshopType != value)
				{
					this._workshopType = value;
					base.OnPropertyChanged<string>(value, "WorkshopType");
					this.SetVisualState(value);
				}
			}
		}

		// Token: 0x040008D9 RID: 2265
		private string _workshopType = "";
	}
}
