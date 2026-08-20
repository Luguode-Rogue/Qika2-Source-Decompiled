using System;
using System.Collections.Generic;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Options.Gamepad
{
	// Token: 0x0200007D RID: 125
	public class OptionsGamepadVisualWidget : Widget
	{
		// Token: 0x17000267 RID: 615
		// (get) Token: 0x060006DE RID: 1758 RVA: 0x00013FC7 File Offset: 0x000121C7
		// (set) Token: 0x060006DF RID: 1759 RVA: 0x00013FCF File Offset: 0x000121CF
		public Widget ParentAreaWidget { get; set; }

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x060006E0 RID: 1760 RVA: 0x00013FD8 File Offset: 0x000121D8
		private float _verticalMarginBetweenKeys
		{
			get
			{
				return 20f;
			}
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x00013FDF File Offset: 0x000121DF
		public OptionsGamepadVisualWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x00014000 File Offset: 0x00012200
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!this._initalized)
			{
				using (List<Widget>.Enumerator enumerator = base.ParentWidget.Children.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						OptionsGamepadKeyLocationWidget item;
						if ((item = (enumerator.Current as OptionsGamepadKeyLocationWidget)) != null)
						{
							this._allKeyLocations.Add(item);
						}
					}
				}
				this._initalized = true;
			}
			if (this._isKeysDirty)
			{
				this._allKeyLocations.ForEach(delegate(OptionsGamepadKeyLocationWidget k)
				{
					k.SetKeyProperties(string.Empty, this.ParentAreaWidget);
				});
				foreach (Widget widget in base.Children)
				{
					OptionsGamepadOptionItemListPanel optionItem;
					if ((optionItem = (widget as OptionsGamepadOptionItemListPanel)) != null)
					{
						OptionsGamepadKeyLocationWidget optionsGamepadKeyLocationWidget = this._allKeyLocations.Find((OptionsGamepadKeyLocationWidget l) => l.KeyID == optionItem.KeyId);
						if (optionsGamepadKeyLocationWidget != null)
						{
							optionItem.SetKeyProperties(optionsGamepadKeyLocationWidget, this.ParentAreaWidget);
						}
						else
						{
							optionItem.IsVisible = false;
						}
					}
				}
				this._isKeysDirty = false;
			}
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x00014138 File Offset: 0x00012338
		private void OnActionTextChanged()
		{
			this._isKeysDirty = true;
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x00014144 File Offset: 0x00012344
		protected override void OnChildAdded(Widget child)
		{
			base.OnChildAdded(child);
			this._isKeysDirty = true;
			OptionsGamepadOptionItemListPanel optionsGamepadOptionItemListPanel;
			if ((optionsGamepadOptionItemListPanel = (child as OptionsGamepadOptionItemListPanel)) != null && !this._allChildKeyItems.Contains(optionsGamepadOptionItemListPanel))
			{
				this._allChildKeyItems.Add(optionsGamepadOptionItemListPanel);
				optionsGamepadOptionItemListPanel.OnActionTextChanged += this.OnActionTextChanged;
			}
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x00014198 File Offset: 0x00012398
		protected override void OnBeforeChildRemoved(Widget child)
		{
			base.OnBeforeChildRemoved(child);
			this._isKeysDirty = true;
			OptionsGamepadOptionItemListPanel optionsGamepadOptionItemListPanel;
			if ((optionsGamepadOptionItemListPanel = (child as OptionsGamepadOptionItemListPanel)) != null && this._allChildKeyItems.Contains(optionsGamepadOptionItemListPanel))
			{
				this._allChildKeyItems.Remove(optionsGamepadOptionItemListPanel);
				optionsGamepadOptionItemListPanel.OnActionTextChanged -= this.OnActionTextChanged;
			}
		}

		// Token: 0x040002F3 RID: 755
		private List<OptionsGamepadKeyLocationWidget> _allKeyLocations = new List<OptionsGamepadKeyLocationWidget>();

		// Token: 0x040002F4 RID: 756
		private List<OptionsGamepadOptionItemListPanel> _allChildKeyItems = new List<OptionsGamepadOptionItemListPanel>();

		// Token: 0x040002F6 RID: 758
		private bool _initalized;

		// Token: 0x040002F7 RID: 759
		private bool _isKeysDirty;
	}
}
