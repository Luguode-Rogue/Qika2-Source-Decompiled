using System;
using System.Collections.Generic;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Scoreboard
{
	// Token: 0x0200005A RID: 90
	public class ScoreboardSkillItemHoverToggleWidget : HoverToggleWidget
	{
		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060004F3 RID: 1267 RVA: 0x0000F6FC File Offset: 0x0000D8FC
		// (set) Token: 0x060004F4 RID: 1268 RVA: 0x0000F704 File Offset: 0x0000D904
		public ScoreboardGainedSkillsListPanel SkillsShowWidget { get; set; }

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x0000F70D File Offset: 0x0000D90D
		// (set) Token: 0x060004F6 RID: 1270 RVA: 0x0000F715 File Offset: 0x0000D915
		public ListPanel GainedSkillsList { get; set; }

		// Token: 0x060004F7 RID: 1271 RVA: 0x0000F71E File Offset: 0x0000D91E
		public ScoreboardSkillItemHoverToggleWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x0000F727 File Offset: 0x0000D927
		public List<Widget> GetAllSkillWidgets()
		{
			return this.GainedSkillsList.Children;
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x0000F734 File Offset: 0x0000D934
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (base.IsOverWidget && !this._isHoverBeginHandled)
			{
				this.SkillsShowWidget.SetCurrentUnit(this);
				this._isHoverBeginHandled = true;
				this._isHoverEndHandled = true;
				return;
			}
			if (!base.IsOverWidget && this._isHoverEndHandled)
			{
				this.SkillsShowWidget.SetCurrentUnit(null);
				this._isHoverEndHandled = false;
				this._isHoverBeginHandled = false;
			}
		}

		// Token: 0x0400021F RID: 543
		private bool _isHoverEndHandled;

		// Token: 0x04000220 RID: 544
		private bool _isHoverBeginHandled;
	}
}
