using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission.KillFeed.General
{
	// Token: 0x020000FE RID: 254
	public class SingleplayerGeneralKillFeedWidget : Widget
	{
		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06000DA5 RID: 3493 RVA: 0x000255EE File Offset: 0x000237EE
		// (set) Token: 0x06000DA6 RID: 3494 RVA: 0x000255F6 File Offset: 0x000237F6
		public float VerticalPaddingAmount { get; set; } = 3f;

		// Token: 0x06000DA7 RID: 3495 RVA: 0x000255FF File Offset: 0x000237FF
		public SingleplayerGeneralKillFeedWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x00025620 File Offset: 0x00023820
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

		// Token: 0x06000DA9 RID: 3497 RVA: 0x00025690 File Offset: 0x00023890
		protected override void OnChildAdded(Widget child)
		{
			base.OnChildAdded(child);
			child.PositionYOffset = this.GetVerticalPositionOfChildByIndex(child.GetSiblingIndex());
			this.UpdateSpeedModifiers();
		}

		// Token: 0x06000DAA RID: 3498 RVA: 0x000256B1 File Offset: 0x000238B1
		private float GetVerticalPositionOfChildByIndex(int indexOfChild)
		{
			return (this._normalWidgetHeight + this.VerticalPaddingAmount) * (float)(base.ChildCount - indexOfChild - 1);
		}

		// Token: 0x06000DAB RID: 3499 RVA: 0x000256CC File Offset: 0x000238CC
		private void UpdateSpeedModifiers()
		{
			for (int i = 0; i < base.ChildCount; i++)
			{
				SingleplayerGeneralKillFeedItemWidget singleplayerGeneralKillFeedItemWidget = base.GetChild(i) as SingleplayerGeneralKillFeedItemWidget;
				float speedModifier = MathF.Pow((float)(base.ChildCount - i), 0.33f);
				singleplayerGeneralKillFeedItemWidget.SetSpeedModifier(speedModifier);
			}
		}

		// Token: 0x0400062B RID: 1579
		private float _normalWidgetHeight = -1f;
	}
}
