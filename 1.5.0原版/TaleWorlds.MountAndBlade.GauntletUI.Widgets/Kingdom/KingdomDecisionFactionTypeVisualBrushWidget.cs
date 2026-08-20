using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Kingdom
{
	// Token: 0x02000133 RID: 307
	public class KingdomDecisionFactionTypeVisualBrushWidget : BrushWidget
	{
		// Token: 0x06001000 RID: 4096 RVA: 0x0002C2F9 File Offset: 0x0002A4F9
		public KingdomDecisionFactionTypeVisualBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001001 RID: 4097 RVA: 0x0002C30D File Offset: 0x0002A50D
		private void SetVisualState(string type)
		{
			this.RegisterBrushStatesOfWidget();
			this.SetState(type);
		}

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x06001002 RID: 4098 RVA: 0x0002C31C File Offset: 0x0002A51C
		// (set) Token: 0x06001003 RID: 4099 RVA: 0x0002C324 File Offset: 0x0002A524
		[Editor(false)]
		public string FactionName
		{
			get
			{
				return this._factionName;
			}
			set
			{
				if (this._factionName != value)
				{
					this._factionName = value;
					base.OnPropertyChanged<string>(value, "FactionName");
					if (value != null)
					{
						this.SetVisualState(value);
					}
				}
			}
		}

		// Token: 0x04000742 RID: 1858
		private string _factionName = "";
	}
}
