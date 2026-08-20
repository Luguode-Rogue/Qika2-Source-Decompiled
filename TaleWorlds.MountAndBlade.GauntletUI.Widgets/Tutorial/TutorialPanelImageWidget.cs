using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Tutorial
{
	// Token: 0x0200004F RID: 79
	public class TutorialPanelImageWidget : ImageWidget
	{
		// Token: 0x06000450 RID: 1104 RVA: 0x0000DE7C File Offset: 0x0000C07C
		public TutorialPanelImageWidget(UIContext context) : base(context)
		{
			base.UseGlobalTimeForAnimation = true;
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x0000DE8C File Offset: 0x0000C08C
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._animState == TutorialPanelImageWidget.AnimState.Start)
			{
				this._tickCount++;
				if (this._tickCount > 20)
				{
					this._animState = TutorialPanelImageWidget.AnimState.Starting;
					return;
				}
			}
			else if (this._animState == TutorialPanelImageWidget.AnimState.Starting)
			{
				BrushListPanel tutorialPanel = this.TutorialPanel;
				if (tutorialPanel != null)
				{
					tutorialPanel.BrushRenderer.RestartAnimation();
				}
				this._animState = TutorialPanelImageWidget.AnimState.Playing;
			}
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x0000DEEF File Offset: 0x0000C0EF
		protected override void OnConnectedToRoot()
		{
			base.OnConnectedToRoot();
			this.Initialize();
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x0000DF00 File Offset: 0x0000C100
		private void Initialize()
		{
			if (base.IsDisabled)
			{
				this.SetState("Disabled");
				this._animState = TutorialPanelImageWidget.AnimState.Idle;
				this._tickCount = 0;
			}
			else if (this._animState != TutorialPanelImageWidget.AnimState.Start)
			{
				this.SetState("Default");
				this._animState = TutorialPanelImageWidget.AnimState.Start;
				base.Context.TwoDimensionContext.PlaySound("panels/tutorial");
			}
			base.IsVisible = base.IsEnabled;
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x0000DF6C File Offset: 0x0000C16C
		protected override void RefreshState()
		{
			base.RefreshState();
			this.Initialize();
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x0000DF7A File Offset: 0x0000C17A
		// (set) Token: 0x06000456 RID: 1110 RVA: 0x0000DF82 File Offset: 0x0000C182
		[Editor(false)]
		public BrushListPanel TutorialPanel
		{
			get
			{
				return this._tutorialPanel;
			}
			set
			{
				if (this._tutorialPanel != value)
				{
					this._tutorialPanel = value;
					base.OnPropertyChanged<BrushListPanel>(value, "TutorialPanel");
					if (this._tutorialPanel != null)
					{
						this._tutorialPanel.UseGlobalTimeForAnimation = true;
					}
				}
			}
		}

		// Token: 0x040001D4 RID: 468
		private TutorialPanelImageWidget.AnimState _animState;

		// Token: 0x040001D5 RID: 469
		private int _tickCount;

		// Token: 0x040001D6 RID: 470
		private BrushListPanel _tutorialPanel;

		// Token: 0x020001AD RID: 429
		public enum AnimState
		{
			// Token: 0x040009E0 RID: 2528
			Idle,
			// Token: 0x040009E1 RID: 2529
			Start,
			// Token: 0x040009E2 RID: 2530
			Starting,
			// Token: 0x040009E3 RID: 2531
			Playing
		}
	}
}
