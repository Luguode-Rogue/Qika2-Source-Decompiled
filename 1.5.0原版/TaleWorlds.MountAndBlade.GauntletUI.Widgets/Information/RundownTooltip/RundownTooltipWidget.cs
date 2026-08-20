using System;
using System.Collections.Generic;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.GauntletUI.ExtraWidgets;
using TaleWorlds.GauntletUI.Layout;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Information.RundownTooltip
{
	// Token: 0x0200014B RID: 331
	public class RundownTooltipWidget : TooltipWidget
	{
		// Token: 0x060011AC RID: 4524 RVA: 0x0003132C File Offset: 0x0002F52C
		public RundownTooltipWidget(UIContext context) : base(context)
		{
			this.RefreshOnNextLateUpdate();
			this._animationDelayInFrames = 2;
		}

		// Token: 0x060011AD RID: 4525 RVA: 0x000313B8 File Offset: 0x0002F5B8
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (this.LineContainerWidget != null)
			{
				GridLayout gridLayout = this.LineContainerWidget.GridLayout;
				bool flag = this._lastCheckedColumnWidths.Count != gridLayout.ColumnWidths.Count;
				bool flag2 = false;
				for (int i = 0; i < this._lastCheckedColumnWidths.Count; i++)
				{
					float num = this._lastCheckedColumnWidths[i];
					float num2 = (i < gridLayout.ColumnWidths.Count) ? gridLayout.ColumnWidths[i] : -1f;
					if (MathF.Abs(num - num2) > 1E-05f)
					{
						flag2 = true;
						break;
					}
				}
				if (flag || flag2)
				{
					this._lastCheckedColumnWidths = gridLayout.ColumnWidths;
					RundownColumnDividerCollectionWidget dividerCollectionWidget = this.DividerCollectionWidget;
					if (dividerCollectionWidget == null)
					{
						return;
					}
					dividerCollectionWidget.Refresh(gridLayout.ColumnWidths);
				}
			}
		}

		// Token: 0x060011AE RID: 4526 RVA: 0x00031480 File Offset: 0x0002F680
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			GridLayout gridLayout = this.LineContainerWidget.GridLayout;
			for (int i = 0; i < this.LineContainerWidget.ChildCount; i++)
			{
				RundownLineWidget rundownLineWidget = this.LineContainerWidget.GetChild(i) as RundownLineWidget;
				int num = i / this.LineContainerWidget.RowCount;
				rundownLineWidget.RefreshValueOffset((num < gridLayout.ColumnWidths.Count) ? gridLayout.ColumnWidths[num] : -1f);
			}
		}

		// Token: 0x060011AF RID: 4527 RVA: 0x000314FC File Offset: 0x0002F6FC
		private void Refresh()
		{
			RundownTooltipWidget.ValueCategorization valueCategorizationAsInt = (RundownTooltipWidget.ValueCategorization)this.ValueCategorizationAsInt;
			if (this.LineContainerWidget != null)
			{
				List<RundownLineWidget> list = new List<RundownLineWidget>();
				float num = 0f;
				float num2 = 0f;
				using (List<Widget>.Enumerator enumerator = this.LineContainerWidget.Children.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						RundownLineWidget rundownLineWidget;
						if ((rundownLineWidget = (enumerator.Current as RundownLineWidget)) != null)
						{
							list.Add(rundownLineWidget);
							float value = rundownLineWidget.Value;
							if (value < num)
							{
								num = value;
							}
							if (value > num2)
							{
								num2 = value;
							}
						}
					}
				}
				foreach (RundownLineWidget rundownLineWidget2 in list)
				{
					float value2 = rundownLineWidget2.Value;
					Brush brush = rundownLineWidget2.ValueTextWidget.Brush;
					Color fontColor = this._defaultValueColor;
					if (valueCategorizationAsInt != RundownTooltipWidget.ValueCategorization.None)
					{
						float num3 = (value2 < 0f) ? num : num2;
						float ratio = MathF.Abs(value2 / num3);
						float num4 = (float)((valueCategorizationAsInt == RundownTooltipWidget.ValueCategorization.LargeIsBetter) ? 1 : -1) * value2;
						fontColor = Color.Lerp(this._defaultValueColor, (num4 < 0f) ? this._negativeValueColor : this._positiveValueColor, ratio);
					}
					brush.FontColor = fontColor;
				}
			}
			this._willRefreshThisFrame = false;
		}

		// Token: 0x060011B0 RID: 4528 RVA: 0x00031650 File Offset: 0x0002F850
		private void RefreshOnNextLateUpdate()
		{
			if (!this._willRefreshThisFrame)
			{
				this._willRefreshThisFrame = true;
				base.EventManager.AddLateUpdateAction(this, delegate(float _)
				{
					this.Refresh();
				}, 1);
			}
		}

		// Token: 0x060011B1 RID: 4529 RVA: 0x0003167A File Offset: 0x0002F87A
		private void OnLineContainerEventFire(Widget widget, string eventName, object[] args)
		{
			if (eventName == "ItemAdd" || eventName == "ItemRemove")
			{
				this.RefreshOnNextLateUpdate();
			}
		}

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x060011B2 RID: 4530 RVA: 0x0003169C File Offset: 0x0002F89C
		// (set) Token: 0x060011B3 RID: 4531 RVA: 0x000316A4 File Offset: 0x0002F8A4
		[Editor(false)]
		public GridWidget LineContainerWidget
		{
			get
			{
				return this._lineContainerWidget;
			}
			set
			{
				if (value != this._lineContainerWidget)
				{
					if (this._lineContainerWidget != null)
					{
						this._lineContainerWidget.EventFire -= this.OnLineContainerEventFire;
					}
					this._lineContainerWidget = value;
					base.OnPropertyChanged<GridWidget>(value, "LineContainerWidget");
					this.RefreshOnNextLateUpdate();
					if (this._lineContainerWidget != null)
					{
						this._lineContainerWidget.EventFire += this.OnLineContainerEventFire;
					}
				}
			}
		}

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x060011B4 RID: 4532 RVA: 0x00031711 File Offset: 0x0002F911
		// (set) Token: 0x060011B5 RID: 4533 RVA: 0x00031719 File Offset: 0x0002F919
		[Editor(false)]
		public RundownColumnDividerCollectionWidget DividerCollectionWidget
		{
			get
			{
				return this._dividerCollectionWidget;
			}
			set
			{
				if (value != this._dividerCollectionWidget)
				{
					this._dividerCollectionWidget = value;
					base.OnPropertyChanged<RundownColumnDividerCollectionWidget>(value, "DividerCollectionWidget");
					this.RefreshOnNextLateUpdate();
				}
			}
		}

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x060011B6 RID: 4534 RVA: 0x0003173D File Offset: 0x0002F93D
		// (set) Token: 0x060011B7 RID: 4535 RVA: 0x00031745 File Offset: 0x0002F945
		[Editor(false)]
		public int ValueCategorizationAsInt
		{
			get
			{
				return this._valueCategorizationAsInt;
			}
			set
			{
				if (value != this._valueCategorizationAsInt)
				{
					this._valueCategorizationAsInt = value;
					base.OnPropertyChanged(value, "ValueCategorizationAsInt");
					this.RefreshOnNextLateUpdate();
				}
			}
		}

		// Token: 0x04000810 RID: 2064
		private readonly Color _defaultValueColor = new Color(1f, 1f, 1f, 1f);

		// Token: 0x04000811 RID: 2065
		private readonly Color _negativeValueColor = new Color(0.8352941f, 0.12941177f, 0.12941177f, 1f);

		// Token: 0x04000812 RID: 2066
		private readonly Color _positiveValueColor = new Color(0.38039216f, 0.7490196f, 0.33333334f, 1f);

		// Token: 0x04000813 RID: 2067
		private bool _willRefreshThisFrame;

		// Token: 0x04000814 RID: 2068
		private IReadOnlyList<float> _lastCheckedColumnWidths = new List<float>();

		// Token: 0x04000815 RID: 2069
		private GridWidget _lineContainerWidget;

		// Token: 0x04000816 RID: 2070
		private RundownColumnDividerCollectionWidget _dividerCollectionWidget;

		// Token: 0x04000817 RID: 2071
		private int _valueCategorizationAsInt;

		// Token: 0x020001D2 RID: 466
		private enum ValueCategorization
		{
			// Token: 0x04000A55 RID: 2645
			None,
			// Token: 0x04000A56 RID: 2646
			LargeIsBetter,
			// Token: 0x04000A57 RID: 2647
			SmallIsBetter
		}
	}
}
