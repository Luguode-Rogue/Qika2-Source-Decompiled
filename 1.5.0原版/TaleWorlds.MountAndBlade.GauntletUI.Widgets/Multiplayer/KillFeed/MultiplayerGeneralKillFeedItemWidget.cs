using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.KillFeed
{
	// Token: 0x020000BF RID: 191
	public class MultiplayerGeneralKillFeedItemWidget : Widget
	{
		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000A03 RID: 2563 RVA: 0x0001C1A9 File Offset: 0x0001A3A9
		// (set) Token: 0x06000A04 RID: 2564 RVA: 0x0001C1B1 File Offset: 0x0001A3B1
		public float TimeSinceCreation { get; private set; }

		// Token: 0x06000A05 RID: 2565 RVA: 0x0001C1BA File Offset: 0x0001A3BA
		public MultiplayerGeneralKillFeedItemWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x0001C1D0 File Offset: 0x0001A3D0
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (!this._initialized)
			{
				this.SetGlobalAlphaRecursively(0f);
				this._initialized = true;
			}
			this.TimeSinceCreation += dt * this._speedModifier;
			if (this.TimeSinceCreation <= 0.15f)
			{
				this.SetGlobalAlphaRecursively(Mathf.Lerp(base.AlphaFactor, 1f, this.TimeSinceCreation / 0.15f));
				return;
			}
			if (this.TimeSinceCreation - 0.15f <= 3.5f)
			{
				this.SetGlobalAlphaRecursively(1f);
				return;
			}
			if (this.TimeSinceCreation - 3.65f <= 1f)
			{
				this.SetGlobalAlphaRecursively(Mathf.Lerp(base.AlphaFactor, 0f, (this.TimeSinceCreation - 3.65f) / 1f));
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

		// Token: 0x06000A07 RID: 2567 RVA: 0x0001C2CB File Offset: 0x0001A4CB
		public void SetSpeedModifier(float newSpeed)
		{
			if (newSpeed > this._speedModifier)
			{
				this._speedModifier = newSpeed;
			}
		}

		// Token: 0x04000484 RID: 1156
		private const float FadeInTime = 0.15f;

		// Token: 0x04000485 RID: 1157
		private const float StayTime = 3.5f;

		// Token: 0x04000486 RID: 1158
		private const float FadeOutTime = 1f;

		// Token: 0x04000487 RID: 1159
		private float _speedModifier = 1f;

		// Token: 0x04000489 RID: 1161
		private bool _initialized;
	}
}
