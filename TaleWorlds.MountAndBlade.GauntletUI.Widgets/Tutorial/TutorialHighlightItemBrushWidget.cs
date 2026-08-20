using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library.EventSystem;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Tutorial
{
	// Token: 0x0200004B RID: 75
	public class TutorialHighlightItemBrushWidget : BrushWidget
	{
		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x0000D063 File Offset: 0x0000B263
		// (set) Token: 0x06000422 RID: 1058 RVA: 0x0000D06B File Offset: 0x0000B26B
		public Widget CustomSizeSyncTarget { get; set; }

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x0000D074 File Offset: 0x0000B274
		// (set) Token: 0x06000424 RID: 1060 RVA: 0x0000D07C File Offset: 0x0000B27C
		public bool DoNotOverrideWidth { get; set; }

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x0000D085 File Offset: 0x0000B285
		// (set) Token: 0x06000426 RID: 1062 RVA: 0x0000D08D File Offset: 0x0000B28D
		public bool DoNotOverrideHeight { get; set; }

		// Token: 0x06000427 RID: 1063 RVA: 0x0000D096 File Offset: 0x0000B296
		public TutorialHighlightItemBrushWidget(UIContext context) : base(context)
		{
			base.UseGlobalTimeForAnimation = true;
			base.DoNotAcceptEvents = true;
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0000D0B0 File Offset: 0x0000B2B0
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._animState == TutorialHighlightItemBrushWidget.AnimState.Start)
			{
				this._animState = TutorialHighlightItemBrushWidget.AnimState.FirstFrame;
			}
			else if (this._animState == TutorialHighlightItemBrushWidget.AnimState.FirstFrame)
			{
				if (base.BrushRenderer.Brush == null)
				{
					this._animState = TutorialHighlightItemBrushWidget.AnimState.Start;
				}
				else
				{
					this._animState = TutorialHighlightItemBrushWidget.AnimState.Playing;
					base.BrushRenderer.RestartAnimation();
				}
			}
			if (this.IsHighlightEnabled && this._isDisabled)
			{
				this._isDisabled = false;
				this.SetState("Default");
			}
			else if (!this.IsHighlightEnabled && !this._isDisabled)
			{
				this.SetState("Disabled");
				this._isDisabled = true;
			}
			this.UpdateTargetSize();
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0000D154 File Offset: 0x0000B354
		private void UpdateTargetSize()
		{
			Widget widget = this.CustomSizeSyncTarget ?? base.ParentWidget;
			if (widget == null)
			{
				return;
			}
			bool flag;
			if (widget.HeightSizePolicy == SizePolicy.CoverChildren || widget.WidthSizePolicy == SizePolicy.CoverChildren)
			{
				if (!this.DoNotOverrideWidth)
				{
					base.WidthSizePolicy = SizePolicy.Fixed;
				}
				if (!this.DoNotOverrideHeight)
				{
					base.HeightSizePolicy = SizePolicy.Fixed;
				}
				flag = true;
			}
			else
			{
				base.WidthSizePolicy = SizePolicy.StretchToParent;
				base.HeightSizePolicy = SizePolicy.StretchToParent;
				flag = false;
			}
			if (flag && widget.Size.X > 1f && widget.Size.Y > 1f)
			{
				if (!this.DoNotOverrideWidth)
				{
					base.ScaledSuggestedWidth = widget.Size.X - 1f;
				}
				if (!this.DoNotOverrideHeight)
				{
					base.ScaledSuggestedHeight = widget.Size.Y - 1f;
				}
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x0000D21F File Offset: 0x0000B41F
		// (set) Token: 0x0600042B RID: 1067 RVA: 0x0000D228 File Offset: 0x0000B428
		[Editor(false)]
		public bool IsHighlightEnabled
		{
			get
			{
				return this._isHighlightEnabled;
			}
			set
			{
				if (this._isHighlightEnabled != value)
				{
					this._isHighlightEnabled = value;
					base.OnPropertyChanged(value, "IsHighlightEnabled");
					if (this.IsHighlightEnabled)
					{
						this._animState = TutorialHighlightItemBrushWidget.AnimState.Start;
					}
					base.IsVisible = value;
					TaleWorlds.GauntletUI.EventManager.UIEventManager.TriggerEvent<TutorialHighlightItemBrushWidget.HighlightElementToggledEvent>(new TutorialHighlightItemBrushWidget.HighlightElementToggledEvent(value, value ? this : null));
				}
			}
		}

		// Token: 0x040001BB RID: 443
		private TutorialHighlightItemBrushWidget.AnimState _animState;

		// Token: 0x040001BC RID: 444
		private bool _isDisabled;

		// Token: 0x040001BD RID: 445
		private bool _isHighlightEnabled;

		// Token: 0x020001A3 RID: 419
		public enum AnimState
		{
			// Token: 0x040009C0 RID: 2496
			Idle,
			// Token: 0x040009C1 RID: 2497
			Start,
			// Token: 0x040009C2 RID: 2498
			FirstFrame,
			// Token: 0x040009C3 RID: 2499
			Playing
		}

		// Token: 0x020001A4 RID: 420
		public class HighlightElementToggledEvent : EventBase
		{
			// Token: 0x17000763 RID: 1891
			// (get) Token: 0x06001505 RID: 5381 RVA: 0x0003990A File Offset: 0x00037B0A
			// (set) Token: 0x06001506 RID: 5382 RVA: 0x00039912 File Offset: 0x00037B12
			public bool IsEnabled { get; private set; }

			// Token: 0x17000764 RID: 1892
			// (get) Token: 0x06001507 RID: 5383 RVA: 0x0003991B File Offset: 0x00037B1B
			// (set) Token: 0x06001508 RID: 5384 RVA: 0x00039923 File Offset: 0x00037B23
			public TutorialHighlightItemBrushWidget HighlightFrameWidget { get; private set; }

			// Token: 0x06001509 RID: 5385 RVA: 0x0003992C File Offset: 0x00037B2C
			public HighlightElementToggledEvent(bool isEnabled, TutorialHighlightItemBrushWidget highlightFrameWidget)
			{
				this.IsEnabled = isEnabled;
				this.HighlightFrameWidget = highlightFrameWidget;
			}
		}
	}
}
