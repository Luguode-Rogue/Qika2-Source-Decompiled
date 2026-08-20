using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.GauntletUI.ExtraWidgets;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Party
{
	// Token: 0x02000063 RID: 99
	public class PartyFormationDropdownWidget : DropdownWidget
	{
		// Token: 0x06000553 RID: 1363 RVA: 0x000101AB File Offset: 0x0000E3AB
		public PartyFormationDropdownWidget(UIContext context) : base(context)
		{
			base.DoNotHandleDropdownListPanel = true;
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x000101BB File Offset: 0x0000E3BB
		private void ListStateChangerUpdated()
		{
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x000101BD File Offset: 0x0000E3BD
		private void SeperatorStateChangerUpdated()
		{
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x000101C0 File Offset: 0x0000E3C0
		protected override void OpenPanel()
		{
			base.ListPanel.IsVisible = true;
			this.SeperatorStateChanger.IsVisible = true;
			this.ListStateChanger.Delay = this.SeperatorStateChanger.VisualDefinition.TransitionDuration;
			this.ListStateChanger.State = "Opened";
			this.ListStateChanger.Start();
			this.SeperatorStateChanger.Delay = 0f;
			this.SeperatorStateChanger.State = "Opened";
			this.SeperatorStateChanger.Start();
			base.Context.TwoDimensionContext.PlaySound("dropdown");
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x0001025C File Offset: 0x0000E45C
		protected override void ClosePanel()
		{
			this.ListStateChanger.Delay = 0f;
			this.ListStateChanger.State = "Closed";
			this.ListStateChanger.Start();
			this.SeperatorStateChanger.Delay = this.ListStateChanger.TargetWidget.VisualDefinition.TransitionDuration;
			this.SeperatorStateChanger.State = "Closed";
			this.SeperatorStateChanger.Start();
			base.Context.TwoDimensionContext.PlaySound("dropdown");
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000558 RID: 1368 RVA: 0x000102E4 File Offset: 0x0000E4E4
		// (set) Token: 0x06000559 RID: 1369 RVA: 0x000102EC File Offset: 0x0000E4EC
		[Editor(false)]
		public DelayedStateChanger SeperatorStateChanger
		{
			get
			{
				return this._seperatorStateChanger;
			}
			set
			{
				if (this._seperatorStateChanger != value)
				{
					this._seperatorStateChanger = value;
					base.OnPropertyChanged<DelayedStateChanger>(value, "SeperatorStateChanger");
					this.SeperatorStateChangerUpdated();
				}
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x0600055A RID: 1370 RVA: 0x00010310 File Offset: 0x0000E510
		// (set) Token: 0x0600055B RID: 1371 RVA: 0x00010318 File Offset: 0x0000E518
		[Editor(false)]
		public DelayedStateChanger ListStateChanger
		{
			get
			{
				return this._listStateChanger;
			}
			set
			{
				if (this._listStateChanger != value)
				{
					this._listStateChanger = value;
					base.OnPropertyChanged<DelayedStateChanger>(value, "ListStateChanger");
					this.ListStateChangerUpdated();
				}
			}
		}

		// Token: 0x04000248 RID: 584
		private DelayedStateChanger _seperatorStateChanger;

		// Token: 0x04000249 RID: 585
		private DelayedStateChanger _listStateChanger;
	}
}
