using System;
using System.Collections.Generic;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission.DamageFeed
{
	// Token: 0x02000103 RID: 259
	public class MissionAgentDamageFeedWidget : Widget
	{
		// Token: 0x06000DEB RID: 3563 RVA: 0x000264BE File Offset: 0x000246BE
		public MissionAgentDamageFeedWidget(UIContext context) : base(context)
		{
			this._feedItemQueue = new Queue<MissionAgentDamageFeedItemWidget>();
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x000264DC File Offset: 0x000246DC
		protected override void OnChildAdded(Widget child)
		{
			base.OnChildAdded(child);
			MissionAgentDamageFeedItemWidget item = (MissionAgentDamageFeedItemWidget)child;
			this._feedItemQueue.Enqueue(item);
			this.UpdateSpeedModifiers();
		}

		// Token: 0x06000DED RID: 3565 RVA: 0x00026509 File Offset: 0x00024709
		protected override void OnBeforeChildRemoved(Widget child)
		{
			this._activeFeedItem = null;
			base.OnBeforeChildRemoved(child);
		}

		// Token: 0x06000DEE RID: 3566 RVA: 0x0002651C File Offset: 0x0002471C
		protected override void OnUpdate(float dt)
		{
			if (this._activeFeedItem == null && this._feedItemQueue.Count > 0)
			{
				MissionAgentDamageFeedItemWidget activeFeedItem = this._feedItemQueue.Dequeue();
				this._activeFeedItem = activeFeedItem;
				this._activeFeedItem.ShowFeed();
			}
		}

		// Token: 0x06000DEF RID: 3567 RVA: 0x00026560 File Offset: 0x00024760
		private void UpdateSpeedModifiers()
		{
			if (base.ChildCount > this._speedUpWidgetLimit)
			{
				float speedModifier = (float)(base.ChildCount - this._speedUpWidgetLimit) / 3f + 1f;
				for (int i = 0; i < base.ChildCount - this._speedUpWidgetLimit; i++)
				{
					((MissionAgentDamageFeedItemWidget)base.GetChild(i)).SetSpeedModifier(speedModifier);
				}
			}
		}

		// Token: 0x0400064F RID: 1615
		private int _speedUpWidgetLimit = 1;

		// Token: 0x04000650 RID: 1616
		private readonly Queue<MissionAgentDamageFeedItemWidget> _feedItemQueue;

		// Token: 0x04000651 RID: 1617
		private MissionAgentDamageFeedItemWidget _activeFeedItem;
	}
}
