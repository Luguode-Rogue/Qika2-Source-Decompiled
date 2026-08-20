using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.HUD
{
	// Token: 0x020000C8 RID: 200
	public class ServerStatusItemBrushWidget : BrushWidget
	{
		// Token: 0x06000A8F RID: 2703 RVA: 0x0001DAD0 File Offset: 0x0001BCD0
		public ServerStatusItemBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x0001DAE0 File Offset: 0x0001BCE0
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!this._initialized)
			{
				this.RegisterBrushStatesOfWidget();
				this._initialized = true;
				this.OnStatusChange(this.Status);
			}
			if (Math.Abs(base.ReadOnlyBrush.GlobalAlphaFactor - this._currentAlphaTarget) > 0.001f)
			{
				this.SetGlobalAlphaRecursively(MathF.Lerp(base.ReadOnlyBrush.GlobalAlphaFactor, this._currentAlphaTarget, dt * 5f, 1E-05f));
			}
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x0001DB5B File Offset: 0x0001BD5B
		private void OnStatusChange(int value)
		{
			this.SetState(value.ToString());
			if (value == 0)
			{
				this._currentAlphaTarget = 0f;
				return;
			}
			if (value - 1 > 1)
			{
				return;
			}
			this._currentAlphaTarget = 1f;
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000A92 RID: 2706 RVA: 0x0001DB8B File Offset: 0x0001BD8B
		// (set) Token: 0x06000A93 RID: 2707 RVA: 0x0001DB93 File Offset: 0x0001BD93
		public int Status
		{
			get
			{
				return this._status;
			}
			set
			{
				if (value != this._status)
				{
					this._status = value;
					base.OnPropertyChanged(value, "Status");
					this.OnStatusChange(value);
				}
			}
		}

		// Token: 0x040004D2 RID: 1234
		private float _currentAlphaTarget;

		// Token: 0x040004D3 RID: 1235
		private bool _initialized;

		// Token: 0x040004D4 RID: 1236
		private int _status = -1;
	}
}
