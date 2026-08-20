using System;
using System.Collections.Generic;

namespace TaleWorlds.GauntletUI.BaseTypes
{
	// Token: 0x02000053 RID: 83
	public class ButtonWidget : ImageWidget
	{
		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x00017667 File Offset: 0x00015867
		// (set) Token: 0x06000594 RID: 1428 RVA: 0x0001766F File Offset: 0x0001586F
		[Editor(false)]
		public ButtonType ButtonType
		{
			get
			{
				return this._buttonType;
			}
			set
			{
				if (this._buttonType != value)
				{
					this._buttonType = value;
					this.Refresh();
				}
			}
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x00017687 File Offset: 0x00015887
		protected override bool OnPreviewMousePressed()
		{
			base.OnPreviewMousePressed();
			return true;
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x00017694 File Offset: 0x00015894
		protected override void RefreshState()
		{
			base.RefreshState();
			if (!base.OverrideDefaultStateSwitchingEnabled)
			{
				if (base.IsDisabled)
				{
					this.SetState("Disabled");
				}
				else if (this.IsSelected && this.DominantSelectedState)
				{
					this.SetState("Selected");
				}
				else if (base.IsPressed)
				{
					this.SetState("Pressed");
				}
				else if (base.IsHovered)
				{
					this.SetState("Hovered");
				}
				else if (this.IsSelected && !this.DominantSelectedState)
				{
					this.SetState("Selected");
				}
				else
				{
					this.SetState("Default");
				}
			}
			if (base.UpdateChildrenStates)
			{
				for (int i = 0; i < base.ChildCount; i++)
				{
					Widget child = base.GetChild(i);
					if (!(child is ImageWidget) || !((ImageWidget)child).OverrideDefaultStateSwitchingEnabled)
					{
						child.SetState(base.CurrentState);
					}
				}
			}
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x00017778 File Offset: 0x00015978
		private void Refresh()
		{
			if (this.IsToggle)
			{
				this.ShowHideToggle();
			}
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x00017788 File Offset: 0x00015988
		private void ShowHideToggle()
		{
			if (this.ToggleIndicator != null)
			{
				if (this._isSelected)
				{
					this.ToggleIndicator.Show();
					return;
				}
				this.ToggleIndicator.Hide();
			}
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x000177B1 File Offset: 0x000159B1
		public ButtonWidget(UIContext context) : base(context)
		{
			base.FrictionEnabled = true;
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x000177D4 File Offset: 0x000159D4
		protected internal override void OnMousePressed()
		{
			if (this._clickState == ButtonWidget.ButtonClickState.None)
			{
				this._clickState = ButtonWidget.ButtonClickState.HandlingClick;
				base.IsPressed = true;
				if (!base.DoNotPassEventsToChildren)
				{
					for (int i = 0; i < base.ChildCount; i++)
					{
						Widget child = base.GetChild(i);
						if (child != null)
						{
							child.IsPressed = true;
						}
					}
				}
			}
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x00017824 File Offset: 0x00015A24
		protected internal override void OnMouseReleased(bool isFromInput)
		{
			if (this._clickState == ButtonWidget.ButtonClickState.HandlingClick)
			{
				this._clickState = ButtonWidget.ButtonClickState.None;
				base.IsPressed = false;
				if (!base.DoNotPassEventsToChildren)
				{
					for (int i = 0; i < base.ChildCount; i++)
					{
						Widget child = base.GetChild(i);
						if (child != null)
						{
							child.IsPressed = false;
						}
					}
				}
				if (this.IsPointInsideMeasuredAreaAndCheckIfVisible() && isFromInput)
				{
					this.HandleClick();
				}
			}
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x00017883 File Offset: 0x00015A83
		private bool IsPointInsideMeasuredAreaAndCheckIfVisible()
		{
			return base.IsPointInsideMeasuredArea(base.EventManager.MousePosition) && base.IsRecursivelyVisible();
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x000178A4 File Offset: 0x00015AA4
		protected internal override void OnMouseAlternatePressed()
		{
			if (this._clickState == ButtonWidget.ButtonClickState.None)
			{
				this._clickState = ButtonWidget.ButtonClickState.HandlingAlternateClick;
				base.IsPressed = true;
				if (!base.DoNotPassEventsToChildren)
				{
					for (int i = 0; i < base.ChildCount; i++)
					{
						Widget child = base.GetChild(i);
						if (child != null)
						{
							child.IsPressed = true;
						}
					}
				}
			}
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x000178F4 File Offset: 0x00015AF4
		protected internal override void OnMouseAlternateReleased(bool isFromInput)
		{
			if (this._clickState == ButtonWidget.ButtonClickState.HandlingAlternateClick)
			{
				this._clickState = ButtonWidget.ButtonClickState.None;
				base.IsPressed = false;
				if (!base.DoNotPassEventsToChildren)
				{
					for (int i = 0; i < base.ChildCount; i++)
					{
						Widget child = base.GetChild(i);
						if (child != null)
						{
							child.IsPressed = false;
						}
					}
				}
				if (this.IsPointInsideMeasuredAreaAndCheckIfVisible() && isFromInput)
				{
					this.HandleAlternateClick();
				}
			}
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x00017954 File Offset: 0x00015B54
		protected virtual void HandleClick()
		{
			foreach (Action<Widget> action in this.ClickEventHandlers)
			{
				action(this);
			}
			bool isSelected = this.IsSelected;
			if (this.IsToggle)
			{
				this.IsSelected = !this.IsSelected;
			}
			else if (this.IsRadio)
			{
				this.IsSelected = true;
				if (this.IsSelected && !isSelected && base.ParentWidget is Container)
				{
					(base.ParentWidget as Container).OnChildSelected(this);
				}
			}
			base.EventFired("Click", Array.Empty<object>());
			if (base.Context.EventManager.Time - this._lastClickTime < 0.5f)
			{
				base.EventFired("DoubleClick", Array.Empty<object>());
				return;
			}
			this._lastClickTime = base.Context.EventManager.Time;
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x00017A54 File Offset: 0x00015C54
		protected virtual void HandleAlternateClick()
		{
			base.EventFired("AlternateClick", Array.Empty<object>());
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x00017A66 File Offset: 0x00015C66
		public bool IsToggle
		{
			get
			{
				return this.ButtonType == ButtonType.Toggle;
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x00017A71 File Offset: 0x00015C71
		public bool IsRadio
		{
			get
			{
				return this.ButtonType == ButtonType.Radio;
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x00017A7C File Offset: 0x00015C7C
		// (set) Token: 0x060005A4 RID: 1444 RVA: 0x00017A84 File Offset: 0x00015C84
		[Editor(false)]
		public Widget ToggleIndicator
		{
			get
			{
				return this._toggleIndicator;
			}
			set
			{
				if (this._toggleIndicator != value)
				{
					this._toggleIndicator = value;
					this.Refresh();
				}
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x00017A9C File Offset: 0x00015C9C
		// (set) Token: 0x060005A6 RID: 1446 RVA: 0x00017AA4 File Offset: 0x00015CA4
		[Editor(false)]
		public bool IsSelected
		{
			get
			{
				return this._isSelected;
			}
			set
			{
				if (this._isSelected != value)
				{
					this._isSelected = value;
					this.Refresh();
					this.RefreshState();
					base.OnPropertyChanged(value, "IsSelected");
				}
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x00017ACE File Offset: 0x00015CCE
		// (set) Token: 0x060005A8 RID: 1448 RVA: 0x00017AD6 File Offset: 0x00015CD6
		[Editor(false)]
		public bool DominantSelectedState
		{
			get
			{
				return this._dominantSelectedState;
			}
			set
			{
				if (this._dominantSelectedState != value)
				{
					this._dominantSelectedState = value;
					base.OnPropertyChanged(value, "DominantSelectedState");
				}
			}
		}

		// Token: 0x040002A5 RID: 677
		protected const float _maxDoubleClickDeltaTimeInSeconds = 0.5f;

		// Token: 0x040002A6 RID: 678
		protected float _lastClickTime;

		// Token: 0x040002A7 RID: 679
		private ButtonWidget.ButtonClickState _clickState;

		// Token: 0x040002A8 RID: 680
		private ButtonType _buttonType;

		// Token: 0x040002A9 RID: 681
		public List<Action<Widget>> ClickEventHandlers = new List<Action<Widget>>();

		// Token: 0x040002AA RID: 682
		private Widget _toggleIndicator;

		// Token: 0x040002AB RID: 683
		private bool _isSelected;

		// Token: 0x040002AC RID: 684
		private bool _dominantSelectedState = true;

		// Token: 0x0200008F RID: 143
		private enum ButtonClickState
		{
			// Token: 0x0400047B RID: 1147
			None,
			// Token: 0x0400047C RID: 1148
			HandlingClick,
			// Token: 0x0400047D RID: 1149
			HandlingAlternateClick
		}
	}
}
