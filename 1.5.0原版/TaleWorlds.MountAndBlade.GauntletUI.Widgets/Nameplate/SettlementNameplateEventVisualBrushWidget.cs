using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Nameplate
{
	// Token: 0x02000080 RID: 128
	public class SettlementNameplateEventVisualBrushWidget : BrushWidget
	{
		// Token: 0x0600072A RID: 1834 RVA: 0x0001511D File Offset: 0x0001331D
		public SettlementNameplateEventVisualBrushWidget(UIContext context) : base(context)
		{
			base.EventManager.AddLateUpdateAction(this, new Action<float>(this.LateUpdateAction), 1);
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x00015146 File Offset: 0x00013346
		private void LateUpdateAction(float dt)
		{
			if (!this._determinedVisual)
			{
				this.RegisterBrushStatesOfWidget();
				this.UpdateVisual(this.Type);
				this._determinedVisual = true;
			}
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x0001516C File Offset: 0x0001336C
		private void UpdateVisual(int type)
		{
			switch (type)
			{
			case 0:
				this.SetState("Tournament");
				break;
			case 1:
				this.SetState("AvailableIssue");
				break;
			case 2:
				this.SetState("ActiveQuest");
				break;
			case 3:
				this.SetState("ActiveStoryQuest");
				break;
			case 4:
				this.SetState("TrackedIssue");
				break;
			case 5:
				this.SetState("TrackedStoryQuest");
				break;
			case 6:
				this.SetState(this.AdditionalParameters);
				base.MarginLeft = 2f;
				base.MarginRight = 2f;
				break;
			}
			Brush brush = base.Brush;
			Sprite sprite;
			if (brush == null)
			{
				sprite = null;
			}
			else
			{
				Style style = brush.GetStyle(base.CurrentState);
				if (style == null)
				{
					sprite = null;
				}
				else
				{
					StyleLayer layer = style.GetLayer(0);
					sprite = ((layer != null) ? layer.Sprite : null);
				}
			}
			Sprite sprite2 = sprite;
			if (sprite2 != null)
			{
				base.SuggestedWidth = base.SuggestedHeight / (float)sprite2.Height * (float)sprite2.Width;
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x0600072D RID: 1837 RVA: 0x0001525E File Offset: 0x0001345E
		// (set) Token: 0x0600072E RID: 1838 RVA: 0x00015266 File Offset: 0x00013466
		[Editor(false)]
		public int Type
		{
			get
			{
				return this._type;
			}
			set
			{
				if (this._type != value)
				{
					this._type = value;
					base.OnPropertyChanged(value, "Type");
				}
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x0600072F RID: 1839 RVA: 0x00015284 File Offset: 0x00013484
		// (set) Token: 0x06000730 RID: 1840 RVA: 0x0001528C File Offset: 0x0001348C
		[Editor(false)]
		public string AdditionalParameters
		{
			get
			{
				return this._additionalParameters;
			}
			set
			{
				if (this._additionalParameters != value)
				{
					this._additionalParameters = value;
					base.OnPropertyChanged<string>(value, "AdditionalParameters");
				}
			}
		}

		// Token: 0x0400031A RID: 794
		private bool _determinedVisual;

		// Token: 0x0400031B RID: 795
		private int _type = -1;

		// Token: 0x0400031C RID: 796
		private string _additionalParameters;
	}
}
