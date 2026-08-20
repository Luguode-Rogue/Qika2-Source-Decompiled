using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Options
{
	// Token: 0x02000079 RID: 121
	public class OptionsScreenWidget : Widget
	{
		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060006A1 RID: 1697 RVA: 0x00013821 File Offset: 0x00011A21
		// (set) Token: 0x060006A2 RID: 1698 RVA: 0x00013829 File Offset: 0x00011A29
		public Widget VideoMemoryUsageWidget { get; set; }

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x060006A3 RID: 1699 RVA: 0x00013832 File Offset: 0x00011A32
		// (set) Token: 0x060006A4 RID: 1700 RVA: 0x0001383A File Offset: 0x00011A3A
		public RichTextWidget CurrentOptionDescriptionWidget { get; set; }

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060006A5 RID: 1701 RVA: 0x00013843 File Offset: 0x00011A43
		// (set) Token: 0x060006A6 RID: 1702 RVA: 0x0001384B File Offset: 0x00011A4B
		public RichTextWidget CurrentOptionNameWidget { get; set; }

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060006A7 RID: 1703 RVA: 0x00013854 File Offset: 0x00011A54
		// (set) Token: 0x060006A8 RID: 1704 RVA: 0x0001385C File Offset: 0x00011A5C
		public RichTextWidget CurrentOptionExtraInformationWidget { get; set; }

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060006A9 RID: 1705 RVA: 0x00013865 File Offset: 0x00011A65
		// (set) Token: 0x060006AA RID: 1706 RVA: 0x0001386D File Offset: 0x00011A6D
		public Widget CurrentOptionImageWidget { get; set; }

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060006AB RID: 1707 RVA: 0x00013876 File Offset: 0x00011A76
		// (set) Token: 0x060006AC RID: 1708 RVA: 0x0001387E File Offset: 0x00011A7E
		public TabToggleWidget PerformanceTabToggle { get; set; }

		// Token: 0x060006AD RID: 1709 RVA: 0x00013887 File Offset: 0x00011A87
		public OptionsScreenWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x00013890 File Offset: 0x00011A90
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (!this._initialized)
			{
				this.PerformanceTabToggle.TabControlWidget.OnActiveTabChange += this.OnActiveTabChange;
				this.VideoMemoryUsageWidget.IsVisible = false;
				this._initialized = true;
			}
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x000138D0 File Offset: 0x00011AD0
		private void OnActiveTabChange()
		{
			this.VideoMemoryUsageWidget.IsVisible = (this.PerformanceTabToggle.TabControlWidget.ActiveTab.Id == "PerformanceOptionsPage");
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x000138FC File Offset: 0x00011AFC
		protected override void OnDisconnectedFromRoot()
		{
			base.OnDisconnectedFromRoot();
			TabToggleWidget performanceTabToggle = this.PerformanceTabToggle;
			if (((performanceTabToggle != null) ? performanceTabToggle.TabControlWidget : null) != null)
			{
				this.PerformanceTabToggle.TabControlWidget.OnActiveTabChange += this.OnActiveTabChange;
			}
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x00013934 File Offset: 0x00011B34
		public void SetCurrentOption(Widget currentOptionWidget, Sprite newgraphicsSprite)
		{
			if (this._currentOptionWidget != currentOptionWidget)
			{
				this._currentOptionWidget = currentOptionWidget;
				string text = "";
				string text2 = "";
				string text3 = "";
				if (this._currentOptionWidget != null)
				{
					OptionsItemWidget optionsItemWidget;
					OptionsKeyItemListPanel optionsKeyItemListPanel;
					if ((optionsItemWidget = (this._currentOptionWidget as OptionsItemWidget)) != null)
					{
						text = optionsItemWidget.OptionDescription;
						text2 = optionsItemWidget.OptionTitle;
					}
					else if ((optionsKeyItemListPanel = (this._currentOptionWidget as OptionsKeyItemListPanel)) != null)
					{
						text = optionsKeyItemListPanel.OptionDescription;
						text2 = optionsKeyItemListPanel.OptionTitle;
						text3 = optionsKeyItemListPanel.OptionExtraInformation;
					}
				}
				if (this.CurrentOptionDescriptionWidget != null)
				{
					this.CurrentOptionDescriptionWidget.Text = text;
				}
				if (this.CurrentOptionNameWidget != null)
				{
					this.CurrentOptionNameWidget.Text = text2;
				}
				if (this.CurrentOptionExtraInformationWidget != null)
				{
					this.CurrentOptionExtraInformationWidget.Text = text3;
				}
			}
			if (this.CurrentOptionImageWidget != null && this.CurrentOptionImageWidget.Sprite != newgraphicsSprite)
			{
				this.CurrentOptionImageWidget.Sprite = newgraphicsSprite;
				if (newgraphicsSprite != null)
				{
					float num = this.CurrentOptionImageWidget.SuggestedWidth / (float)newgraphicsSprite.Width;
					this.CurrentOptionImageWidget.SuggestedHeight = (float)newgraphicsSprite.Height * num;
				}
			}
		}

		// Token: 0x040002D4 RID: 724
		private Widget _currentOptionWidget;

		// Token: 0x040002DB RID: 731
		private bool _initialized;
	}
}
