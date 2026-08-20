using System;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.GauntletUI
{
	// Token: 0x02000037 RID: 55
	public class VisualState
	{
		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060003BC RID: 956 RVA: 0x0000FB02 File Offset: 0x0000DD02
		// (set) Token: 0x060003BD RID: 957 RVA: 0x0000FB0A File Offset: 0x0000DD0A
		public string State { get; private set; }

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x060003BE RID: 958 RVA: 0x0000FB13 File Offset: 0x0000DD13
		// (set) Token: 0x060003BF RID: 959 RVA: 0x0000FB1B File Offset: 0x0000DD1B
		public float TransitionDuration
		{
			get
			{
				return this._transitionDuration;
			}
			set
			{
				this._transitionDuration = value;
				this.GotTransitionDuration = true;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x0000FB2B File Offset: 0x0000DD2B
		// (set) Token: 0x060003C1 RID: 961 RVA: 0x0000FB33 File Offset: 0x0000DD33
		public float PositionXOffset
		{
			get
			{
				return this._positionXOffset;
			}
			set
			{
				this._positionXOffset = value;
				this.GotPositionXOffset = true;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x0000FB43 File Offset: 0x0000DD43
		// (set) Token: 0x060003C3 RID: 963 RVA: 0x0000FB4B File Offset: 0x0000DD4B
		public float PositionYOffset
		{
			get
			{
				return this._positionYOffset;
			}
			set
			{
				this._positionYOffset = value;
				this.GotPositionYOffset = true;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x0000FB5B File Offset: 0x0000DD5B
		// (set) Token: 0x060003C5 RID: 965 RVA: 0x0000FB63 File Offset: 0x0000DD63
		public float SuggestedWidth
		{
			get
			{
				return this._suggestedWidth;
			}
			set
			{
				this._suggestedWidth = value;
				this.GotSuggestedWidth = true;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x0000FB73 File Offset: 0x0000DD73
		// (set) Token: 0x060003C7 RID: 967 RVA: 0x0000FB7B File Offset: 0x0000DD7B
		public float SuggestedHeight
		{
			get
			{
				return this._suggestedHeight;
			}
			set
			{
				this._suggestedHeight = value;
				this.GotSuggestedHeight = true;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x0000FB8B File Offset: 0x0000DD8B
		// (set) Token: 0x060003C9 RID: 969 RVA: 0x0000FB93 File Offset: 0x0000DD93
		public float MarginTop
		{
			get
			{
				return this._marginTop;
			}
			set
			{
				this._marginTop = value;
				this.GotMarginTop = true;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060003CA RID: 970 RVA: 0x0000FBA3 File Offset: 0x0000DDA3
		// (set) Token: 0x060003CB RID: 971 RVA: 0x0000FBAB File Offset: 0x0000DDAB
		public float MarginBottom
		{
			get
			{
				return this._marginBottom;
			}
			set
			{
				this._marginBottom = value;
				this.GotMarginBottom = true;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060003CC RID: 972 RVA: 0x0000FBBB File Offset: 0x0000DDBB
		// (set) Token: 0x060003CD RID: 973 RVA: 0x0000FBC3 File Offset: 0x0000DDC3
		public float MarginLeft
		{
			get
			{
				return this._marginLeft;
			}
			set
			{
				this._marginLeft = value;
				this.GotMarginLeft = true;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060003CE RID: 974 RVA: 0x0000FBD3 File Offset: 0x0000DDD3
		// (set) Token: 0x060003CF RID: 975 RVA: 0x0000FBDB File Offset: 0x0000DDDB
		public float MarginRight
		{
			get
			{
				return this._marginRight;
			}
			set
			{
				this._marginRight = value;
				this.GotMarginRight = true;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x0000FBEB File Offset: 0x0000DDEB
		// (set) Token: 0x060003D1 RID: 977 RVA: 0x0000FBF3 File Offset: 0x0000DDF3
		public bool GotTransitionDuration { get; private set; }

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x0000FBFC File Offset: 0x0000DDFC
		// (set) Token: 0x060003D3 RID: 979 RVA: 0x0000FC04 File Offset: 0x0000DE04
		public bool GotPositionXOffset { get; private set; }

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x0000FC0D File Offset: 0x0000DE0D
		// (set) Token: 0x060003D5 RID: 981 RVA: 0x0000FC15 File Offset: 0x0000DE15
		public bool GotPositionYOffset { get; private set; }

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x0000FC1E File Offset: 0x0000DE1E
		// (set) Token: 0x060003D7 RID: 983 RVA: 0x0000FC26 File Offset: 0x0000DE26
		public bool GotSuggestedWidth { get; private set; }

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x0000FC2F File Offset: 0x0000DE2F
		// (set) Token: 0x060003D9 RID: 985 RVA: 0x0000FC37 File Offset: 0x0000DE37
		public bool GotSuggestedHeight { get; private set; }

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060003DA RID: 986 RVA: 0x0000FC40 File Offset: 0x0000DE40
		// (set) Token: 0x060003DB RID: 987 RVA: 0x0000FC48 File Offset: 0x0000DE48
		public bool GotMarginTop { get; private set; }

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060003DC RID: 988 RVA: 0x0000FC51 File Offset: 0x0000DE51
		// (set) Token: 0x060003DD RID: 989 RVA: 0x0000FC59 File Offset: 0x0000DE59
		public bool GotMarginBottom { get; private set; }

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060003DE RID: 990 RVA: 0x0000FC62 File Offset: 0x0000DE62
		// (set) Token: 0x060003DF RID: 991 RVA: 0x0000FC6A File Offset: 0x0000DE6A
		public bool GotMarginLeft { get; private set; }

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x0000FC73 File Offset: 0x0000DE73
		// (set) Token: 0x060003E1 RID: 993 RVA: 0x0000FC7B File Offset: 0x0000DE7B
		public bool GotMarginRight { get; private set; }

		// Token: 0x060003E2 RID: 994 RVA: 0x0000FC84 File Offset: 0x0000DE84
		public VisualState(string state)
		{
			this.State = state;
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0000FC94 File Offset: 0x0000DE94
		public void FillFromWidget(Widget widget)
		{
			this.PositionXOffset = widget.PositionXOffset;
			this.PositionYOffset = widget.PositionYOffset;
			this.SuggestedWidth = widget.SuggestedWidth;
			this.SuggestedHeight = widget.SuggestedHeight;
			this.MarginTop = widget.MarginTop;
			this.MarginBottom = widget.MarginBottom;
			this.MarginLeft = widget.MarginLeft;
			this.MarginRight = widget.MarginRight;
		}

		// Token: 0x040001D7 RID: 471
		private float _transitionDuration;

		// Token: 0x040001D8 RID: 472
		private float _positionXOffset;

		// Token: 0x040001D9 RID: 473
		private float _positionYOffset;

		// Token: 0x040001DA RID: 474
		private float _suggestedWidth;

		// Token: 0x040001DB RID: 475
		private float _suggestedHeight;

		// Token: 0x040001DC RID: 476
		private float _marginTop;

		// Token: 0x040001DD RID: 477
		private float _marginBottom;

		// Token: 0x040001DE RID: 478
		private float _marginLeft;

		// Token: 0x040001DF RID: 479
		private float _marginRight;
	}
}
