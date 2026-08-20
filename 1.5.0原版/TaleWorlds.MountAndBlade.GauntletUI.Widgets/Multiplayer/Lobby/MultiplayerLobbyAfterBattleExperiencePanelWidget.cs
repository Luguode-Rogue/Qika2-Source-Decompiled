using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Scoreboard;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby
{
	// Token: 0x0200009B RID: 155
	public class MultiplayerLobbyAfterBattleExperiencePanelWidget : Widget
	{
		// Token: 0x06000856 RID: 2134 RVA: 0x0001825B File Offset: 0x0001645B
		public MultiplayerLobbyAfterBattleExperiencePanelWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x00018264 File Offset: 0x00016464
		public void StartAnimation(float animationDelay)
		{
			this.ExperienceFillBar.StartAnimation(animationDelay);
			this.EarnedExperienceCounterTextWidget.IntTarget = this.GainedExperience;
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x00018283 File Offset: 0x00016483
		public void Reset()
		{
			MultiplayerScoreboardAnimatedFillBarWidget experienceFillBar = this.ExperienceFillBar;
			if (experienceFillBar != null)
			{
				experienceFillBar.Reset();
			}
			CounterTextBrushWidget earnedExperienceCounterTextWidget = this.EarnedExperienceCounterTextWidget;
			if (earnedExperienceCounterTextWidget == null)
			{
				return;
			}
			earnedExperienceCounterTextWidget.SetInitialValue(0f);
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x000182AB File Offset: 0x000164AB
		private void OnFillBarFill(bool isPositive)
		{
			this.CurrentLevelTextWidget.IntText += (isPositive ? 1 : -1);
			this.NextLevelTextWidget.IntText += (isPositive ? 1 : -1);
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x000182DF File Offset: 0x000164DF
		protected override void RefreshState()
		{
			if (base.IsHidden)
			{
				MultiplayerScoreboardAnimatedFillBarWidget experienceFillBar = this.ExperienceFillBar;
				if (experienceFillBar == null)
				{
					return;
				}
				experienceFillBar.Reset();
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x0600085B RID: 2139 RVA: 0x000182F9 File Offset: 0x000164F9
		// (set) Token: 0x0600085C RID: 2140 RVA: 0x00018301 File Offset: 0x00016501
		[Editor(false)]
		public int GainedExperience
		{
			get
			{
				return this._gainedExperience;
			}
			set
			{
				if (value != this._gainedExperience)
				{
					this._gainedExperience = value;
					base.OnPropertyChanged(value, "GainedExperience");
				}
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x0600085D RID: 2141 RVA: 0x0001831F File Offset: 0x0001651F
		// (set) Token: 0x0600085E RID: 2142 RVA: 0x00018328 File Offset: 0x00016528
		[Editor(false)]
		public MultiplayerScoreboardAnimatedFillBarWidget ExperienceFillBar
		{
			get
			{
				return this._experienceFillBar;
			}
			set
			{
				if (value != this._experienceFillBar)
				{
					if (this._experienceFillBar != null)
					{
						this._experienceFillBar.OnFullFillFinished -= this.OnFillBarFill;
					}
					this._experienceFillBar = value;
					if (this._experienceFillBar != null)
					{
						this._experienceFillBar.OnFullFillFinished += this.OnFillBarFill;
					}
					base.OnPropertyChanged<MultiplayerScoreboardAnimatedFillBarWidget>(value, "ExperienceFillBar");
					this.Reset();
				}
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x0600085F RID: 2143 RVA: 0x00018395 File Offset: 0x00016595
		// (set) Token: 0x06000860 RID: 2144 RVA: 0x0001839D File Offset: 0x0001659D
		[Editor(false)]
		public CounterTextBrushWidget EarnedExperienceCounterTextWidget
		{
			get
			{
				return this._earnedExperienceCounterTextWidget;
			}
			set
			{
				if (value != this._earnedExperienceCounterTextWidget)
				{
					this._earnedExperienceCounterTextWidget = value;
					base.OnPropertyChanged<CounterTextBrushWidget>(value, "EarnedExperienceCounterTextWidget");
					this.Reset();
				}
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000861 RID: 2145 RVA: 0x000183C1 File Offset: 0x000165C1
		// (set) Token: 0x06000862 RID: 2146 RVA: 0x000183C9 File Offset: 0x000165C9
		[Editor(false)]
		public TextWidget CurrentLevelTextWidget
		{
			get
			{
				return this._currentLevelTextWidget;
			}
			set
			{
				if (value != this._currentLevelTextWidget)
				{
					this._currentLevelTextWidget = value;
					base.OnPropertyChanged<TextWidget>(value, "CurrentLevelTextWidget");
				}
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000863 RID: 2147 RVA: 0x000183E7 File Offset: 0x000165E7
		// (set) Token: 0x06000864 RID: 2148 RVA: 0x000183EF File Offset: 0x000165EF
		public TextWidget NextLevelTextWidget
		{
			get
			{
				return this._nextLevelTextWidget;
			}
			set
			{
				if (value != this._nextLevelTextWidget)
				{
					this._nextLevelTextWidget = value;
					base.OnPropertyChanged<TextWidget>(value, "NextLevelTextWidget");
				}
			}
		}

		// Token: 0x040003B5 RID: 949
		private int _gainedExperience;

		// Token: 0x040003B6 RID: 950
		private MultiplayerScoreboardAnimatedFillBarWidget _experienceFillBar;

		// Token: 0x040003B7 RID: 951
		private CounterTextBrushWidget _earnedExperienceCounterTextWidget;

		// Token: 0x040003B8 RID: 952
		private TextWidget _currentLevelTextWidget;

		// Token: 0x040003B9 RID: 953
		private TextWidget _nextLevelTextWidget;
	}
}
