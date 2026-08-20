using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.GameMenu
{
	// Token: 0x02000152 RID: 338
	public class GameMenuTroopSelectionItemButtonWidget : ButtonWidget
	{
		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x060011E5 RID: 4581 RVA: 0x00031C2D File Offset: 0x0002FE2D
		// (set) Token: 0x060011E6 RID: 4582 RVA: 0x00031C35 File Offset: 0x0002FE35
		public ButtonWidget AddButtonWidget { get; set; }

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x060011E7 RID: 4583 RVA: 0x00031C3E File Offset: 0x0002FE3E
		// (set) Token: 0x060011E8 RID: 4584 RVA: 0x00031C46 File Offset: 0x0002FE46
		public ButtonWidget RemoveButtonWidget { get; set; }

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x060011E9 RID: 4585 RVA: 0x00031C4F File Offset: 0x0002FE4F
		// (set) Token: 0x060011EA RID: 4586 RVA: 0x00031C57 File Offset: 0x0002FE57
		public Widget CheckmarkVisualWidget { get; set; }

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x060011EB RID: 4587 RVA: 0x00031C60 File Offset: 0x0002FE60
		// (set) Token: 0x060011EC RID: 4588 RVA: 0x00031C68 File Offset: 0x0002FE68
		public Widget AddRemoveControls { get; set; }

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x060011ED RID: 4589 RVA: 0x00031C71 File Offset: 0x0002FE71
		// (set) Token: 0x060011EE RID: 4590 RVA: 0x00031C79 File Offset: 0x0002FE79
		public Widget HeroHealthParent { get; set; }

		// Token: 0x060011EF RID: 4591 RVA: 0x00031C82 File Offset: 0x0002FE82
		public GameMenuTroopSelectionItemButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060011F0 RID: 4592 RVA: 0x00031C94 File Offset: 0x0002FE94
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!this._initialized)
			{
				this.AddButtonWidget.ClickEventHandlers.Add(new Action<Widget>(this.OnAdd));
				this.RemoveButtonWidget.ClickEventHandlers.Add(new Action<Widget>(this.OnRemove));
				this._initialized = true;
			}
			if (this._isDirty)
			{
				this.Refresh();
			}
		}

		// Token: 0x060011F1 RID: 4593 RVA: 0x00031CFD File Offset: 0x0002FEFD
		private void OnRemove(Widget obj)
		{
			base.EventFired("Remove", Array.Empty<object>());
			this.Refresh();
		}

		// Token: 0x060011F2 RID: 4594 RVA: 0x00031D15 File Offset: 0x0002FF15
		private void OnAdd(Widget obj)
		{
			base.EventFired("Add", Array.Empty<object>());
			this.Refresh();
		}

		// Token: 0x060011F3 RID: 4595 RVA: 0x00031D2D File Offset: 0x0002FF2D
		protected override void HandleClick()
		{
			base.HandleClick();
			if (this.CurrentAmount == 0)
			{
				base.EventFired("Add", Array.Empty<object>());
			}
			else
			{
				base.EventFired("Remove", Array.Empty<object>());
			}
			this.Refresh();
		}

		// Token: 0x060011F4 RID: 4596 RVA: 0x00031D68 File Offset: 0x0002FF68
		private void Refresh()
		{
			if (this.CheckmarkVisualWidget == null || this.AddRemoveControls == null || this.AddButtonWidget == null || this.RemoveButtonWidget == null)
			{
				return;
			}
			if (this.MaxAmount == 0)
			{
				base.DoNotAcceptEvents = false;
				base.DoNotPassEventsToChildren = true;
				this.CheckmarkVisualWidget.IsHidden = (this.CurrentAmount == 0);
				this.AddRemoveControls.IsHidden = true;
				this.AddButtonWidget.IsHidden = true;
				this.RemoveButtonWidget.IsHidden = true;
				base.IsDisabled = true;
				base.DominantSelectedState = this.IsLocked;
				this.HeroHealthParent.IsHidden = !this.IsTroopHero;
				if (this.IsLocked)
				{
					base.IsDisabled = (this.CurrentAmount <= 0);
					base.DoNotPassEventsToChildren = true;
					base.DoNotAcceptEvents = true;
				}
			}
			else if (this.MaxAmount == 1)
			{
				base.DoNotAcceptEvents = false;
				base.DoNotPassEventsToChildren = true;
				this.CheckmarkVisualWidget.IsHidden = (this.CurrentAmount == 0);
				this.AddRemoveControls.IsHidden = true;
				this.AddButtonWidget.IsHidden = true;
				this.RemoveButtonWidget.IsHidden = true;
				base.IsDisabled = ((this.IsRosterFull && this.CurrentAmount <= 0) || this.IsLocked);
				base.DominantSelectedState = this.IsLocked;
				this.HeroHealthParent.IsHidden = !this.IsTroopHero;
				if (this.IsLocked)
				{
					base.IsDisabled = (this.CurrentAmount <= 0);
					base.DoNotPassEventsToChildren = true;
					base.DoNotAcceptEvents = true;
				}
			}
			else
			{
				base.DoNotAcceptEvents = true;
				base.DoNotPassEventsToChildren = false;
				this.CheckmarkVisualWidget.IsHidden = true;
				this.AddRemoveControls.IsHidden = false;
				this.HeroHealthParent.IsHidden = true;
				this.AddButtonWidget.IsHidden = false;
				this.RemoveButtonWidget.IsHidden = false;
				this.AddButtonWidget.IsDisabled = (this.IsRosterFull || this.CurrentAmount >= this.MaxAmount);
				this.RemoveButtonWidget.IsDisabled = (this.CurrentAmount <= 0);
				if (this.IsLocked)
				{
					base.IsDisabled = false;
					base.DoNotPassEventsToChildren = true;
					base.DoNotAcceptEvents = true;
				}
			}
			base.GamepadNavigationIndex = (this.AddRemoveControls.IsVisible ? -1 : 0);
		}

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x060011F5 RID: 4597 RVA: 0x00031FBC File Offset: 0x000301BC
		// (set) Token: 0x060011F6 RID: 4598 RVA: 0x00031FC4 File Offset: 0x000301C4
		public bool IsRosterFull
		{
			get
			{
				return this._isRosterFull;
			}
			set
			{
				if (this._isRosterFull != value)
				{
					this._isRosterFull = value;
					base.OnPropertyChanged(value, "IsRosterFull");
					this._isDirty = true;
				}
			}
		}

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x060011F7 RID: 4599 RVA: 0x00031FE9 File Offset: 0x000301E9
		// (set) Token: 0x060011F8 RID: 4600 RVA: 0x00031FF1 File Offset: 0x000301F1
		public bool IsLocked
		{
			get
			{
				return this._isLocked;
			}
			set
			{
				if (this._isLocked != value)
				{
					this._isLocked = value;
					base.OnPropertyChanged(value, "IsLocked");
					this._isDirty = true;
				}
			}
		}

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x060011F9 RID: 4601 RVA: 0x00032016 File Offset: 0x00030216
		// (set) Token: 0x060011FA RID: 4602 RVA: 0x0003201E File Offset: 0x0003021E
		public bool IsTroopHero
		{
			get
			{
				return this._isTroopHero;
			}
			set
			{
				if (this._isTroopHero != value)
				{
					this._isTroopHero = value;
					base.OnPropertyChanged(value, "IsTroopHero");
					this._isDirty = true;
				}
			}
		}

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x060011FB RID: 4603 RVA: 0x00032043 File Offset: 0x00030243
		// (set) Token: 0x060011FC RID: 4604 RVA: 0x0003204B File Offset: 0x0003024B
		public int CurrentAmount
		{
			get
			{
				return this._currentAmount;
			}
			set
			{
				if (this._currentAmount != value)
				{
					this._currentAmount = value;
					base.OnPropertyChanged(value, "CurrentAmount");
					this._isDirty = true;
				}
			}
		}

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x060011FD RID: 4605 RVA: 0x00032070 File Offset: 0x00030270
		// (set) Token: 0x060011FE RID: 4606 RVA: 0x00032078 File Offset: 0x00030278
		public int MaxAmount
		{
			get
			{
				return this._maxAmount;
			}
			set
			{
				if (this._maxAmount != value)
				{
					this._maxAmount = value;
					base.OnPropertyChanged(value, "MaxAmount");
					this._isDirty = true;
				}
			}
		}

		// Token: 0x0400082B RID: 2091
		private bool _initialized;

		// Token: 0x0400082C RID: 2092
		private bool _isDirty = true;

		// Token: 0x0400082D RID: 2093
		private int _maxAmount;

		// Token: 0x0400082E RID: 2094
		private int _currentAmount;

		// Token: 0x0400082F RID: 2095
		private bool _isRosterFull;

		// Token: 0x04000830 RID: 2096
		private bool _isLocked;

		// Token: 0x04000831 RID: 2097
		private bool _isTroopHero;
	}
}
