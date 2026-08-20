using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.KillFeed
{
	// Token: 0x020000C0 RID: 192
	public class MultiplayerGeneralKillFeedWidget : Widget
	{
		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000A08 RID: 2568 RVA: 0x0001C2DD File Offset: 0x0001A4DD
		// (set) Token: 0x06000A09 RID: 2569 RVA: 0x0001C2E5 File Offset: 0x0001A4E5
		public float VerticalPaddingAmount { get; set; } = 3f;

		// Token: 0x06000A0A RID: 2570 RVA: 0x0001C2EE File Offset: 0x0001A4EE
		public MultiplayerGeneralKillFeedWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x0001C310 File Offset: 0x0001A510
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
				child.PositionYOffset = Mathf.Lerp(child.PositionYOffset, this.GetVerticalPositionOfChildByIndex(i), 0.35f);
			}
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x0001C380 File Offset: 0x0001A580
		protected override void OnChildAdded(Widget child)
		{
			base.OnChildAdded(child);
			child.PositionYOffset = this.GetVerticalPositionOfChildByIndex(child.GetSiblingIndex());
			this.UpdateSpeedModifiers();
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x0001C3A1 File Offset: 0x0001A5A1
		private float GetVerticalPositionOfChildByIndex(int indexOfChild)
		{
			return (this._normalWidgetHeight + this.VerticalPaddingAmount) * (float)(base.ChildCount - indexOfChild - 1);
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x0001C3BC File Offset: 0x0001A5BC
		private void UpdateSpeedModifiers()
		{
			for (int i = 0; i < base.ChildCount; i++)
			{
				MultiplayerGeneralKillFeedItemWidget multiplayerGeneralKillFeedItemWidget = base.GetChild(i) as MultiplayerGeneralKillFeedItemWidget;
				float speedModifier = MathF.Pow((float)(base.ChildCount - i), 0.33f);
				multiplayerGeneralKillFeedItemWidget.SetSpeedModifier(speedModifier);
			}
		}

		// Token: 0x0400048A RID: 1162
		private float _normalWidgetHeight = -1f;
	}
}
