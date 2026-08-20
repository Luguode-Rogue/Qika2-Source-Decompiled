using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby
{
	// Token: 0x020000A1 RID: 161
	public class MultiplayerLobbyCosmeticAnimationControllerWidget : Widget
	{
		// Token: 0x060008A1 RID: 2209 RVA: 0x0001904B File Offset: 0x0001724B
		private double GetRandomDoubleBetween(double min, double max)
		{
			return base.Context.UIRandom.NextDouble() * (max - min) + max;
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x00019064 File Offset: 0x00017264
		public MultiplayerLobbyCosmeticAnimationControllerWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x000190BA File Offset: 0x000172BA
		private void RestartAllAnimations()
		{
			this.SetAllAnimationPartColors();
			this.StopAllAnimations();
			this.StartAllAnimations();
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x000190CE File Offset: 0x000172CE
		private void SetAllAnimationPartColors()
		{
			this.ApplyActionOnAllAnimations(new Action<MultiplayerLobbyCosmeticAnimationPartWidget>(this.SetColorOfPart));
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x000190E2 File Offset: 0x000172E2
		private void StartAllAnimations()
		{
			this.ApplyActionOnAllAnimations(new Action<MultiplayerLobbyCosmeticAnimationPartWidget>(this.StartAnimationOfPart));
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x000190F6 File Offset: 0x000172F6
		private void StopAllAnimations()
		{
			this.ApplyActionOnAllAnimations(new Action<MultiplayerLobbyCosmeticAnimationPartWidget>(this.StopAnimationOfPart));
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x0001910C File Offset: 0x0001730C
		private void StartAnimationOfPart(MultiplayerLobbyCosmeticAnimationPartWidget part)
		{
			double randomDoubleBetween = this.GetRandomDoubleBetween((double)this.MinAlphaChangeDuration, (double)this.MaxAlphaChangeDuration);
			double randomDoubleBetween2 = this.GetRandomDoubleBetween((double)this.MinAlphaLowerBound, (double)this.MinAlphaUpperBound);
			double randomDoubleBetween3 = this.GetRandomDoubleBetween((double)this.MaxAlphaLowerBound, (double)this.MaxAlphaUpperBound);
			part.StartAnimation((float)randomDoubleBetween, (float)randomDoubleBetween2, (float)randomDoubleBetween3);
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x00019164 File Offset: 0x00017364
		private void StopAnimationOfPart(MultiplayerLobbyCosmeticAnimationPartWidget part)
		{
			part.StopAnimation();
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x0001916C File Offset: 0x0001736C
		private void SetColorOfPart(MultiplayerLobbyCosmeticAnimationPartWidget part)
		{
			switch (this.CosmeticRarity)
			{
			case 0:
			case 1:
				part.Color = this.RarityCommonColor;
				return;
			case 2:
				part.Color = this.RarityRareColor;
				return;
			case 3:
				part.Color = this.RarityUniqueColor;
				return;
			default:
				part.Color = MultiplayerLobbyCosmeticAnimationControllerWidget.DefaultColor;
				return;
			}
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x000191CC File Offset: 0x000173CC
		private void ApplyActionOnAllAnimations(Action<MultiplayerLobbyCosmeticAnimationPartWidget> action)
		{
			BasicContainer animationPartContainer = this.AnimationPartContainer;
			if (animationPartContainer == null)
			{
				return;
			}
			animationPartContainer.Children.ForEach(delegate(Widget c)
			{
				action(c as MultiplayerLobbyCosmeticAnimationPartWidget);
			});
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x00019208 File Offset: 0x00017408
		private void OnAnimationPartAdded(Widget parent, Widget child)
		{
			MultiplayerLobbyCosmeticAnimationPartWidget multiplayerLobbyCosmeticAnimationPartWidget = child as MultiplayerLobbyCosmeticAnimationPartWidget;
			this.SetColorOfPart(multiplayerLobbyCosmeticAnimationPartWidget);
			this.StartAnimationOfPart(multiplayerLobbyCosmeticAnimationPartWidget);
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x060008AC RID: 2220 RVA: 0x0001922A File Offset: 0x0001742A
		// (set) Token: 0x060008AD RID: 2221 RVA: 0x00019232 File Offset: 0x00017432
		[Editor(false)]
		public int CosmeticRarity
		{
			get
			{
				return this._cosmeticRarity;
			}
			set
			{
				if (value != this._cosmeticRarity)
				{
					this._cosmeticRarity = value;
					base.OnPropertyChanged(value, "CosmeticRarity");
					this.RestartAllAnimations();
				}
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x060008AE RID: 2222 RVA: 0x00019256 File Offset: 0x00017456
		// (set) Token: 0x060008AF RID: 2223 RVA: 0x0001925E File Offset: 0x0001745E
		[Editor(false)]
		public float MinAlphaChangeDuration
		{
			get
			{
				return this._minAlphaChangeDuration;
			}
			set
			{
				if (this._minAlphaChangeDuration != value)
				{
					this._minAlphaChangeDuration = value;
					base.OnPropertyChanged(value, "MinAlphaChangeDuration");
					this.RestartAllAnimations();
				}
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x060008B0 RID: 2224 RVA: 0x00019282 File Offset: 0x00017482
		// (set) Token: 0x060008B1 RID: 2225 RVA: 0x0001928A File Offset: 0x0001748A
		[Editor(false)]
		public float MaxAlphaChangeDuration
		{
			get
			{
				return this._maxAlphaChangeDuration;
			}
			set
			{
				if (this._maxAlphaChangeDuration != value)
				{
					this._maxAlphaChangeDuration = value;
					base.OnPropertyChanged(value, "MaxAlphaChangeDuration");
					this.RestartAllAnimations();
				}
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x060008B2 RID: 2226 RVA: 0x000192AE File Offset: 0x000174AE
		// (set) Token: 0x060008B3 RID: 2227 RVA: 0x000192B6 File Offset: 0x000174B6
		[Editor(false)]
		public float MinAlphaLowerBound
		{
			get
			{
				return this._minAlphaLowerBound;
			}
			set
			{
				if (this._minAlphaLowerBound != value)
				{
					this._minAlphaLowerBound = value;
					base.OnPropertyChanged(value, "MinAlphaLowerBound");
					this.RestartAllAnimations();
				}
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x060008B4 RID: 2228 RVA: 0x000192DA File Offset: 0x000174DA
		// (set) Token: 0x060008B5 RID: 2229 RVA: 0x000192E2 File Offset: 0x000174E2
		[Editor(false)]
		public float MinAlphaUpperBound
		{
			get
			{
				return this._minAlphaUpperBound;
			}
			set
			{
				if (this._minAlphaUpperBound != value)
				{
					this._minAlphaUpperBound = value;
					base.OnPropertyChanged(value, "MinAlphaUpperBound");
					this.RestartAllAnimations();
				}
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x060008B6 RID: 2230 RVA: 0x00019306 File Offset: 0x00017506
		// (set) Token: 0x060008B7 RID: 2231 RVA: 0x0001930E File Offset: 0x0001750E
		[Editor(false)]
		public float MaxAlphaLowerBound
		{
			get
			{
				return this._maxAlphaLowerBound;
			}
			set
			{
				if (this._maxAlphaLowerBound != value)
				{
					this._maxAlphaLowerBound = value;
					base.OnPropertyChanged(value, "MaxAlphaLowerBound");
					this.RestartAllAnimations();
				}
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x060008B8 RID: 2232 RVA: 0x00019332 File Offset: 0x00017532
		// (set) Token: 0x060008B9 RID: 2233 RVA: 0x0001933A File Offset: 0x0001753A
		[Editor(false)]
		public float MaxAlphaUpperBound
		{
			get
			{
				return this._maxAlphaUpperBound;
			}
			set
			{
				if (this._maxAlphaUpperBound != value)
				{
					this._maxAlphaUpperBound = value;
					base.OnPropertyChanged(value, "MaxAlphaUpperBound");
					this.RestartAllAnimations();
				}
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x060008BA RID: 2234 RVA: 0x0001935E File Offset: 0x0001755E
		// (set) Token: 0x060008BB RID: 2235 RVA: 0x00019366 File Offset: 0x00017566
		[Editor(false)]
		public Color RarityCommonColor
		{
			get
			{
				return this._rarityCommonColor;
			}
			set
			{
				if (this._rarityCommonColor != value)
				{
					this._rarityCommonColor = value;
					base.OnPropertyChanged(value, "RarityCommonColor");
					this.RestartAllAnimations();
				}
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x060008BC RID: 2236 RVA: 0x0001938F File Offset: 0x0001758F
		// (set) Token: 0x060008BD RID: 2237 RVA: 0x00019397 File Offset: 0x00017597
		[Editor(false)]
		public Color RarityRareColor
		{
			get
			{
				return this._rarityRareColor;
			}
			set
			{
				if (this._rarityRareColor != value)
				{
					this._rarityRareColor = value;
					base.OnPropertyChanged(value, "RarityRareColor");
					this.RestartAllAnimations();
				}
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x060008BE RID: 2238 RVA: 0x000193C0 File Offset: 0x000175C0
		// (set) Token: 0x060008BF RID: 2239 RVA: 0x000193C8 File Offset: 0x000175C8
		[Editor(false)]
		public Color RarityUniqueColor
		{
			get
			{
				return this._rarityUniqueColor;
			}
			set
			{
				if (this._rarityUniqueColor != value)
				{
					this._rarityUniqueColor = value;
					base.OnPropertyChanged(value, "RarityUniqueColor");
					this.RestartAllAnimations();
				}
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x060008C0 RID: 2240 RVA: 0x000193F1 File Offset: 0x000175F1
		// (set) Token: 0x060008C1 RID: 2241 RVA: 0x000193FC File Offset: 0x000175FC
		[Editor(false)]
		public BasicContainer AnimationPartContainer
		{
			get
			{
				return this._animationPartContainer;
			}
			set
			{
				if (value != this._animationPartContainer)
				{
					if (this._animationPartContainer != null)
					{
						this._animationPartContainer.ItemAddEventHandlers.Remove(new Action<Widget, Widget>(this.OnAnimationPartAdded));
					}
					this._animationPartContainer = value;
					if (this._animationPartContainer != null)
					{
						this._animationPartContainer.ItemAddEventHandlers.Add(new Action<Widget, Widget>(this.OnAnimationPartAdded));
					}
					base.OnPropertyChanged<BasicContainer>(value, "AnimationPartContainer");
					this.RestartAllAnimations();
				}
			}
		}

		// Token: 0x040003E8 RID: 1000
		private static readonly Color DefaultColor = Color.FromUint(0U);

		// Token: 0x040003E9 RID: 1001
		private int _cosmeticRarity;

		// Token: 0x040003EA RID: 1002
		private float _minAlphaChangeDuration = 1.5f;

		// Token: 0x040003EB RID: 1003
		private float _maxAlphaChangeDuration = 2.5f;

		// Token: 0x040003EC RID: 1004
		private float _minAlphaLowerBound = 0.4f;

		// Token: 0x040003ED RID: 1005
		private float _minAlphaUpperBound = 0.6f;

		// Token: 0x040003EE RID: 1006
		private float _maxAlphaLowerBound = 0.6f;

		// Token: 0x040003EF RID: 1007
		private float _maxAlphaUpperBound = 0.8f;

		// Token: 0x040003F0 RID: 1008
		private Color _rarityCommonColor;

		// Token: 0x040003F1 RID: 1009
		private Color _rarityRareColor;

		// Token: 0x040003F2 RID: 1010
		private Color _rarityUniqueColor;

		// Token: 0x040003F3 RID: 1011
		private BasicContainer _animationPartContainer;
	}
}
