using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.GauntletUI.ExtraWidgets;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.KillFeed
{
	// Token: 0x020000BE RID: 190
	public class MultiplayerDuelKillFeedItemWidget : MultiplayerGeneralKillFeedItemWidget
	{
		// Token: 0x060009F2 RID: 2546 RVA: 0x0001BFC0 File Offset: 0x0001A1C0
		public MultiplayerDuelKillFeedItemWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x060009F3 RID: 2547 RVA: 0x0001BFC9 File Offset: 0x0001A1C9
		// (set) Token: 0x060009F4 RID: 2548 RVA: 0x0001BFD4 File Offset: 0x0001A1D4
		[Editor(false)]
		public bool IsEndOfDuel
		{
			get
			{
				return this._isEndOfDuel;
			}
			set
			{
				if (value != this._isEndOfDuel)
				{
					this._isEndOfDuel = value;
					base.OnPropertyChanged(value, "IsEndOfDuel");
					if (value)
					{
						BrushWidget background = this.Background;
						if (background != null)
						{
							background.SetState("EndOfDuel");
						}
						BrushWidget victimCompassBackground = this.VictimCompassBackground;
						if (victimCompassBackground != null)
						{
							victimCompassBackground.SetState("EndOfDuel");
						}
						BrushWidget murdererCompassBackground = this.MurdererCompassBackground;
						if (murdererCompassBackground != null)
						{
							murdererCompassBackground.SetState("EndOfDuel");
						}
						ScrollingRichTextWidget victimNameText = this.VictimNameText;
						if (victimNameText != null)
						{
							victimNameText.SetState("EndOfDuel");
						}
						ScrollingRichTextWidget murdererNameText = this.MurdererNameText;
						if (murdererNameText != null)
						{
							murdererNameText.SetState("EndOfDuel");
						}
						TextWidget victimScoreText = this.VictimScoreText;
						if (victimScoreText != null)
						{
							victimScoreText.SetState("EndOfDuel");
						}
						TextWidget murdererScoreText = this.MurdererScoreText;
						if (murdererScoreText == null)
						{
							return;
						}
						murdererScoreText.SetState("EndOfDuel");
					}
				}
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x060009F5 RID: 2549 RVA: 0x0001C09F File Offset: 0x0001A29F
		// (set) Token: 0x060009F6 RID: 2550 RVA: 0x0001C0A7 File Offset: 0x0001A2A7
		[Editor(false)]
		public BrushWidget Background
		{
			get
			{
				return this._background;
			}
			set
			{
				if (value != this._background)
				{
					this._background = value;
					base.OnPropertyChanged<BrushWidget>(value, "Background");
				}
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x060009F7 RID: 2551 RVA: 0x0001C0C5 File Offset: 0x0001A2C5
		// (set) Token: 0x060009F8 RID: 2552 RVA: 0x0001C0CD File Offset: 0x0001A2CD
		[Editor(false)]
		public BrushWidget VictimCompassBackground
		{
			get
			{
				return this._victimCompassBackground;
			}
			set
			{
				if (value != this._victimCompassBackground)
				{
					this._victimCompassBackground = value;
					base.OnPropertyChanged<BrushWidget>(value, "VictimCompassBackground");
				}
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x060009F9 RID: 2553 RVA: 0x0001C0EB File Offset: 0x0001A2EB
		// (set) Token: 0x060009FA RID: 2554 RVA: 0x0001C0F3 File Offset: 0x0001A2F3
		[Editor(false)]
		public BrushWidget MurdererCompassBackground
		{
			get
			{
				return this._murdererCompassBackground;
			}
			set
			{
				if (value != this._murdererCompassBackground)
				{
					this._murdererCompassBackground = value;
					base.OnPropertyChanged<BrushWidget>(value, "MurdererCompassBackground");
				}
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x060009FB RID: 2555 RVA: 0x0001C111 File Offset: 0x0001A311
		// (set) Token: 0x060009FC RID: 2556 RVA: 0x0001C119 File Offset: 0x0001A319
		[Editor(false)]
		public ScrollingRichTextWidget VictimNameText
		{
			get
			{
				return this._victimNameText;
			}
			set
			{
				if (value != this._victimNameText)
				{
					this._victimNameText = value;
					base.OnPropertyChanged<ScrollingRichTextWidget>(value, "VictimNameText");
				}
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x060009FD RID: 2557 RVA: 0x0001C137 File Offset: 0x0001A337
		// (set) Token: 0x060009FE RID: 2558 RVA: 0x0001C13F File Offset: 0x0001A33F
		[Editor(false)]
		public ScrollingRichTextWidget MurdererNameText
		{
			get
			{
				return this._murdererNameText;
			}
			set
			{
				if (value != this._murdererNameText)
				{
					this._murdererNameText = value;
					base.OnPropertyChanged<ScrollingRichTextWidget>(value, "MurdererNameText");
				}
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x060009FF RID: 2559 RVA: 0x0001C15D File Offset: 0x0001A35D
		// (set) Token: 0x06000A00 RID: 2560 RVA: 0x0001C165 File Offset: 0x0001A365
		[Editor(false)]
		public TextWidget VictimScoreText
		{
			get
			{
				return this._victimScoreText;
			}
			set
			{
				if (value != this._victimScoreText)
				{
					this._victimScoreText = value;
					base.OnPropertyChanged<TextWidget>(value, "VictimScoreText");
				}
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000A01 RID: 2561 RVA: 0x0001C183 File Offset: 0x0001A383
		// (set) Token: 0x06000A02 RID: 2562 RVA: 0x0001C18B File Offset: 0x0001A38B
		[Editor(false)]
		public TextWidget MurdererScoreText
		{
			get
			{
				return this._murdererScoreText;
			}
			set
			{
				if (value != this._murdererScoreText)
				{
					this._murdererScoreText = value;
					base.OnPropertyChanged<TextWidget>(value, "MurdererScoreText");
				}
			}
		}

		// Token: 0x0400047B RID: 1147
		private const string EndOfDuelState = "EndOfDuel";

		// Token: 0x0400047C RID: 1148
		private bool _isEndOfDuel;

		// Token: 0x0400047D RID: 1149
		private BrushWidget _background;

		// Token: 0x0400047E RID: 1150
		private BrushWidget _victimCompassBackground;

		// Token: 0x0400047F RID: 1151
		private BrushWidget _murdererCompassBackground;

		// Token: 0x04000480 RID: 1152
		private ScrollingRichTextWidget _victimNameText;

		// Token: 0x04000481 RID: 1153
		private ScrollingRichTextWidget _murdererNameText;

		// Token: 0x04000482 RID: 1154
		private TextWidget _victimScoreText;

		// Token: 0x04000483 RID: 1155
		private TextWidget _murdererScoreText;
	}
}
