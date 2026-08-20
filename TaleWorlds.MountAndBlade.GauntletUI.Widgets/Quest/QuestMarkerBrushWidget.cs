using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Quest
{
	// Token: 0x0200005E RID: 94
	public class QuestMarkerBrushWidget : BrushWidget
	{
		// Token: 0x0600052A RID: 1322 RVA: 0x0000FC63 File Offset: 0x0000DE63
		public QuestMarkerBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x0000FC6C File Offset: 0x0000DE6C
		private void UpdateMarkerState(int type)
		{
			string text;
			switch (type)
			{
			case 0:
				text = "None";
				goto IL_6D;
			case 1:
				text = "AvailableIssue";
				goto IL_6D;
			case 2:
				text = "ActiveIssue";
				goto IL_6D;
			case 3:
			case 5:
			case 6:
			case 7:
				break;
			case 4:
				text = "ActiveStoryQuest";
				goto IL_6D;
			case 8:
				text = "TrackedIssue";
				goto IL_6D;
			default:
				if (type == 16)
				{
					text = "TrackedStoryQuest";
					goto IL_6D;
				}
				break;
			}
			text = "None";
			IL_6D:
			if (text != null)
			{
				this.SetState(text);
				Sprite sprite = base.Brush.GetLayer(text).Sprite;
				if (sprite != null)
				{
					float num = base.SuggestedHeight / (float)sprite.Height;
					base.SuggestedWidth = (float)sprite.Width * num;
				}
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x0000FD23 File Offset: 0x0000DF23
		// (set) Token: 0x0600052D RID: 1325 RVA: 0x0000FD2B File Offset: 0x0000DF2B
		public int QuestMarkerType
		{
			get
			{
				return this._questMarkerType;
			}
			set
			{
				if (value != this._questMarkerType)
				{
					this._questMarkerType = value;
					this.UpdateMarkerState(this._questMarkerType);
				}
			}
		}

		// Token: 0x04000236 RID: 566
		private int _questMarkerType;
	}
}
