using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.GauntletUI.ExtraWidgets;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby
{
	// Token: 0x020000A0 RID: 160
	public class MultiplayerLobbyBattleRewardWidget : Widget
	{
		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000896 RID: 2198 RVA: 0x00018B6A File Offset: 0x00016D6A
		// (set) Token: 0x06000897 RID: 2199 RVA: 0x00018B72 File Offset: 0x00016D72
		public float AnimationDuration { get; set; } = 0.1f;

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000898 RID: 2200 RVA: 0x00018B7B File Offset: 0x00016D7B
		// (set) Token: 0x06000899 RID: 2201 RVA: 0x00018B83 File Offset: 0x00016D83
		public float TextRevealAnimationDuration { get; set; } = 0.05f;

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x0600089A RID: 2202 RVA: 0x00018B8C File Offset: 0x00016D8C
		// (set) Token: 0x0600089B RID: 2203 RVA: 0x00018B94 File Offset: 0x00016D94
		public float AnimationInitialScaleMultiplier { get; set; } = 2f;

		// Token: 0x0600089C RID: 2204 RVA: 0x00018B9D File Offset: 0x00016D9D
		public MultiplayerLobbyBattleRewardWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x00018BC8 File Offset: 0x00016DC8
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._isInPreAnimationState)
			{
				foreach (Widget widget in base.Children)
				{
					if (widget is ValueBasedVisibilityWidget)
					{
						widget.IsVisible = false;
					}
				}
			}
			bool flag = false;
			if (this._isAnimationStarted && base.EventManager.Time - this._animationStartTime < this.AnimationDuration)
			{
				float amount = (base.EventManager.Time - this._animationStartTime) / this.AnimationDuration;
				this._rewardIconButton.SuggestedWidth = Mathf.Lerp(this._buttonAnimationStartWidth, this._buttonAnimationEndWidth, amount);
				this._rewardIconButton.SuggestedHeight = Mathf.Lerp(this._buttonAnimationStartHeight, this._buttonAnimationEndHeight, amount);
				this._rewardIcon.SuggestedWidth = Mathf.Lerp(this._iconAnimationStartWidget, this._iconAnimationEndWidth, amount);
				this._rewardIcon.SuggestedHeight = Mathf.Lerp(this._iconAnimationStartHeight, this._iconAnimationEndHeight, amount);
				this._rewardIconButton.SetGlobalAlphaRecursively(Mathf.Lerp(0f, 1f, amount));
				this._rewardIcon.SetGlobalAlphaRecursively(Mathf.Lerp(0f, 1f, amount));
				this._rewardToShow.IsVisible = true;
				flag = true;
			}
			if (!this._isTextAnimationStarted && this._isAnimationStarted && base.EventManager.Time - this._animationStartTime >= this.AnimationDuration)
			{
				this._textAnimationStartTime = base.EventManager.Time;
				this._isTextAnimationStarted = true;
			}
			if (this._isTextAnimationStarted && base.EventManager.Time - this._textAnimationStartTime < this.TextRevealAnimationDuration)
			{
				float amount2 = (base.EventManager.Time - this._textAnimationStartTime) / this.TextRevealAnimationDuration;
				this._rewardTextDescription.SetGlobalAlphaRecursively(Mathf.Lerp(0f, 1f, amount2));
				flag = true;
			}
			if (this._isAnimationStarted && this._isTextAnimationStarted && !flag)
			{
				this.EndAnimation();
			}
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x00018DE4 File Offset: 0x00016FE4
		public void StartAnimation()
		{
			this._isInPreAnimationState = false;
			foreach (Widget widget in base.Children)
			{
				ValueBasedVisibilityWidget valueBasedVisibilityWidget;
				if ((valueBasedVisibilityWidget = (widget as ValueBasedVisibilityWidget)) != null && valueBasedVisibilityWidget.IndexToWatch == valueBasedVisibilityWidget.IndexToBeVisible)
				{
					this._rewardToShow = valueBasedVisibilityWidget;
					this._rewardIconButton = (widget.Children[0].Children[0] as ButtonWidget);
					this._rewardIcon = this._rewardIconButton.Children[0];
					this._rewardTextDescription = (widget.Children[0].Children[1] as TextWidget);
					this._buttonAnimationStartWidth = this._rewardIconButton.SuggestedWidth * this.AnimationInitialScaleMultiplier;
					this._buttonAnimationStartHeight = this._rewardIconButton.SuggestedHeight * this.AnimationInitialScaleMultiplier;
					this._buttonAnimationEndWidth = this._rewardIconButton.SuggestedWidth;
					this._buttonAnimationEndHeight = this._rewardIconButton.SuggestedHeight;
					this._iconAnimationStartWidget = this._rewardIcon.SuggestedWidth * this.AnimationInitialScaleMultiplier;
					this._iconAnimationStartHeight = this._rewardIcon.SuggestedHeight * this.AnimationInitialScaleMultiplier;
					this._iconAnimationEndWidth = this._rewardIcon.SuggestedWidth;
					this._iconAnimationEndHeight = this._rewardIcon.SuggestedHeight;
					this._rewardTextDescription.SetGlobalAlphaRecursively(0f);
				}
			}
			this._isAnimationStarted = true;
			this._animationStartTime = base.EventManager.Time;
			base.Context.TwoDimensionContext.PlaySound("inventory/perk");
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x00018FAC File Offset: 0x000171AC
		public void StartPreAnimation()
		{
			this._isInPreAnimationState = true;
			base.IsVisible = true;
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x00018FBC File Offset: 0x000171BC
		public void EndAnimation()
		{
			this._rewardIconButton.SetGlobalAlphaRecursively(1f);
			this._rewardIcon.SetGlobalAlphaRecursively(1f);
			this._rewardTextDescription.SetGlobalAlphaRecursively(1f);
			this._rewardIconButton.SuggestedWidth = this._buttonAnimationEndWidth;
			this._rewardIconButton.SuggestedHeight = this._buttonAnimationEndHeight;
			this._rewardIcon.SuggestedWidth = this._iconAnimationEndWidth;
			this._rewardIcon.SuggestedHeight = this._iconAnimationEndHeight;
			this._isAnimationStarted = false;
			this._isTextAnimationStarted = false;
		}

		// Token: 0x040003D3 RID: 979
		private const string _rewardImpactSoundEventName = "inventory/perk";

		// Token: 0x040003D4 RID: 980
		private float _buttonAnimationStartWidth;

		// Token: 0x040003D5 RID: 981
		private float _buttonAnimationStartHeight;

		// Token: 0x040003D6 RID: 982
		private float _buttonAnimationEndWidth;

		// Token: 0x040003D7 RID: 983
		private float _buttonAnimationEndHeight;

		// Token: 0x040003D8 RID: 984
		private float _iconAnimationStartWidget;

		// Token: 0x040003D9 RID: 985
		private float _iconAnimationStartHeight;

		// Token: 0x040003DA RID: 986
		private float _iconAnimationEndWidth;

		// Token: 0x040003DB RID: 987
		private float _iconAnimationEndHeight;

		// Token: 0x040003DF RID: 991
		private ButtonWidget _rewardIconButton;

		// Token: 0x040003E0 RID: 992
		private Widget _rewardIcon;

		// Token: 0x040003E1 RID: 993
		private TextWidget _rewardTextDescription;

		// Token: 0x040003E2 RID: 994
		private ValueBasedVisibilityWidget _rewardToShow;

		// Token: 0x040003E3 RID: 995
		private bool _isAnimationStarted;

		// Token: 0x040003E4 RID: 996
		private bool _isTextAnimationStarted;

		// Token: 0x040003E5 RID: 997
		private bool _isInPreAnimationState;

		// Token: 0x040003E6 RID: 998
		private float _animationStartTime;

		// Token: 0x040003E7 RID: 999
		private float _textAnimationStartTime;
	}
}
