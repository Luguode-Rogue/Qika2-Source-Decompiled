using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.KillFeed
{
	// Token: 0x020000C2 RID: 194
	public class MultiplayerPersonalKillFeedWidget : Widget
	{
		// Token: 0x06000A30 RID: 2608 RVA: 0x0001CA9C File Offset: 0x0001AC9C
		public MultiplayerPersonalKillFeedWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x0001CAB0 File Offset: 0x0001ACB0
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

		// Token: 0x06000A32 RID: 2610 RVA: 0x0001CB20 File Offset: 0x0001AD20
		protected override void OnChildAdded(Widget child)
		{
			base.OnChildAdded(child);
			child.PositionYOffset = this.GetVerticalPositionOfChildByIndex(child.GetSiblingIndex());
			this.UpdateSpeedModifiers();
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x0001CB41 File Offset: 0x0001AD41
		private float GetVerticalPositionOfChildByIndex(int indexOfChild)
		{
			return -1f * this._normalWidgetHeight * (float)(base.ChildCount - indexOfChild - 1);
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x0001CB5C File Offset: 0x0001AD5C
		private void UpdateSpeedModifiers()
		{
			for (int i = 0; i < base.ChildCount; i++)
			{
				MultiplayerPersonalKillFeedItemWidget multiplayerPersonalKillFeedItemWidget = base.GetChild(i) as MultiplayerPersonalKillFeedItemWidget;
				float speedModifier = MathF.Pow((float)(base.ChildCount - i), 0.33f);
				multiplayerPersonalKillFeedItemWidget.SetSpeedModifier(speedModifier);
			}
		}

		// Token: 0x0400049B RID: 1179
		private float _normalWidgetHeight = -1f;
	}
}
