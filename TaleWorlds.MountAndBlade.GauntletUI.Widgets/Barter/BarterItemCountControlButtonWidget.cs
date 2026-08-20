using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Barter
{
	// Token: 0x0200018D RID: 397
	public class BarterItemCountControlButtonWidget : ButtonWidget
	{
		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x06001494 RID: 5268 RVA: 0x00038100 File Offset: 0x00036300
		// (set) Token: 0x06001495 RID: 5269 RVA: 0x00038108 File Offset: 0x00036308
		public float IncreaseToHoldDelay { get; set; } = 1f;

		// Token: 0x06001496 RID: 5270 RVA: 0x00038111 File Offset: 0x00036311
		public BarterItemCountControlButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001497 RID: 5271 RVA: 0x00038128 File Offset: 0x00036328
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			this._totalTime += dt;
			if (base.IsPressed && this._clickStartTime + this.IncreaseToHoldDelay < this._totalTime)
			{
				base.EventFired("MoveOne", Array.Empty<object>());
			}
		}

		// Token: 0x06001498 RID: 5272 RVA: 0x00038177 File Offset: 0x00036377
		protected override void OnMousePressed()
		{
			base.OnMousePressed();
			this._clickStartTime = this._totalTime;
			base.EventFired("MoveOne", Array.Empty<object>());
		}

		// Token: 0x06001499 RID: 5273 RVA: 0x0003819B File Offset: 0x0003639B
		protected override void OnMouseReleased(bool isFromInput)
		{
			base.OnMouseReleased(isFromInput);
			this._clickStartTime = 0f;
		}

		// Token: 0x04000957 RID: 2391
		private float _clickStartTime;

		// Token: 0x04000958 RID: 2392
		private float _totalTime;
	}
}
