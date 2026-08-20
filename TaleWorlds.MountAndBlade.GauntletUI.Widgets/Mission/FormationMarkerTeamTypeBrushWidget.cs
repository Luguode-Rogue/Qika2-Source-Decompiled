using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission
{
	// Token: 0x020000E0 RID: 224
	public class FormationMarkerTeamTypeBrushWidget : BrushWidget
	{
		// Token: 0x06000BA2 RID: 2978 RVA: 0x000208E0 File Offset: 0x0001EAE0
		public FormationMarkerTeamTypeBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x000208E9 File Offset: 0x0001EAE9
		private void UpdateState()
		{
			this.RegisterBrushStatesOfWidget();
			if (this.TeamType == 0)
			{
				this.SetState("Player");
				return;
			}
			if (this.TeamType == 1)
			{
				this.SetState("Ally");
				return;
			}
			this.SetState("Enemy");
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06000BA4 RID: 2980 RVA: 0x00020925 File Offset: 0x0001EB25
		// (set) Token: 0x06000BA5 RID: 2981 RVA: 0x0002092D File Offset: 0x0001EB2D
		public int TeamType
		{
			get
			{
				return this._teamType;
			}
			set
			{
				if (this._teamType != value)
				{
					this._teamType = value;
					base.OnPropertyChanged(value, "TeamType");
					this.UpdateState();
				}
			}
		}

		// Token: 0x0400053F RID: 1343
		private int _teamType;
	}
}
