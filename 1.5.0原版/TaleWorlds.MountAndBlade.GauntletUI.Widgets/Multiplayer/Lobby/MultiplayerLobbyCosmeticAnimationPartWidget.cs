using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby
{
	// Token: 0x020000A2 RID: 162
	public class MultiplayerLobbyCosmeticAnimationPartWidget : Widget
	{
		// Token: 0x060008C3 RID: 2243 RVA: 0x00019481 File Offset: 0x00017681
		public MultiplayerLobbyCosmeticAnimationPartWidget(UIContext context) : base(context)
		{
			this.StopAnimation();
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x00019490 File Offset: 0x00017690
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!this._isAnimationPlaying)
			{
				return;
			}
			if (this._alphaChangeTimeElapsed >= this._alphaChangeDuration)
			{
				this.InvertAnimationDirection();
				this.InitializeAnimationParameters();
			}
			this._currentAlpha = MathF.Lerp(this._currentAlpha, this._targetAlpha, this._alphaChangeTimeElapsed / this._alphaChangeDuration, 1E-05f);
			base.AlphaFactor = this._currentAlpha;
			this._alphaChangeTimeElapsed += dt;
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x0001950A File Offset: 0x0001770A
		public void InitializeAnimationParameters()
		{
			this._currentAlpha = this._minAlpha;
			this._targetAlpha = this._maxAlpha;
			this._alphaChangeTimeElapsed = 0f;
			base.AlphaFactor = this._currentAlpha;
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x0001953C File Offset: 0x0001773C
		private void InvertAnimationDirection()
		{
			float minAlpha = this._minAlpha;
			this._minAlpha = this._maxAlpha;
			this._maxAlpha = minAlpha;
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x00019563 File Offset: 0x00017763
		public void StartAnimation(float alphaChangeDuration, float minAlpha, float maxAlpha)
		{
			this._alphaChangeDuration = alphaChangeDuration;
			this._minAlpha = minAlpha;
			this._maxAlpha = maxAlpha;
			this.InitializeAnimationParameters();
			this._isAnimationPlaying = true;
			base.IsVisible = true;
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x0001958E File Offset: 0x0001778E
		public void StopAnimation()
		{
			this.InitializeAnimationParameters();
			this._isAnimationPlaying = false;
			base.IsVisible = false;
		}

		// Token: 0x040003F4 RID: 1012
		private float _alphaChangeDuration;

		// Token: 0x040003F5 RID: 1013
		private float _minAlpha;

		// Token: 0x040003F6 RID: 1014
		private float _maxAlpha;

		// Token: 0x040003F7 RID: 1015
		private float _currentAlpha;

		// Token: 0x040003F8 RID: 1016
		private float _targetAlpha;

		// Token: 0x040003F9 RID: 1017
		private float _alphaChangeTimeElapsed;

		// Token: 0x040003FA RID: 1018
		private bool _isAnimationPlaying;
	}
}
