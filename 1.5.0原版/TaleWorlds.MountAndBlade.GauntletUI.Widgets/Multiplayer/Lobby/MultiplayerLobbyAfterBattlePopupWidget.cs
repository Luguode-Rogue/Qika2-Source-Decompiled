using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby
{
	// Token: 0x0200009C RID: 156
	public class MultiplayerLobbyAfterBattlePopupWidget : Widget
	{
		// Token: 0x06000865 RID: 2149 RVA: 0x0001840D File Offset: 0x0001660D
		public MultiplayerLobbyAfterBattlePopupWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x00018418 File Offset: 0x00016618
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			this.IsActive = base.IsVisible;
			if (this._isActive)
			{
				this._timePassed += dt;
			}
			if (this._isFinished)
			{
				return;
			}
			if (this._timePassed >= this.AnimationDuration + this.AnimationDelay + (float)this._currentRewardIndex * this.RewardRevealDuration && this._currentRewardIndex < this.RewardsListPanel.Children.Count)
			{
				(this.RewardsListPanel.Children[this._currentRewardIndex] as MultiplayerLobbyBattleRewardWidget).StartAnimation();
				this._currentRewardIndex++;
			}
			if (this._timePassed >= this.AnimationDelay + this.AnimationDuration + (float)this.RewardsListPanel.Children.Count * this.RewardRevealDuration)
			{
				this._isFinished = true;
				this.ClickToContinueTextWidget.IsVisible = true;
			}
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x00018504 File Offset: 0x00016704
		public void StartAnimation()
		{
			foreach (Widget widget in this.RewardsListPanel.Children)
			{
				(widget as MultiplayerLobbyBattleRewardWidget).StartPreAnimation();
			}
			this._isFinished = false;
			this._timePassed = 0f;
			this._currentRewardIndex = 0;
			this.ClickToContinueTextWidget.IsVisible = false;
			this.ExperiencePanel.StartAnimation(this.AnimationDelay);
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x00018594 File Offset: 0x00016794
		private void Reset()
		{
			this.ExperiencePanel.Reset();
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x000185A1 File Offset: 0x000167A1
		private void IsActiveUpdated()
		{
			if (this.IsActive)
			{
				this.StartAnimation();
				return;
			}
			this.Reset();
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x0600086A RID: 2154 RVA: 0x000185B8 File Offset: 0x000167B8
		// (set) Token: 0x0600086B RID: 2155 RVA: 0x000185C0 File Offset: 0x000167C0
		[Editor(false)]
		public bool IsActive
		{
			get
			{
				return this._isActive;
			}
			set
			{
				if (value != this._isActive)
				{
					this._isActive = value;
					base.OnPropertyChanged(value, "IsActive");
					this.IsActiveUpdated();
				}
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x0600086C RID: 2156 RVA: 0x000185E4 File Offset: 0x000167E4
		// (set) Token: 0x0600086D RID: 2157 RVA: 0x000185EC File Offset: 0x000167EC
		[Editor(false)]
		public float AnimationDelay
		{
			get
			{
				return this._animationDelay;
			}
			set
			{
				if (value != this._animationDelay)
				{
					this._animationDelay = value;
					base.OnPropertyChanged(value, "AnimationDelay");
				}
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x0600086E RID: 2158 RVA: 0x0001860A File Offset: 0x0001680A
		// (set) Token: 0x0600086F RID: 2159 RVA: 0x00018612 File Offset: 0x00016812
		[Editor(false)]
		public float AnimationDuration
		{
			get
			{
				return this._animationDuration;
			}
			set
			{
				if (value != this._animationDuration)
				{
					this._animationDuration = value;
					base.OnPropertyChanged(value, "AnimationDuration");
				}
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000870 RID: 2160 RVA: 0x00018630 File Offset: 0x00016830
		// (set) Token: 0x06000871 RID: 2161 RVA: 0x00018638 File Offset: 0x00016838
		[Editor(false)]
		public float RewardRevealDuration
		{
			get
			{
				return this._rewardRevealDuration;
			}
			set
			{
				if (value != this._rewardRevealDuration)
				{
					this._rewardRevealDuration = value;
					base.OnPropertyChanged(value, "RewardRevealDuration");
				}
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000872 RID: 2162 RVA: 0x00018656 File Offset: 0x00016856
		// (set) Token: 0x06000873 RID: 2163 RVA: 0x0001865E File Offset: 0x0001685E
		[Editor(false)]
		public MultiplayerLobbyAfterBattleExperiencePanelWidget ExperiencePanel
		{
			get
			{
				return this._experiencePanel;
			}
			set
			{
				if (value != this._experiencePanel)
				{
					this._experiencePanel = value;
					base.OnPropertyChanged<MultiplayerLobbyAfterBattleExperiencePanelWidget>(value, "ExperiencePanel");
				}
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000874 RID: 2164 RVA: 0x0001867C File Offset: 0x0001687C
		// (set) Token: 0x06000875 RID: 2165 RVA: 0x00018684 File Offset: 0x00016884
		[Editor(false)]
		public TextWidget ClickToContinueTextWidget
		{
			get
			{
				return this._clickToContinueTextWidget;
			}
			set
			{
				if (value != this._clickToContinueTextWidget)
				{
					this._clickToContinueTextWidget = value;
					base.OnPropertyChanged<TextWidget>(value, "ClickToContinueTextWidget");
				}
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000876 RID: 2166 RVA: 0x000186A2 File Offset: 0x000168A2
		// (set) Token: 0x06000877 RID: 2167 RVA: 0x000186AA File Offset: 0x000168AA
		[Editor(false)]
		public ListPanel RewardsListPanel
		{
			get
			{
				return this._rewardsListPanel;
			}
			set
			{
				if (value != this._rewardsListPanel)
				{
					this._rewardsListPanel = value;
					base.OnPropertyChanged<ListPanel>(value, "RewardsListPanel");
				}
			}
		}

		// Token: 0x040003BA RID: 954
		private bool _isFinished;

		// Token: 0x040003BB RID: 955
		private float _timePassed;

		// Token: 0x040003BC RID: 956
		private int _currentRewardIndex;

		// Token: 0x040003BD RID: 957
		private bool _isActive;

		// Token: 0x040003BE RID: 958
		private float _animationDelay;

		// Token: 0x040003BF RID: 959
		private float _animationDuration;

		// Token: 0x040003C0 RID: 960
		private float _rewardRevealDuration;

		// Token: 0x040003C1 RID: 961
		private MultiplayerLobbyAfterBattleExperiencePanelWidget _experiencePanel;

		// Token: 0x040003C2 RID: 962
		private TextWidget _clickToContinueTextWidget;

		// Token: 0x040003C3 RID: 963
		private ListPanel _rewardsListPanel;
	}
}
