using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Kingdom
{
	// Token: 0x0200012F RID: 303
	public class DecisionSupporterGridWidget : GridWidget
	{
		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06000FD5 RID: 4053 RVA: 0x0002BC7D File Offset: 0x00029E7D
		// (set) Token: 0x06000FD6 RID: 4054 RVA: 0x0002BC85 File Offset: 0x00029E85
		public int VisibleCount { get; set; } = 4;

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06000FD7 RID: 4055 RVA: 0x0002BC8E File Offset: 0x00029E8E
		// (set) Token: 0x06000FD8 RID: 4056 RVA: 0x0002BC96 File Offset: 0x00029E96
		public TextWidget MoreTextWidget { get; set; }

		// Token: 0x06000FD9 RID: 4057 RVA: 0x0002BC9F File Offset: 0x00029E9F
		public DecisionSupporterGridWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000FDA RID: 4058 RVA: 0x0002BCAF File Offset: 0x00029EAF
		protected override void OnChildAdded(Widget child)
		{
			base.OnChildAdded(child);
			child.IsVisible = (child.GetSiblingIndex() < this.VisibleCount);
			this.UpdateMoreText();
		}

		// Token: 0x06000FDB RID: 4059 RVA: 0x0002BCD4 File Offset: 0x00029ED4
		private void UpdateMoreText()
		{
			if (this.MoreTextWidget != null)
			{
				this.MoreTextWidget.IsVisible = (base.ChildCount > this.VisibleCount);
				if (this.MoreTextWidget.IsVisible)
				{
					this.MoreTextWidget.Text = "+" + (base.ChildCount - this.VisibleCount);
				}
			}
		}
	}
}
