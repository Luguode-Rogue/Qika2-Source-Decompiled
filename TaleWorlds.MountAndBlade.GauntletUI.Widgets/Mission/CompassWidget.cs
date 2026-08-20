using System;
using System.Collections.Generic;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission
{
	// Token: 0x020000DA RID: 218
	public class CompassWidget : Widget
	{
		// Token: 0x06000B1C RID: 2844 RVA: 0x0001F371 File Offset: 0x0001D571
		public CompassWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x0001F37A File Offset: 0x0001D57A
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			this.HandleHorizontalPositioning();
			this.HandleMarkerPositioning();
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x0001F390 File Offset: 0x0001D590
		private void HandleHorizontalPositioning()
		{
			if (this.ItemContainerPanel.ChildCount <= 0)
			{
				return;
			}
			List<List<Widget>> list = new List<List<Widget>>();
			float valueFrom = 0f;
			float num = this.ItemContainerPanel.ParentWidget.MeasuredSize.X * base._inverseScaleToUse - 50f;
			for (int i = 0; i < this.ItemContainerPanel.ChildCount; i++)
			{
				CompassElementWidget compassElementWidget = this.ItemContainerPanel.GetChild(i) as CompassElementWidget;
				if (!compassElementWidget.IsHidden)
				{
					float amount = (compassElementWidget.Position + 1f) * 0.5f;
					compassElementWidget.MarginLeft = MBMath.Lerp(valueFrom, num, amount, 1E-05f);
					bool flag = false;
					if (list.Count > 0)
					{
						List<Widget> list2 = list[list.Count - 1];
						int j = list2.Count - 1;
						while (j >= 0)
						{
							if (Math.Abs(list2[j].MarginLeft - compassElementWidget.MarginLeft) < 10f)
							{
								flag = true;
								compassElementWidget.MarginLeft = list[list.Count - 1][list[list.Count - 1].Count - 1].MarginLeft + 10f;
								list[list.Count - 1].Add(compassElementWidget);
								if (compassElementWidget.MarginLeft > num)
								{
									float marginLeft = compassElementWidget.MarginLeft;
									compassElementWidget.MarginLeft = num;
									float num2 = marginLeft - compassElementWidget.MarginLeft;
									for (int k = 1; k < list2.Count; k++)
									{
										int index = list2.Count - 1 - k;
										list2[index].MarginLeft -= num2;
									}
									break;
								}
								break;
							}
							else
							{
								j--;
							}
						}
					}
					if (!flag)
					{
						list.Add(new List<Widget>());
						list[list.Count - 1].Add(compassElementWidget);
					}
				}
			}
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x0001F578 File Offset: 0x0001D778
		private void HandleMarkerPositioning()
		{
			if (this.MarkerContainerPanel.ChildCount <= 0)
			{
				return;
			}
			float valueFrom = 0f;
			float valueTo = this.MarkerContainerPanel.ParentWidget.MeasuredSize.X * base._inverseScaleToUse;
			for (int i = 0; i < this.MarkerContainerPanel.ChildCount; i++)
			{
				CompassMarkerTextWidget compassMarkerTextWidget = this.MarkerContainerPanel.GetChild(i) as CompassMarkerTextWidget;
				float num = (compassMarkerTextWidget.Position + 1f) * 0.5f;
				compassMarkerTextWidget.MarginLeft = MBMath.Lerp(valueFrom, valueTo, num, 1E-05f) - compassMarkerTextWidget.Size.X * 0.5f;
				compassMarkerTextWidget.IsHidden = (MBMath.ApproximatelyEquals(num, 0f, 1E-05f) || MBMath.ApproximatelyEquals(num, 1f, 1E-05f));
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06000B20 RID: 2848 RVA: 0x0001F649 File Offset: 0x0001D849
		// (set) Token: 0x06000B21 RID: 2849 RVA: 0x0001F651 File Offset: 0x0001D851
		[DataSourceProperty]
		public Widget ItemContainerPanel
		{
			get
			{
				return this._itemContainerPanel;
			}
			set
			{
				if (this._itemContainerPanel != value)
				{
					this._itemContainerPanel = value;
					base.OnPropertyChanged<Widget>(value, "ItemContainerPanel");
				}
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000B22 RID: 2850 RVA: 0x0001F66F File Offset: 0x0001D86F
		// (set) Token: 0x06000B23 RID: 2851 RVA: 0x0001F677 File Offset: 0x0001D877
		[DataSourceProperty]
		public Widget MarkerContainerPanel
		{
			get
			{
				return this._markerContainerPanel;
			}
			set
			{
				if (this._markerContainerPanel != value)
				{
					this._markerContainerPanel = value;
					base.OnPropertyChanged<Widget>(value, "MarkerContainerPanel");
				}
			}
		}

		// Token: 0x04000508 RID: 1288
		private Widget _itemContainerPanel;

		// Token: 0x04000509 RID: 1289
		private Widget _markerContainerPanel;
	}
}
