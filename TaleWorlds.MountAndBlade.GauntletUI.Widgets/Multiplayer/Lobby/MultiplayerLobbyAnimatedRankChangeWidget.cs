using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby
{
	// Token: 0x0200009D RID: 157
	public class MultiplayerLobbyAnimatedRankChangeWidget : Widget
	{
		// Token: 0x06000878 RID: 2168 RVA: 0x000186C8 File Offset: 0x000168C8
		public MultiplayerLobbyAnimatedRankChangeWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x000186E8 File Offset: 0x000168E8
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!this.IsAnimationRequested)
			{
				return;
			}
			if (this._preAnimationTimeElapsed < this._animationDelay)
			{
				this._preAnimationTimeElapsed += dt;
				return;
			}
			if (this._animationTimeElapsed >= this._animationDuration)
			{
				this.NewRankName.SetGlobalAlphaRecursively(1f);
				this.NewRankSprite.SetGlobalAlphaRecursively(1f);
				this.OldRankName.SetGlobalAlphaRecursively(0f);
				this.OldRankSprite.SetGlobalAlphaRecursively(0f);
				this.NewRankSprite.ScaledSuggestedWidth = base.ScaledSuggestedWidth / 2f;
				this.NewRankSprite.ScaledSuggestedHeight = base.ScaledSuggestedHeight / 2f;
				return;
			}
			float num = MathF.Lerp(0f, 1f, this._animationTimeElapsed / this._animationDuration, 1E-05f);
			this.OldRankSprite.SetGlobalAlphaRecursively(1f - num);
			this.OldRankName.SetGlobalAlphaRecursively(1f - num);
			this.NewRankSprite.SetGlobalAlphaRecursively(num);
			this.NewRankName.SetGlobalAlphaRecursively(num);
			this.NewRankSprite.ScaledSuggestedWidth = MathF.Lerp(base.ScaledSuggestedWidth, base.ScaledSuggestedWidth / 2f, this._animationTimeElapsed / this._animationDuration, 1E-05f);
			this.NewRankSprite.ScaledSuggestedHeight = MathF.Lerp(base.ScaledSuggestedHeight, base.ScaledSuggestedHeight / 2f, this._animationTimeElapsed / this._animationDuration, 1E-05f);
			this._animationTimeElapsed += dt;
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x00018874 File Offset: 0x00016A74
		private void StartAnimation()
		{
			this.NewRankName.SetGlobalAlphaRecursively(0f);
			this.NewRankSprite.SetGlobalAlphaRecursively(0f);
			this.OldRankName.SetGlobalAlphaRecursively(1f);
			this.OldRankSprite.SetGlobalAlphaRecursively(1f);
			this.OldRankSprite.ScaledSuggestedWidth = base.ScaledSuggestedWidth / 2f;
			this.OldRankSprite.ScaledSuggestedHeight = base.ScaledSuggestedHeight / 2f;
			this._preAnimationTimeElapsed = 0f;
			this._animationTimeElapsed = 0f;
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x0600087B RID: 2171 RVA: 0x00018905 File Offset: 0x00016B05
		// (set) Token: 0x0600087C RID: 2172 RVA: 0x0001890D File Offset: 0x00016B0D
		[Editor(false)]
		public bool IsAnimationRequested
		{
			get
			{
				return this._isAnimationRequested;
			}
			set
			{
				if (value != this._isAnimationRequested)
				{
					this._isAnimationRequested = value;
					base.OnPropertyChanged(value, "IsAnimationRequested");
					this.StartAnimation();
				}
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x0600087D RID: 2173 RVA: 0x00018931 File Offset: 0x00016B31
		// (set) Token: 0x0600087E RID: 2174 RVA: 0x00018939 File Offset: 0x00016B39
		[Editor(false)]
		public bool IsPromoted
		{
			get
			{
				return this._isPromoted;
			}
			set
			{
				if (value != this._isPromoted)
				{
					this._isPromoted = value;
					base.OnPropertyChanged(value, "IsPromoted");
				}
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x0600087F RID: 2175 RVA: 0x00018957 File Offset: 0x00016B57
		// (set) Token: 0x06000880 RID: 2176 RVA: 0x0001895F File Offset: 0x00016B5F
		[Editor(false)]
		public TextWidget OldRankName
		{
			get
			{
				return this._oldRankName;
			}
			set
			{
				if (value != this._oldRankName)
				{
					this._oldRankName = value;
					base.OnPropertyChanged<TextWidget>(value, "OldRankName");
				}
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000881 RID: 2177 RVA: 0x0001897D File Offset: 0x00016B7D
		// (set) Token: 0x06000882 RID: 2178 RVA: 0x00018985 File Offset: 0x00016B85
		[Editor(false)]
		public TextWidget NewRankName
		{
			get
			{
				return this._newRankName;
			}
			set
			{
				if (value != this._newRankName)
				{
					this._newRankName = value;
					base.OnPropertyChanged<TextWidget>(value, "NewRankName");
				}
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000883 RID: 2179 RVA: 0x000189A3 File Offset: 0x00016BA3
		// (set) Token: 0x06000884 RID: 2180 RVA: 0x000189AB File Offset: 0x00016BAB
		[Editor(false)]
		public MultiplayerLobbyRankItemButtonWidget OldRankSprite
		{
			get
			{
				return this._oldRankSprite;
			}
			set
			{
				if (value != this._oldRankSprite)
				{
					this._oldRankSprite = value;
					base.OnPropertyChanged<MultiplayerLobbyRankItemButtonWidget>(value, "OldRankSprite");
				}
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000885 RID: 2181 RVA: 0x000189C9 File Offset: 0x00016BC9
		// (set) Token: 0x06000886 RID: 2182 RVA: 0x000189D1 File Offset: 0x00016BD1
		[Editor(false)]
		public MultiplayerLobbyRankItemButtonWidget NewRankSprite
		{
			get
			{
				return this._newRankSprite;
			}
			set
			{
				if (value != this._newRankSprite)
				{
					this._newRankSprite = value;
					base.OnPropertyChanged<MultiplayerLobbyRankItemButtonWidget>(value, "NewRankSprite");
				}
			}
		}

		// Token: 0x040003C4 RID: 964
		private float _animationTimeElapsed;

		// Token: 0x040003C5 RID: 965
		private float _animationDuration = 0.25f;

		// Token: 0x040003C6 RID: 966
		private float _preAnimationTimeElapsed;

		// Token: 0x040003C7 RID: 967
		private float _animationDelay = 0.5f;

		// Token: 0x040003C8 RID: 968
		private bool _isAnimationRequested;

		// Token: 0x040003C9 RID: 969
		private bool _isPromoted;

		// Token: 0x040003CA RID: 970
		private TextWidget _oldRankName;

		// Token: 0x040003CB RID: 971
		private TextWidget _newRankName;

		// Token: 0x040003CC RID: 972
		private MultiplayerLobbyRankItemButtonWidget _oldRankSprite;

		// Token: 0x040003CD RID: 973
		private MultiplayerLobbyRankItemButtonWidget _newRankSprite;
	}
}
