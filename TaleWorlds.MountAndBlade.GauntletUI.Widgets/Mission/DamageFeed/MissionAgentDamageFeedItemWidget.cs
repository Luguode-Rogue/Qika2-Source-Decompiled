using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission.DamageFeed
{
	// Token: 0x02000102 RID: 258
	public class MissionAgentDamageFeedItemWidget : Widget
	{
		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06000DDF RID: 3551 RVA: 0x0002630E File Offset: 0x0002450E
		// (set) Token: 0x06000DE0 RID: 3552 RVA: 0x00026316 File Offset: 0x00024516
		public float FadeInTime { get; set; } = 0.1f;

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06000DE1 RID: 3553 RVA: 0x0002631F File Offset: 0x0002451F
		// (set) Token: 0x06000DE2 RID: 3554 RVA: 0x00026327 File Offset: 0x00024527
		public float StayTime { get; set; } = 1.5f;

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06000DE3 RID: 3555 RVA: 0x00026330 File Offset: 0x00024530
		// (set) Token: 0x06000DE4 RID: 3556 RVA: 0x00026338 File Offset: 0x00024538
		public float FadeOutTime { get; set; } = 0.3f;

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06000DE5 RID: 3557 RVA: 0x00026341 File Offset: 0x00024541
		// (set) Token: 0x06000DE6 RID: 3558 RVA: 0x00026349 File Offset: 0x00024549
		public float TimeSinceCreation { get; private set; }

		// Token: 0x06000DE7 RID: 3559 RVA: 0x00026352 File Offset: 0x00024552
		public MissionAgentDamageFeedItemWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000DE8 RID: 3560 RVA: 0x00026387 File Offset: 0x00024587
		public void ShowFeed()
		{
			this._isShown = true;
		}

		// Token: 0x06000DE9 RID: 3561 RVA: 0x00026390 File Offset: 0x00024590
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (!this._isInitialized)
			{
				this.SetGlobalAlphaRecursively(0f);
				this._isInitialized = true;
			}
			if (this._isShown)
			{
				this.TimeSinceCreation += dt * this._speedModifier;
				if (this.TimeSinceCreation <= this.FadeInTime)
				{
					this.SetGlobalAlphaRecursively(Mathf.Lerp(base.AlphaFactor, 1f, this.TimeSinceCreation / this.FadeInTime));
					return;
				}
				if (this.TimeSinceCreation - this.FadeInTime <= this.StayTime)
				{
					this.SetGlobalAlphaRecursively(1f);
					return;
				}
				if (this.TimeSinceCreation - (this.FadeInTime + this.StayTime) <= this.FadeOutTime)
				{
					this.SetGlobalAlphaRecursively(Mathf.Lerp(base.AlphaFactor, 0f, (this.TimeSinceCreation - (this.FadeInTime + this.StayTime)) / this.FadeOutTime));
					if (base.AlphaFactor <= 0.1f)
					{
						base.EventFired("OnRemove", Array.Empty<object>());
						return;
					}
				}
				else
				{
					base.EventFired("OnRemove", Array.Empty<object>());
				}
			}
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x000264AC File Offset: 0x000246AC
		public void SetSpeedModifier(float newSpeed)
		{
			if (newSpeed > this._speedModifier)
			{
				this._speedModifier = newSpeed;
			}
		}

		// Token: 0x0400064B RID: 1611
		private float _speedModifier = 1f;

		// Token: 0x0400064D RID: 1613
		private bool _isInitialized;

		// Token: 0x0400064E RID: 1614
		private bool _isShown;
	}
}
