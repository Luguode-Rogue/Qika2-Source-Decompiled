using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets
{
	// Token: 0x02000024 RID: 36
	public class HintWidget : Widget
	{
		// Token: 0x060001E2 RID: 482 RVA: 0x00007352 File Offset: 0x00005552
		public HintWidget(UIContext context) : base(context)
		{
			base.IsDisabled = true;
			base.DoNotAcceptEvents = true;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00007369 File Offset: 0x00005569
		protected override void OnConnectedToRoot()
		{
			base.ParentWidget.EventFire += this.ParentWidgetEventFired;
			base.OnConnectedToRoot();
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00007388 File Offset: 0x00005588
		protected override void OnDisconnectedFromRoot()
		{
			base.ParentWidget.EventFire -= this.ParentWidgetEventFired;
			base.OnDisconnectedFromRoot();
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x000073A7 File Offset: 0x000055A7
		protected override void OnChildAdded(Widget child)
		{
			base.OnChildAdded(child);
			Debug.FailedAssert("HintWidget is not intended to be used as a parent widget!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.GauntletUI.Widgets\\HintWidget.cs", "OnChildAdded", 34);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x000073C8 File Offset: 0x000055C8
		private void ParentWidgetEventFired(Widget widget, string eventName, object[] args)
		{
			if (base.IsVisible)
			{
				if (eventName == "HoverBegin")
				{
					base.EventFired("HoverBegin", args);
					return;
				}
				if (eventName == "HoverEnd")
				{
					base.EventFired("HoverEnd", args);
					return;
				}
				if (eventName == "DragHoverBegin")
				{
					base.EventFired("DragHoverBegin", args);
					return;
				}
				if (eventName == "DragHoverEnd")
				{
					base.EventFired("DragHoverEnd", args);
				}
			}
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00007444 File Offset: 0x00005644
		protected override bool OnPreviewMousePressed()
		{
			return false;
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00007447 File Offset: 0x00005647
		protected override bool OnPreviewDragBegin()
		{
			return false;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000744A File Offset: 0x0000564A
		protected override bool OnPreviewDrop()
		{
			return false;
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000744D File Offset: 0x0000564D
		protected override bool OnPreviewMouseScroll()
		{
			return false;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00007450 File Offset: 0x00005650
		protected override bool OnPreviewMouseReleased()
		{
			return false;
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00007453 File Offset: 0x00005653
		protected override bool OnPreviewMouseMove()
		{
			return false;
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00007456 File Offset: 0x00005656
		protected override bool OnPreviewDragHover()
		{
			return false;
		}
	}
}
