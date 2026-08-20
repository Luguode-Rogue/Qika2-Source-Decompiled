using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer
{
	// Token: 0x02000088 RID: 136
	public class MultiplayerEndOfBattleScreenWidget : Widget
	{
		// Token: 0x060007A6 RID: 1958 RVA: 0x000166E2 File Offset: 0x000148E2
		public MultiplayerEndOfBattleScreenWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x00016704 File Offset: 0x00014904
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._isAnimationStarted)
			{
				this.SetGlobalAlphaRecursively(MathF.Lerp(this._initialAlpha, this._targetAlpha, this._fadeInTimeElapsed / this.FadeInDuration, 1E-05f));
				this._fadeInTimeElapsed += dt;
				if (this._fadeInTimeElapsed >= this.FadeInDuration)
				{
					this._isAnimationStarted = false;
				}
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x060007A8 RID: 1960 RVA: 0x0001676C File Offset: 0x0001496C
		// (set) Token: 0x060007A9 RID: 1961 RVA: 0x00016774 File Offset: 0x00014974
		[Editor(false)]
		public bool IsShown
		{
			get
			{
				return this._isShown;
			}
			set
			{
				if (value != this._isShown)
				{
					this._isShown = value;
					base.OnPropertyChanged(value, "IsShown");
					this.SetGlobalAlphaRecursively(0f);
					this._isAnimationStarted = value;
					base.IsVisible = value;
					this._fadeInTimeElapsed = 0f;
				}
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x060007AA RID: 1962 RVA: 0x000167C1 File Offset: 0x000149C1
		// (set) Token: 0x060007AB RID: 1963 RVA: 0x000167C9 File Offset: 0x000149C9
		[Editor(false)]
		public float FadeInDuration
		{
			get
			{
				return this._fadeInDuration;
			}
			set
			{
				if (value != this._fadeInDuration)
				{
					this._fadeInDuration = value;
					base.OnPropertyChanged(value, "FadeInDuration");
				}
			}
		}

		// Token: 0x04000356 RID: 854
		private float _initialAlpha;

		// Token: 0x04000357 RID: 855
		private float _targetAlpha = 1f;

		// Token: 0x04000358 RID: 856
		private bool _isAnimationStarted;

		// Token: 0x04000359 RID: 857
		private float _fadeInTimeElapsed;

		// Token: 0x0400035A RID: 858
		private bool _isShown;

		// Token: 0x0400035B RID: 859
		private float _fadeInDuration = 0.3f;
	}
}
