using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.HUD
{
	// Token: 0x020000C4 RID: 196
	public class HUDExtensionBrushWidget : BrushWidget
	{
		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000A39 RID: 2617 RVA: 0x0001CC33 File Offset: 0x0001AE33
		// (set) Token: 0x06000A3A RID: 2618 RVA: 0x0001CC3B File Offset: 0x0001AE3B
		public float AlphaChangeDuration { get; set; } = 0.15f;

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000A3B RID: 2619 RVA: 0x0001CC44 File Offset: 0x0001AE44
		// (set) Token: 0x06000A3C RID: 2620 RVA: 0x0001CC4C File Offset: 0x0001AE4C
		public float OrderEnabledAlpha { get; set; } = 0.3f;

		// Token: 0x06000A3D RID: 2621 RVA: 0x0001CC55 File Offset: 0x0001AE55
		public HUDExtensionBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x0001CC98 File Offset: 0x0001AE98
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._currentAlpha - this._targetAlpha > 1E-45f)
			{
				if (this._alphaChangeTimeElapsed < this.AlphaChangeDuration)
				{
					this._currentAlpha = MathF.Lerp(this._initialAlpha, this._targetAlpha, this._alphaChangeTimeElapsed / this.AlphaChangeDuration, 1E-05f);
					this.SetGlobalAlphaRecursively(this._currentAlpha);
					this._alphaChangeTimeElapsed += dt;
					return;
				}
			}
			else if (this._currentAlpha != this._targetAlpha)
			{
				this._currentAlpha = this._targetAlpha;
				this.SetGlobalAlphaRecursively(this._targetAlpha);
			}
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x0001CD38 File Offset: 0x0001AF38
		private void OnIsOrderEnabledChanged()
		{
			this._alphaChangeTimeElapsed = 0f;
			this._targetAlpha = (this.IsOrderActive ? this.OrderEnabledAlpha : 1f);
			this._initialAlpha = this._currentAlpha;
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000A40 RID: 2624 RVA: 0x0001CD6C File Offset: 0x0001AF6C
		// (set) Token: 0x06000A41 RID: 2625 RVA: 0x0001CD74 File Offset: 0x0001AF74
		[Editor(false)]
		public bool IsOrderActive
		{
			get
			{
				return this._isOrderActive;
			}
			set
			{
				if (this._isOrderActive != value)
				{
					this._isOrderActive = value;
					base.OnPropertyChanged(value, "IsOrderActive");
					this.OnIsOrderEnabledChanged();
				}
			}
		}

		// Token: 0x0400049F RID: 1183
		private float _alphaChangeTimeElapsed;

		// Token: 0x040004A0 RID: 1184
		private float _initialAlpha = 1f;

		// Token: 0x040004A1 RID: 1185
		private float _targetAlpha = 1f;

		// Token: 0x040004A2 RID: 1186
		private float _currentAlpha = 1f;

		// Token: 0x040004A3 RID: 1187
		private bool _isOrderActive;
	}
}
