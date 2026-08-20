using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.CharacterDeveloper
{
	// Token: 0x02000182 RID: 386
	public class SkillGridItemButtonWidget : ButtonWidget
	{
		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x06001426 RID: 5158 RVA: 0x000370CE File Offset: 0x000352CE
		// (set) Token: 0x06001427 RID: 5159 RVA: 0x000370D6 File Offset: 0x000352D6
		public Brush CannotLearnBrush { get; set; }

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x06001428 RID: 5160 RVA: 0x000370DF File Offset: 0x000352DF
		// (set) Token: 0x06001429 RID: 5161 RVA: 0x000370E7 File Offset: 0x000352E7
		public Brush CanLearnBrush { get; set; }

		// Token: 0x0600142A RID: 5162 RVA: 0x000370F0 File Offset: 0x000352F0
		public SkillGridItemButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600142B RID: 5163 RVA: 0x00037100 File Offset: 0x00035300
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			Widget focusLevelWidget = this.FocusLevelWidget;
			if (focusLevelWidget != null)
			{
				focusLevelWidget.SetState(this.CurrentFocusLevel.ToString());
			}
			if (this._isVisualsDirty)
			{
				base.Brush = (this.CanLearnSkill ? this.CanLearnBrush : this.CannotLearnBrush);
				this._isVisualsDirty = false;
			}
		}

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x0600142C RID: 5164 RVA: 0x0003715E File Offset: 0x0003535E
		// (set) Token: 0x0600142D RID: 5165 RVA: 0x00037166 File Offset: 0x00035366
		public Widget FocusLevelWidget
		{
			get
			{
				return this._focusLevelWidget;
			}
			set
			{
				if (this._focusLevelWidget != value)
				{
					this._focusLevelWidget = value;
					base.OnPropertyChanged<Widget>(value, "FocusLevelWidget");
				}
			}
		}

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x0600142E RID: 5166 RVA: 0x00037184 File Offset: 0x00035384
		// (set) Token: 0x0600142F RID: 5167 RVA: 0x0003718C File Offset: 0x0003538C
		public bool CanLearnSkill
		{
			get
			{
				return this._canLearnSkill;
			}
			set
			{
				if (this._canLearnSkill != value)
				{
					this._canLearnSkill = value;
					base.OnPropertyChanged(value, "CanLearnSkill");
					this._isVisualsDirty = true;
				}
			}
		}

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x06001430 RID: 5168 RVA: 0x000371B1 File Offset: 0x000353B1
		// (set) Token: 0x06001431 RID: 5169 RVA: 0x000371B9 File Offset: 0x000353B9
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

		// Token: 0x04000927 RID: 2343
		private bool _isVisualsDirty = true;

		// Token: 0x04000928 RID: 2344
		private Widget _focusLevelWidget;

		// Token: 0x04000929 RID: 2345
		private int _currentFocusLevel;

		// Token: 0x0400092A RID: 2346
		private bool _canLearnSkill;
	}
}
