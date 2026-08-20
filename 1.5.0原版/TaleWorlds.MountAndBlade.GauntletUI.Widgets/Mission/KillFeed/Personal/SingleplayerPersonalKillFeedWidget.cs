using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission.KillFeed.Personal
{
	// Token: 0x020000FC RID: 252
	public class SingleplayerPersonalKillFeedWidget : Widget
	{
		// Token: 0x06000D75 RID: 3445 RVA: 0x00024FD7 File Offset: 0x000231D7
		public SingleplayerPersonalKillFeedWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x00024FEC File Offset: 0x000231EC
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (this._normalWidgetHeight <= 0f && base.ChildCount > 1)
			{
				this._normalWidgetHeight = base.GetChild(0).SuggestedHeight;
			}
			for (int i = 0; i < base.ChildCount; i++)
			{
				Widget child = base.GetChild(i);
				child.PositionYOffset = Mathf.Lerp(child.PositionYOffset, this.GetVerticalPositionOfChildByIndex(i), 0.2f);
			}
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x0002505C File Offset: 0x0002325C
		protected override void OnChildAdded(Widget child)
		{
			base.OnChildAdded(child);
			child.PositionYOffset = this.GetVerticalPositionOfChildByIndex(child.GetSiblingIndex());
			this.UpdateSpeedModifiers();
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x0002507D File Offset: 0x0002327D
		private float GetVerticalPositionOfChildByIndex(int indexOfChild)
		{
			return -1f * this._normalWidgetHeight * (float)(base.ChildCount - indexOfChild - 1);
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x00025098 File Offset: 0x00023298
		private void UpdateSpeedModifiers()
		{
			for (int i = 0; i < base.ChildCount; i++)
			{
				SingleplayerPersonalKillFeedItemWidget singleplayerPersonalKillFeedItemWidget = base.GetChild(i) as SingleplayerPersonalKillFeedItemWidget;
				float speedModifier = MathF.Pow((float)(base.ChildCount - i), 0.33f);
				singleplayerPersonalKillFeedItemWidget.SetSpeedModifier(speedModifier);
			}
		}

		// Token: 0x04000615 RID: 1557
		private float _normalWidgetHeight = -1f;
	}
}
