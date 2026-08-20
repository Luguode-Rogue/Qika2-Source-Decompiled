using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.CharacterDeveloper
{
	// Token: 0x02000183 RID: 387
	public class SkillPointsContainerListPanel : ListPanel
	{
		// Token: 0x06001432 RID: 5170 RVA: 0x000371D7 File Offset: 0x000353D7
		public SkillPointsContainerListPanel(UIContext context) : base(context)
		{
		}

		// Token: 0x06001433 RID: 5171 RVA: 0x000371E0 File Offset: 0x000353E0
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			for (int i = 0; i < base.ChildCount; i++)
			{
				if (!this._initialized)
				{
					base.GetChild(i).RegisterBrushStatesOfWidget();
				}
				bool flag = this.CurrentFocusLevel >= i + 1;
				base.GetChild(i).SetState(flag ? "Full" : "Empty");
			}
			this._initialized = true;
		}

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x06001434 RID: 5172 RVA: 0x0003724A File Offset: 0x0003544A
		// (set) Token: 0x06001435 RID: 5173 RVA: 0x00037252 File Offset: 0x00035452
		public int CurrentFocusLevel
		{
			get
			{
				return this._currentFocusLevel;
			}
			set
			{
				if (this._currentFocusLevel != value)
				{
					this._currentFocusLevel = value;
					base.OnPropertyChanged(value, "CurrentFocusLevel");
				}
			}
		}

		// Token: 0x0400092B RID: 2347
		private bool _initialized;

		// Token: 0x0400092C RID: 2348
		private int _currentFocusLevel;
	}
}
