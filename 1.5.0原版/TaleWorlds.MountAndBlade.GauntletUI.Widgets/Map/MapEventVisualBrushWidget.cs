using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Map
{
	// Token: 0x02000118 RID: 280
	public class MapEventVisualBrushWidget : BrushWidget
	{
		// Token: 0x06000EDE RID: 3806 RVA: 0x0002909D File Offset: 0x0002729D
		public MapEventVisualBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000EDF RID: 3807 RVA: 0x000290B4 File Offset: 0x000272B4
		private void UpdateVisual(int type)
		{
			if (this._initialUpdate)
			{
				this.RegisterBrushStatesOfWidget();
				this._initialUpdate = false;
			}
			switch (type)
			{
			case 1:
				this.SetState("Raid");
				return;
			case 2:
				this.SetState("Siege");
				return;
			case 3:
				this.SetState("Battle");
				return;
			case 4:
				this.SetState("Rebellion");
				return;
			case 5:
				this.SetState("SallyOut");
				return;
			default:
				this.SetState("None");
				return;
			}
		}

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06000EE0 RID: 3808 RVA: 0x0002913B File Offset: 0x0002733B
		// (set) Token: 0x06000EE1 RID: 3809 RVA: 0x00029143 File Offset: 0x00027343
		[Editor(false)]
		public int MapEventType
		{
			get
			{
				return this._mapEventType;
			}
			set
			{
				if (this._mapEventType != value)
				{
					this._mapEventType = value;
					this.UpdateVisual(value);
				}
			}
		}

		// Token: 0x040006C3 RID: 1731
		private bool _initialUpdate = true;

		// Token: 0x040006C4 RID: 1732
		private int _mapEventType = -1;
	}
}
