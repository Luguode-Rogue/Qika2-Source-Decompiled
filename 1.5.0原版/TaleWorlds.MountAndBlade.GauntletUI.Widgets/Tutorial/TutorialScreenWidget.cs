using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Tutorial
{
	// Token: 0x02000050 RID: 80
	public class TutorialScreenWidget : Widget
	{
		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000457 RID: 1111 RVA: 0x0000DFB4 File Offset: 0x0000C1B4
		// (set) Token: 0x06000458 RID: 1112 RVA: 0x0000DFBC File Offset: 0x0000C1BC
		public TutorialPanelImageWidget LeftItem { get; set; }

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x0000DFC5 File Offset: 0x0000C1C5
		// (set) Token: 0x0600045A RID: 1114 RVA: 0x0000DFCD File Offset: 0x0000C1CD
		public TutorialPanelImageWidget RightItem { get; set; }

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x0000DFD6 File Offset: 0x0000C1D6
		// (set) Token: 0x0600045C RID: 1116 RVA: 0x0000DFDE File Offset: 0x0000C1DE
		public TutorialPanelImageWidget BottomItem { get; set; }

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x0000DFE7 File Offset: 0x0000C1E7
		// (set) Token: 0x0600045E RID: 1118 RVA: 0x0000DFEF File Offset: 0x0000C1EF
		public TutorialPanelImageWidget TopItem { get; set; }

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x0000DFF8 File Offset: 0x0000C1F8
		// (set) Token: 0x06000460 RID: 1120 RVA: 0x0000E000 File Offset: 0x0000C200
		public TutorialPanelImageWidget LeftTopItem { get; set; }

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x0000E009 File Offset: 0x0000C209
		// (set) Token: 0x06000462 RID: 1122 RVA: 0x0000E011 File Offset: 0x0000C211
		public TutorialPanelImageWidget RightTopItem { get; set; }

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x0000E01A File Offset: 0x0000C21A
		// (set) Token: 0x06000464 RID: 1124 RVA: 0x0000E022 File Offset: 0x0000C222
		public TutorialPanelImageWidget LeftBottomItem { get; set; }

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000465 RID: 1125 RVA: 0x0000E02B File Offset: 0x0000C22B
		// (set) Token: 0x06000466 RID: 1126 RVA: 0x0000E033 File Offset: 0x0000C233
		public TutorialPanelImageWidget RightBottomItem { get; set; }

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x0000E03C File Offset: 0x0000C23C
		// (set) Token: 0x06000468 RID: 1128 RVA: 0x0000E044 File Offset: 0x0000C244
		public TutorialPanelImageWidget CenterItem { get; set; }

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x0000E04D File Offset: 0x0000C24D
		// (set) Token: 0x0600046A RID: 1130 RVA: 0x0000E055 File Offset: 0x0000C255
		public TutorialArrowWidget ArrowWidget { get; set; }

		// Token: 0x0600046B RID: 1131 RVA: 0x0000E05E File Offset: 0x0000C25E
		public TutorialScreenWidget(UIContext context) : base(context)
		{
			EventManager.UIEventManager.RegisterEvent<TutorialHighlightItemBrushWidget.HighlightElementToggledEvent>(new Action<TutorialHighlightItemBrushWidget.HighlightElementToggledEvent>(this.OnHighlightElementToggleEvent));
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x0000E080 File Offset: 0x0000C280
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!this._initalized)
			{
				this.LeftItem.boolPropertyChanged += this.OnTutorialItemPropertyChanged;
				this.RightItem.boolPropertyChanged += this.OnTutorialItemPropertyChanged;
				this.BottomItem.boolPropertyChanged += this.OnTutorialItemPropertyChanged;
				this.TopItem.boolPropertyChanged += this.OnTutorialItemPropertyChanged;
				this.LeftTopItem.boolPropertyChanged += this.OnTutorialItemPropertyChanged;
				this.RightTopItem.boolPropertyChanged += this.OnTutorialItemPropertyChanged;
				this.LeftBottomItem.boolPropertyChanged += this.OnTutorialItemPropertyChanged;
				this.RightBottomItem.boolPropertyChanged += this.OnTutorialItemPropertyChanged;
				this.CenterItem.boolPropertyChanged += this.OnTutorialItemPropertyChanged;
				this._initalized = true;
			}
			if (this._currentActiveHighligtFrame != null && this._currentActivePanelItem != null)
			{
				Tuple<Widget, Widget> leftAndRightElements = this.GetLeftAndRightElements();
				Tuple<Widget, Widget> topAndBottomElements = this.GetTopAndBottomElements();
				float num = leftAndRightElements.Item1.GlobalPosition.X + leftAndRightElements.Item1.Size.X;
				float x = leftAndRightElements.Item2.GlobalPosition.X;
				float y = topAndBottomElements.Item1.GlobalPosition.Y;
				float y2 = topAndBottomElements.Item2.GlobalPosition.Y;
				float width = MathF.Abs(num - x);
				float height = MathF.Abs(y - y2);
				this.ArrowWidget.ScaledPositionXOffset = num;
				this.ArrowWidget.ScaledPositionYOffset = y;
				this.ArrowWidget.SetArrowProperties(width, height, this.GetIsArrowDirectionIsDownwards(), this.GetIsArrowDirectionIsTowardsRight());
				this.ArrowWidget.IsVisible = true;
				return;
			}
			this.ArrowWidget.IsVisible = false;
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x0000E250 File Offset: 0x0000C450
		private bool GetIsArrowDirectionIsDownwards()
		{
			if (this._currentActiveHighligtFrame.GlobalPosition.Y < this._currentActivePanelItem.GlobalPosition.Y)
			{
				return this._currentActiveHighligtFrame.GlobalPosition.X < this._currentActivePanelItem.GlobalPosition.X;
			}
			return this._currentActivePanelItem.GlobalPosition.X < this._currentActiveHighligtFrame.GlobalPosition.X;
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x0000E2C4 File Offset: 0x0000C4C4
		private bool GetIsArrowDirectionIsTowardsRight()
		{
			return this._currentActiveHighligtFrame.GlobalPosition.X > this._currentActivePanelItem.GlobalPosition.X;
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x0000E2E8 File Offset: 0x0000C4E8
		private Tuple<Widget, Widget> GetLeftAndRightElements()
		{
			if (this._currentActiveHighligtFrame.GlobalPosition.X < this._currentActivePanelItem.GlobalPosition.X)
			{
				return new Tuple<Widget, Widget>(this._currentActiveHighligtFrame, this._currentActivePanelItem);
			}
			return new Tuple<Widget, Widget>(this._currentActivePanelItem, this._currentActiveHighligtFrame);
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x0000E33C File Offset: 0x0000C53C
		private Tuple<Widget, Widget> GetTopAndBottomElements()
		{
			if (this._currentActiveHighligtFrame.GlobalPosition.Y < this._currentActivePanelItem.GlobalPosition.Y)
			{
				return new Tuple<Widget, Widget>(this._currentActiveHighligtFrame, this._currentActivePanelItem);
			}
			return new Tuple<Widget, Widget>(this._currentActivePanelItem, this._currentActiveHighligtFrame);
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x0000E38E File Offset: 0x0000C58E
		private void OnTutorialItemPropertyChanged(PropertyOwnerObject widget, string propertyName, bool propertyValue)
		{
			if (propertyName == "IsDisabled")
			{
				if (propertyValue)
				{
					this._currentActivePanelItem = null;
					this.ArrowWidget.ResetFade();
					return;
				}
				this._currentActivePanelItem = (widget as TutorialPanelImageWidget);
				this.ArrowWidget.DisableFade();
			}
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x0000E3CA File Offset: 0x0000C5CA
		private void OnHighlightElementToggleEvent(TutorialHighlightItemBrushWidget.HighlightElementToggledEvent obj)
		{
			if (obj.IsEnabled)
			{
				this._currentActiveHighligtFrame = obj.HighlightFrameWidget;
				this.ArrowWidget.ResetFade();
				return;
			}
			this.ArrowWidget.DisableFade();
			this._currentActiveHighligtFrame = null;
		}

		// Token: 0x040001E1 RID: 481
		private bool _initalized;

		// Token: 0x040001E2 RID: 482
		private TutorialHighlightItemBrushWidget _currentActiveHighligtFrame;

		// Token: 0x040001E3 RID: 483
		private TutorialPanelImageWidget _currentActivePanelItem;
	}
}
